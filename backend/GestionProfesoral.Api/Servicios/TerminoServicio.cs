using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using System.Globalization;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `termino_clave` (Historia 6 + 2_spec.md C3 y C6).
// Aquí viven TODAS las validaciones de la versión: la base de datos no calcula
// nada por su cuenta (5_data_model.md, "Frontera BD ↔ API").
// No conoce HTTP ni el motor de datos: solo valida y delega en el repositorio.
//
// Nace con el molde aprobado en la compuerta (D-v1-12): misma forma que
// AreaServicio — misma ValidarLimite, mismas auxiliares de validación. Lo que
// cambia son las REGLAS: dos campos obligatorios, clave natural de texto libre
// y la particularidad de §2 de que la clave no se renombra por PUT.
public class TerminoServicio : IServicioTermino
{
    // El repositorio llega por inyección de dependencias como INTERFAZ:
    // este servicio no sabe qué motor hay debajo (Artículo 3).
    private readonly IRepositorioTermino _repositorio;

    public TerminoServicio(IRepositorioTermino repositorio)
    {
        _repositorio = repositorio;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (Historia 8 / C6)
    // ------------------------------------------------------------------
    public async Task<PagedResult<TerminoClave>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);                                // 422 si no cumple la regla
        int total = await _repositorio.ContarActivasAsync();                      // total GLOBAL (sin límite)
        List<TerminoClave> datos = await _repositorio.ObtenerTodosAsync(limite);  // solo la página

        // Dato particular de este recurso: termino_clave NO tiene siembra,
        // así que arranca vacío y el 204 de "sin activos" sí se observa aquí
        // (en áreas era imposible: el catálogo siempre trae 218 activas).
        return new PagedResult<TerminoClave> { Total = total, Limite = limite, Datos = datos };
    }

    // Valida el parámetro ?limite= de los CINCO listados (idéntica en
    // programa, áreas y aquí — molde D-v1-12). Devuelve 20 sin parámetro.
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
    // GET por termino — 200 o 404
    // ------------------------------------------------------------------
    public async Task<TerminoClave> ObtenerPorTerminoAsync(string termino)
    {
        // El repositorio solo consulta activo = 1: un retirado "no existe"
        // desde afuera (C1 / Artículo 4), aunque la fila siga en la base.
        TerminoClave? existente = await _repositorio.ObtenerPorTerminoAsync(termino);

        if (existente is null)
        {
            throw new NoEncontradoExcepcion("No existe un término clave con ese termino.");
        }

        return existente;
    }

    // ------------------------------------------------------------------
    // POST — Historia 6: registrar un término (6_contracts.md §2)
    // ------------------------------------------------------------------
    public async Task<TerminoClave> CrearAsync(CrearTerminoPeticion peticion)
    {
        // Lista que va acumulando TODOS los problemas de una vez.
        var detalles = new List<DetalleValidacion>();

        // 1) Los dos campos obligatorios del contrato §2.
        ValidarObligatorio(detalles, "termino", peticion.Termino);
        ValidarObligatorio(detalles, "terminoIngles", peticion.TerminoIngles);

        // Si algo falló, el Middleware convertirá esto en 422 {error, detalles}.
        LanzarSiHayDetalles(detalles);

        // 2) El término ya existe — activo o retirado → 409 (C3 / D-v1-11):
        // la clave natural sigue ocupada aunque el registro esté inactivo.
        // (El quickstart lo prueba: crear → borrar → crear otra vez → 409.)
        if (await _repositorio.ExisteAsync(peticion.Termino!))
        {
            throw new ConflictoExcepcion("Ya existe un registro con ese identificador.");
        }

        // Todo en regla → se arma el modelo y se pide persistirlo.
        var termino = new TerminoClave
        {
            Termino = peticion.Termino!,           // el "!" es seguro: ValidarObligatorio ya garantizó que no es null
            TerminoIngles = peticion.TerminoIngles!,
            Activo = true                           // nace activo (DEFAULT 1)
        };

        // La clave la decidió quien registra: el INSERT devuelve las filas
        // afectadas, no un id autogenerado.
        await _repositorio.CrearAsync(termino);
        return termino;
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO (Artículo 8 + §2)
    // ------------------------------------------------------------------
    public async Task<TerminoClave> ReemplazarAsync(string termino, ReemplazarTerminoPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // Los mismos dos obligatorios que el POST.
        ValidarObligatorio(detalles, "termino", peticion.Termino);
        ValidarObligatorio(detalles, "terminoIngles", peticion.TerminoIngles);

        // El termino del cuerpo debe COINCIDIR con el de la URL: un PUT
        // re-declara la identidad natural, no la renombra (§2 → 422).
        // Por eso este verbo tampoco tiene 409: con la clave fija por la
        // URL no puede nacer una colisión con otro término.
        if (peticion.Termino is not null && peticion.Termino != termino)
        {
            detalles.Add(new DetalleValidacion("termino", "El termino del cuerpo no coincide con el de la URL."));
        }

        LanzarSiHayDetalles(detalles);

        // Primero la forma (422)… luego ¿existe y está activo? (404, C4).
        _ = await ObtenerPorTerminoAsync(termino);

        var reemplazado = new TerminoClave
        {
            Termino = termino,                          // la clave viene de la URL, no del body
            TerminoIngles = peticion.TerminoIngles!,    // único campo editable de este recurso
            Activo = true                               // si estaba retirado, el UPDATE no matchea → 404 arriba
        };

        int filas = await _repositorio.ReemplazarAsync(reemplazado);

        // 0 filas = no existía o estaba retirado (activo = 0) → 404 (C4).
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un término clave con ese termino.");
        }

        return reemplazado;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección PARCIAL (Historia 2 / §2: "corrige terminoIngles")
    // ------------------------------------------------------------------
    public async Task<TerminoClave> ActualizarParcialAsync(string termino, ActualizarTerminoParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // `campos` lleva los nombres de los que el cliente SÍ envió.
        var campos = new List<string>();

        // Único campo editable: solo se valida si llegó ("" → 422).
        if (peticion.TerminoIngles is not null)
        {
            ValidarObligatorio(detalles, "terminoIngles", peticion.TerminoIngles);
            campos.Add("terminoIngles");
        }

        // El `termino` NO tiene cláusula aquí: es la identidad, no un dato
        // editable por ningún verbo que no sea crear/retirar (§2).

        // Primero la forma de lo que llegó (422)…
        LanzarSiHayDetalles(detalles);

        // …después: ¿existe y está activo? (404).
        TerminoClave existente = await ObtenerPorTerminoAsync(termino);

        // PATCH sin ningún campo: no hay nada que corregir → 200 con lo actual.
        if (campos.Count == 0)
        {
            return existente;
        }

        // Se arma el objeto COMPLETO mezclando lo enviado sobre lo existente:
        // el repositorio escribe una fila válida entera sin SQL dinámico.
        var actualizado = new TerminoClave
        {
            Termino = existente.Termino,                        // la clave no se toca
            TerminoIngles = peticion.TerminoIngles ?? existente.TerminoIngles,
            Activo = existente.Activo                            // un PATCH jamás cambia el estado lógico
        };

        await _repositorio.ActualizarParcialAsync(actualizado, campos);
        return actualizado;                         // 200 con el objeto completo (el resto, intacto)
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (borrado LÓGICO, Historia 3 / Artículo 4)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(string termino)
    {
        // UPDATE ... SET activo = 0 WHERE termino = @termino AND activo = 1
        // Un segundo DELETE no matchea ninguna fila → 404 (C4).
        int filas = await _repositorio.RetirarAsync(termino);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un término clave con ese termino.");
        }

        // La fila NO se borra: la clave sigue ocupada para el 409 del POST (C1 / D-v1-11).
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
