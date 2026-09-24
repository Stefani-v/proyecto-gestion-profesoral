using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using System.Globalization;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `linea_investigacion` (Historia 7 + 2_spec.md C6).
// Aquí viven TODAS las validaciones de la versión: la base de datos no calcula
// nada por su cuenta (5_data_model.md, "Frontera BD ↔ API").
// No conoce HTTP ni el motor de datos: solo valida y delega en el repositorio.
//
// Nace con el molde aprobado en la compuerta (D-v1-12): misma forma que
// ProgramaServicio y TerminoServicio. Lo que define a ESTE recurso:
//   · id INT IDENTITY → el sistema lo asigna: sin 409 y sin el chequeo
//     "id del cuerpo ≠ URL" (el body ni trae id)
//   · PATCH solo acepta `descripcion` (Historia 7, criterio 3)
public class LineaServicio : IServicioLinea
{
    // El repositorio llega por inyección de dependencias como INTERFAZ:
    // este servicio no sabe qué motor hay debajo (Artículo 3).
    private readonly IRepositorioLinea _repositorio;

    public LineaServicio(IRepositorioLinea repositorio)
    {
        _repositorio = repositorio;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (Historia 8 / C6)
    // ------------------------------------------------------------------
    public async Task<PagedResult<LineaInvestigacion>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);                                    // 422 si no cumple la regla
        int total = await _repositorio.ContarActivosAsync();                          // total GLOBAL (sin límite)
        List<LineaInvestigacion> datos = await _repositorio.ObtenerTodosAsync(limite); // solo la página

        // Sin siembra en esta tabla: arranca vacía y el 204 de "sin activas"
        // es observable (en áreas era imposible: siempre hay 218).
        return new PagedResult<LineaInvestigacion> { Total = total, Limite = limite, Datos = datos };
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
    // GET por id — 200 o 404
    // ------------------------------------------------------------------
    public async Task<LineaInvestigacion> ObtenerPorIdAsync(int id)
    {
        // El repositorio solo consulta activo = 1: una retirada "no existe"
        // desde afuera (C1 / Artículo 4), aunque la fila siga en la base.
        LineaInvestigacion? linea = await _repositorio.ObtenerPorIdAsync(id);

        if (linea is null)
        {
            throw new NoEncontradoExcepcion("No existe una línea de investigación con ese id.");
        }

        return linea;
    }

    // ------------------------------------------------------------------
    // POST — Historia 7: registrar una línea (6_contracts.md §3)
    // ------------------------------------------------------------------
    public async Task<LineaInvestigacion> CrearAsync(CrearLineaPeticion peticion)
    {
        // Lista que va acumulando TODOS los problemas de una vez.
        var detalles = new List<DetalleValidacion>();

        // Los dos campos obligatorios del contrato §3.
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "descripcion", peticion.Descripcion);

        // Si algo falló, el Middleware convertirá esto en 422 {error, detalles}.
        LanzarSiHayDetalles(detalles);

        // SIN consulta de duplicados → SIN 409: la clave es el id IDENTITY
        // que asigna la base al insertar (C2) y el nombre no es único
        // (a diferencia de áreas/términos cuya clave natural declara el cliente).

        // Todo en regla → se arma el modelo y se pide persistirlo.
        var linea = new LineaInvestigacion
        {
            Nombre = peticion.Nombre!,             // el "!" es seguro: ValidarObligatorio ya garantizó que no es null
            Descripcion = peticion.Descripcion!,
            Activo = true                           // nace activa (DEFAULT 1)
        };

        linea.Id = await _repositorio.CrearAsync(linea);   // el id lo asigna el sistema (C2)
        return linea;
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO (Artículo 8 / §3)
    // ------------------------------------------------------------------
    public async Task<LineaInvestigacion> ReemplazarAsync(int id, ReemplazarLineaPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // Los mismos dos obligatorios que el POST — aquí llegan completos:
        // un PUT que olvidara `descripcion` la "borraría en silencio".
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "descripcion", peticion.Descripcion);

        // Sin chequeo de coincidencia de id: el body no trae identificador
        // (a diferencia de las áreas, cuya clave natural declara el cliente).
        LanzarSiHayDetalles(detalles);

        // Primero la forma (422)… luego ¿existe y está activa? (404, C4).
        _ = await ObtenerPorIdAsync(id);

        var reemplazada = new LineaInvestigacion
        {
            Id = id,                            // el id viene de la URL, no del body
            Nombre = peticion.Nombre!,
            Descripcion = peticion.Descripcion!,
            Activo = true                       // si estaba retirada, el UPDATE no matchea → 404 abajo
        };

        int filas = await _repositorio.ReemplazarAsync(reemplazada);

        // 0 filas = no existía o estaba retirada (activo = 0) → 404 (C4).
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una línea de investigación con ese id.");
        }

        return reemplazada;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección PARCIAL (Historia 7, criterio 3)
    // ------------------------------------------------------------------
    public async Task<LineaInvestigacion> ActualizarParcialAsync(int id, ActualizarLineaParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // `campos` lleva los nombres de los que el cliente SÍ envió.
        var campos = new List<string>();

        // ÚNICO campo editable: solo se valida si llegó ("" → 422).
        if (peticion.Descripcion is not null)
        {
            ValidarObligatorio(detalles, "descripcion", peticion.Descripcion);
            campos.Add("descripcion");
        }

        // `nombre` NO tiene cláusula aquí: la propiedad ni existe en la
        // peticion — cambiar el nombre es trabajo exclusivo del PUT
        // (Historia 7, criterio 3).

        // Primero la forma de lo que llegó (422)…
        LanzarSiHayDetalles(detalles);

        // …después: ¿existe y está activa? (404).
        LineaInvestigacion existente = await ObtenerPorIdAsync(id);

        // PATCH sin ningún campo: no hay nada que corregir → 200 con lo actual.
        if (campos.Count == 0)
        {
            return existente;
        }

        // Se arma el objeto COMPLETO mezclando lo enviado sobre lo existente:
        // el repositorio escribe una fila válida entera sin SQL dinámico.
        var actualizada = new LineaInvestigacion
        {
            Id = existente.Id,                          // el id jamás cambia
            Nombre = existente.Nombre,                  // intocado por PATCH
            Descripcion = peticion.Descripcion ?? existente.Descripcion,
            Activo = existente.Activo                   // un PATCH no mueve el estado lógico
        };

        await _repositorio.ActualizarParcialAsync(actualizada, campos);
        return actualizada;                             // 200 con el objeto completo (el resto, intacto)
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (borrado LÓGICO, Artículo 4)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(int id)
    {
        // UPDATE ... SET activo = 0 WHERE id = @id AND activo = 1
        // Un segundo DELETE no matchea ninguna fila → 404 (C4).
        int filas = await _repositorio.RetirarAsync(id);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe una línea de investigación con ese id.");
        }

        // La fila NO se borra: solo deja de estar disponible desde la API (C1).
    }

    // ==================================================================
    // Auxiliares de validación — compartidos por los tres verbos
    // ==================================================================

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
