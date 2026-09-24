using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using System.Globalization;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `red` (Historia 4 + 2_spec.md C6).
// Aquí viven TODAS las validaciones de la versión: la base de datos no calcula
// nada por su cuenta (5_data_model.md, "Frontera BD ↔ API").
// No conoce HTTP ni el motor de datos: solo valida y delega en el repositorio.
//
// Nace con el molde aprobado en la compuerta (D-v1-12): misma forma que
// LineaServicio y ProgramaServicio. Lo que define a ESTE recurso:
//   · idr INT IDENTITY → el sistema lo asigna: sin 409 (como programa/líneas)
//   · `url` OPCIONAL (Historia 4): null en el 201, jamás 422 — y con la
//     doctrina de fechaCierre: PATCH corrige pero NO vacía; vaciar es PUT
public class RedServicio : IServicioRed
{
    // El repositorio llega por inyección de dependencias como INTERFAZ:
    // este servicio no sabe qué motor hay debajo (Artículo 3).
    private readonly IRepositorioRed _repositorio;

    public RedServicio(IRepositorioRed repositorio)
    {
        _repositorio = repositorio;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (Historia 8 / C6)
    // ------------------------------------------------------------------
    public async Task<PagedResult<Red>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);                        // 422 si no cumple la regla
        int total = await _repositorio.ContarActivosAsync();              // total GLOBAL (sin límite)
        List<Red> datos = await _repositorio.ObtenerTodosAsync(limite);   // solo la página

        // Sin siembra en esta tabla: arranca vacía y el 204 de "sin activas"
        // es observable (en áreas era imposible: siempre hay 218).
        return new PagedResult<Red> { Total = total, Limite = limite, Datos = datos };
    }

    // Valida el parámetro ?limite= de los CINCO listados (idéntica en los
    // recursos — molde D-v1-12). Devuelve 20 sin parámetro.
    private static int ValidarLimite(string? texto)
    {
        // Sin parámetro → el default fijado en el Artículo 9 y C6.
        if (texto is null)
        {
            return 20;
        }

        // "abc", "1.5", "" … no son enteros → 422 con el mensaje exacto del contrato.
        if (!int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out int limite))
        {
            throw new ValidacionExcepcion(
                new DetalleValidacion("limite", "El límite debe ser un número entero."));
        }

        // Fuera del rango 1..100 → también 422 (D-v1-10).
        if (limite < 1 || limite > 100)
        {
            throw new ValidacionExcepcion(
                new DetalleValidacion("limite", "El límite debe estar entre 1 y 100."));
        }

        return limite;
    }

    // ------------------------------------------------------------------
    // GET por idr — 200 o 404
    // ------------------------------------------------------------------
    public async Task<Red> ObtenerPorIdrAsync(int idr)
    {
        // El repositorio solo consulta activo = 1: una retirada "no existe"
        // desde afuera (C1 / Artículo 4), aunque la fila siga en la base.
        Red? red = await _repositorio.ObtenerPorIdrAsync(idr);

        if (red is null)
        {
            throw new NoEncontradoExcepcion("No existe una red con ese idr.");
        }

        return red;
    }

    // ------------------------------------------------------------------
    // POST — Historia 4: registrar una red (6_contracts.md §5)
    // ------------------------------------------------------------------
    public async Task<Red> CrearAsync(CrearRedPeticion peticion)
    {
        // Lista que va acumulando TODOS los problemas de una vez.
        var detalles = new List<DetalleValidacion>();

        // Solo nombre y pais son obligatorios (§5): `url` NO se valida —
        // es opcional (Historia 4) y su ausencia da 201 con "url": null.
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "pais", peticion.Pais);

        // Si algo falló, el Middleware convertirá esto en 422 {error, detalles}.
        LanzarSiHayDetalles(detalles);

        // SIN consulta de duplicados → SIN 409: la clave es el idr IDENTITY
        // que asigna la base al insertar (C2) y el nombre no es único.

        // Todo en regla → se arma el modelo y se pide persistirlo.
        var red = new Red
        {
            Nombre = peticion.Nombre!,          // el "!" es seguro: ValidarObligatorio ya garantizó que no es null
            Url = NormalizarUrl(peticion.Url),  // omitida o "" → null ("sin url" se representa null)
            Pais = peticion.Pais!,
            Activo = true                       // nace activa (DEFAULT 1)
        };

        red.Idr = await _repositorio.CrearAsync(red);   // el idr lo asigna el sistema (C2)
        return red;
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO (Artículo 8 / §5)
    // ------------------------------------------------------------------
    public async Task<Red> ReemplazarAsync(int idr, ReemplazarRedPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // Los mismos dos obligatorios que el POST — aquí llegan completos.
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "pais", peticion.Pais);

        // `url` NO es obligatoria ni en el PUT: null/"" aquí no es "olvidarla",
        // es DECLARARLA vacía — vaciar la url es semántica del PUT (mismo
        // trato que fechaCierre en el PUT de programa).

        LanzarSiHayDetalles(detalles);

        // Primero la forma (422)… luego ¿existe y está activa? (404, C4).
        _ = await ObtenerPorIdrAsync(idr);

        var reemplazada = new Red
        {
            Idr = idr,                          // el idr viene de la URL, no del body
            Nombre = peticion.Nombre!,
            Url = NormalizarUrl(peticion.Url),  // null/"" → NULL: la url queda vaciada
            Pais = peticion.Pais!,
            Activo = true                       // si estaba retirada, el UPDATE no matchea → 404 abajo
        };

        int filas = await _repositorio.ReemplazarAsync(reemplazada);

        // 0 filas = no existía o estaba retirada (activo = 0) → 404 (C4).
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una red con ese idr.");
        }

        return reemplazada;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección PARCIAL (§5: cualquier subconjunto, como en áreas)
    // ------------------------------------------------------------------
    public async Task<Red> ActualizarParcialAsync(int idr, ActualizarRedParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // `campos` lleva los nombres de los que el cliente SÍ envió.
        var campos = new List<string>();

        // nombre y pais: solo se validan si llegaron ("" → 422).
        if (peticion.Nombre is not null)
        {
            ValidarObligatorio(detalles, "nombre", peticion.Nombre);
            campos.Add("nombre");
        }
        if (peticion.Pais is not null)
        {
            ValidarObligatorio(detalles, "pais", peticion.Pais);
            campos.Add("pais");
        }

        // url: OPCIONAL sin validar (Historia 4) — nunca 422, ni siquiera
        // con "". Y "" no vacía nada: vaciar es semántica del PUT (mismo
        // tratamiento que fechaCierre en el PATCH de programa — ver el
        // ternario de abajo: "" conserva el existente).
        if (peticion.Url is not null)
        {
            campos.Add("url");
        }

        // Primero la forma de lo que llegó (422)…
        LanzarSiHayDetalles(detalles);

        // …después: ¿existe y está activa? (404).
        Red existente = await ObtenerPorIdrAsync(idr);

        // PATCH sin ningún campo: no hay nada que corregir → 200 con lo actual.
        if (campos.Count == 0)
        {
            return existente;
        }

        // Se arma el objeto COMPLETO mezclando lo enviado sobre lo existente:
        // el repositorio escribe una fila válida entera sin SQL dinámico.
        var actualizada = new Red
        {
            Idr = existente.Idr,                        // el idr jamás cambia
            Nombre = peticion.Nombre ?? existente.Nombre,
            // "" (o nada enviado) → conserva el existente: el PATCH corrige,
            // no vacía.
            Url = string.IsNullOrWhiteSpace(peticion.Url) ? existente.Url : peticion.Url,
            Pais = peticion.Pais ?? existente.Pais,
            Activo = existente.Activo                   // un PATCH no mueve el estado lógico
        };

        await _repositorio.ActualizarParcialAsync(actualizada, campos);
        return actualizada;                             // 200 con el objeto completo (el resto, intacto)
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (borrado LÓGICO, Artículo 4)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(int idr)
    {
        // UPDATE ... SET activo = 0 WHERE idr = @idr AND activo = 1
        // Un segundo DELETE no matchea ninguna fila → 404 (C4).
        int filas = await _repositorio.RetirarAsync(idr);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una red con ese idr.");
        }

        // La fila NO se borra: solo deja de estar disponible desde la API (C1).
    }

    // ==================================================================
    // Auxiliares de validación
    // ==================================================================

    // "sin url" = null, nunca cadena vacía (el contrato la muestra null y el
    // quickstart exige "url": null en el 201). Cubre la omisión y el "".
    // NO hay validación de FORMATO: la spec no define ninguna (YAGNI).
    private static string? NormalizarUrl(string? url)
    {
        return string.IsNullOrWhiteSpace(url) ? null : url;
    }

    // "El campo X es obligatorio." — el mensaje exacto del 6_contracts.md.
    // Cubre null, "" y espacios en blanco.
    private static void ValidarObligatorio(List<DetalleValidacion> detalles, string campo, string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} es obligatorio."));
        }
    }

    // Concentra el "lanza si hubo errores": una sola línea al final de cada
    // validación, en vez de un if por cada detalle acumulado.
    private static void LanzarSiHayDetalles(List<DetalleValidacion> detalles)
    {
        if (detalles.Count > 0)
        {
            throw new ValidacionExcepcion(detalles);   // → 422 {error, detalles} vía Middleware
        }
    }
}
