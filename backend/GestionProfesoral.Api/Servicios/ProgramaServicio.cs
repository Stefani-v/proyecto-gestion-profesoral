using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using System.Globalization;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `programa` (Historias 1, 2 y 3 + 2_spec.md C5 y C6).
// Aquí viven TODAS las validaciones de la versión: la base de datos no calcula
// nada por su cuenta (5_data_model.md, "Frontera BD ↔ API").
// No conoce HTTP ni el motor de datos: solo valida y delega en el repositorio.
public class ProgramaServicio : IServicioPrograma
{
    // Los cuatro valores del CHECK de la columna tipo (5_data_model.md).
    // Si llega otro → 422 ANTES de que el motor lo rechace con un 500.
    private static readonly string[] TiposPermitidos =
        { "pregrado", "especializacion", "maestria", "doctorado" };

    // El repositorio llega por inyección de dependencias como INTERFAZ:
    // este servicio no sabe qué motor hay debajo (Artículo 3).
    private readonly IRepositorioPrograma _repositorio;

    public ProgramaServicio(IRepositorioPrograma repositorio)
    {
        _repositorio = repositorio;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (Historia 8 / C6)
    // ------------------------------------------------------------------
    public async Task<PagedResult<Programa>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);                            // 422 si no cumple la regla
        int total = await _repositorio.ContarActivosAsync();                  // total GLOBAL (sin límite)
        List<Programa> datos = await _repositorio.ObtenerTodosAsync(limite);  // solo la página

        return new PagedResult<Programa> { Total = total, Limite = limite, Datos = datos };
    }

    // Valida el parámetro ?limite= de los CINCO listados (lo reutilizarán las
    // otras tablas del paso 1). Devuelve 20 cuando no se envió.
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

        // Fuera del rango 1..100 → también 422 (D-v1-10: un límite gigante
        // anularía el propósito de la paginación).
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
    public async Task<Programa> ObtenerPorIdAsync(int id)
    {
        // El repositorio solo consulta activo = 1: un retirado "no existe"
        // desde afuera (C1 / Artículo 4), aunque la fila siga en la base.
        Programa? programa = await _repositorio.ObtenerPorIdAsync(id);

        if (programa is null)
        {
            throw new NoEncontradoExcepcion("No existe un programa con ese id.");
        }

        return programa;
    }

    // ------------------------------------------------------------------
    // POST — Historia 1: registrar un programa
    // ------------------------------------------------------------------
    public async Task<Programa> CrearAsync(CrearProgramaPeticion peticion)
    {
        // Lista que va acumulando TODOS los problemas de una vez:
        // así el 422 responde con todos los detalles y no un error cada vuelta.
        var detalles = new List<DetalleValidacion>();

        // 1) Los seis campos obligatorios de la Historia 1.
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "tipo", peticion.Tipo);
        ValidarObligatorio(detalles, "nivel", peticion.Nivel);
        ValidarObligatorio(detalles, "fechaInicio", peticion.FechaInicio);
        ValidarObligatorio(detalles, "ciudad", peticion.Ciudad);
        ValidarObligatorio(detalles, "facultad", peticion.Facultad);

        // 2) Formatos y valores permitidos.
        ValidarTipo(detalles, peticion.Tipo);
        DateOnly? fechaInicio = ParsearFecha(detalles, "fechaInicio", peticion.FechaInicio,
            "La fecha de inicio debe ser una fecha válida en formato YYYY-MM-DD.");
        DateOnly? fechaCierre = ParsearFecha(detalles, "fechaCierre", peticion.FechaCierre,
            "La fecha de cierre debe ser una fecha válida en formato YYYY-MM-DD.");

        // 3) Relación entre las dos fechas (solo si las dos se pudieron leer).
        ValidarRelacionFechas(detalles, fechaInicio, fechaCierre);

        // 4) Contadores: si no llegan se asumen 0; si llegan negativos, 422 (C5).
        int cohortes = peticion.Cohortes ?? 0;
        int graduados = peticion.Graduados ?? 0;
        ValidarNoNegativo(detalles, "cohortes", cohortes);
        ValidarNoNegativo(detalles, "graduados", graduados);

        // Si algo falló, el Middleware convertirá esto en 422 {error, detalles}.
        LanzarSiHayDetalles(detalles);

        // Todo en regla → se arma el modelo y se pide persistirlo.
        var programa = new Programa
        {
            Nombre = peticion.Nombre!,          // el "!" es seguro: ValidarObligatorio ya garantizó que no es null
            Tipo = peticion.Tipo!,
            Nivel = peticion.Nivel!,
            FechaInicio = fechaInicio!.Value,
            FechaCierre = fechaCierre,          // null = sin fecha de cierre
            Cohortes = cohortes,                // default 0
            Graduados = graduados,              // default 0
            Ciudad = peticion.Ciudad!,
            Facultad = peticion.Facultad!,
            Activo = true                       // nace activo (DEFAULT 1)
        };

        programa.Id = await _repositorio.CrearAsync(programa);   // el ID lo asigna el sistema (C2)
        return programa;
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO (Artículo 8 / C5 / D-v1-9)
    // ------------------------------------------------------------------
    public async Task<Programa> ReemplazarAsync(int id, ReemplazarProgramaPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // Los mismos seis obligatorios que el POST.
        ValidarObligatorio(detalles, "nombre", peticion.Nombre);
        ValidarObligatorio(detalles, "tipo", peticion.Tipo);
        ValidarObligatorio(detalles, "nivel", peticion.Nivel);
        ValidarObligatorio(detalles, "fechaInicio", peticion.FechaInicio);
        ValidarObligatorio(detalles, "ciudad", peticion.Ciudad);
        ValidarObligatorio(detalles, "facultad", peticion.Facultad);

        // LA DIFERENCIA CON EL POST: en un reemplazo completo, cohortes y
        // graduados también se declaran (422 si faltan). Si el cliente olvida
        // mandarlos y los reasumiéramos en 0, un PUT "borraría en silencio" los
        // contadores con los que sí contaban — justo lo que el Artículo 8 impide.
        if (peticion.Cohortes is null)
        {
            detalles.Add(new DetalleValidacion("cohortes", "El campo cohortes es obligatorio."));
        }
        if (peticion.Graduados is null)
        {
            detalles.Add(new DetalleValidacion("graduados", "El campo graduados es obligatorio."));
        }

        // Mismas reglas de formato y relación que el POST.
        ValidarTipo(detalles, peticion.Tipo);
        DateOnly? fechaInicio = ParsearFecha(detalles, "fechaInicio", peticion.FechaInicio,
            "La fecha de inicio debe ser una fecha válida en formato YYYY-MM-DD.");
        DateOnly? fechaCierre = ParsearFecha(detalles, "fechaCierre", peticion.FechaCierre,
            "La fecha de cierre debe ser una fecha válida en formato YYYY-MM-DD.");
        ValidarRelacionFechas(detalles, fechaInicio, fechaCierre);

        if (peticion.Cohortes is < 0)
        {
            ValidarNoNegativo(detalles, "cohortes", peticion.Cohortes.Value);
        }
        if (peticion.Graduados is < 0)
        {
            ValidarNoNegativo(detalles, "graduados", peticion.Graduados.Value);
        }

        LanzarSiHayDetalles(detalles);

        var programa = new Programa
        {
            Id = id,                            // el id viene de la URL, no del body
            Nombre = peticion.Nombre!,
            Tipo = peticion.Tipo!,
            Nivel = peticion.Nivel!,
            FechaInicio = fechaInicio!.Value,
            FechaCierre = fechaCierre,          // null aquí SÍ significa "quedó sin cierre"
            Cohortes = peticion.Cohortes!.Value,   // seguro: si era null, ya se lanzó 422
            Graduados = peticion.Graduados!.Value, // seguro: idem
            Ciudad = peticion.Ciudad!,
            Facultad = peticion.Facultad!,
            Activo = true                       // si estaba retirado, el UPDATE no matchea → 404 abajo
        };

        int filas = await _repositorio.ReemplazarAsync(programa);

        // 0 filas = no existía o estaba retirado (activo = 0) → 404 (C4).
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un programa con ese id.");
        }

        return programa;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección PARCIAL (Historia 2)
    // ------------------------------------------------------------------
    public async Task<Programa> ActualizarParcialAsync(int id, ActualizarProgramaParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // `campos` lleva los nombres de los que el cliente SÍ envió: es lo que
        // define qué columnas entran en el UPDATE del repositorio.
        var campos = new List<string>();

        // Cada campo solo se valida si llegó: un PATCH no exige los demás.
        if (peticion.Nombre is not null)
        {
            ValidarObligatorio(detalles, "nombre", peticion.Nombre);   // "" → 422
            campos.Add("nombre");
        }
        if (peticion.Tipo is not null)
        {
            ValidarTipo(detalles, peticion.Tipo);
            campos.Add("tipo");
        }
        if (peticion.Nivel is not null)
        {
            ValidarObligatorio(detalles, "nivel", peticion.Nivel);
            campos.Add("nivel");
        }

        DateOnly? fechaInicioEnviada = null;
        if (peticion.FechaInicio is not null)
        {
            ValidarObligatorio(detalles, "fechaInicio", peticion.FechaInicio);   // "" → 422
            fechaInicioEnviada = ParsearFecha(detalles, "fechaInicio", peticion.FechaInicio,
                "La fecha de inicio debe ser una fecha válida en formato YYYY-MM-DD.");
            campos.Add("fechaInicio");
        }

        DateOnly? fechaCierreEnviada = null;
        if (peticion.FechaCierre is not null)
        {
            // "vaciar el cierre" (dejarlo sin fecha) es semántica del PUT: en un
            // PATCH, "" o un texto ilegible no vacía nada, simplemente no cambia
            // el cierre (quédate con el existente — línea fechaCierreEfectiva).
            fechaCierreEnviada = ParsearFecha(detalles, "fechaCierre", peticion.FechaCierre,
                "La fecha de cierre debe ser una fecha válida en formato YYYY-MM-DD.");
            campos.Add("fechaCierre");
        }

        if (peticion.Cohortes is not null)
        {
            ValidarNoNegativo(detalles, "cohortes", peticion.Cohortes.Value);
            campos.Add("cohortes");
        }
        if (peticion.Graduados is not null)
        {
            // Sin restricción de dirección (D-v1 / research): corregir hacia
            // abajo también está permitido.
            ValidarNoNegativo(detalles, "graduados", peticion.Graduados.Value);
            campos.Add("graduados");
        }
        if (peticion.Ciudad is not null)
        {
            ValidarObligatorio(detalles, "ciudad", peticion.Ciudad);
            campos.Add("ciudad");
        }
        if (peticion.Facultad is not null)
        {
            ValidarObligatorio(detalles, "facultad", peticion.Facultad);
            campos.Add("facultad");
        }

        // Primero la forma de lo que llegó (422)…
        LanzarSiHayDetalles(detalles);

        // …después: ¿existe y está activo? (404). Este orden replica el del
        // contrato, que lista el 422 antes que el 404 en el PUT.
        Programa existente = await ObtenerPorIdAsync(id);

        // PATCH sin ningún campo: no hay nada que corregir → 200 con lo actual.
        if (campos.Count == 0)
        {
            return existente;
        }

        // Regla de fechas sobre los valores EFECTIVOS: lo enviado manda y lo no
        // enviado se conserva. "Sigue validando la regla de fechas si se toca
        // alguna de las dos" (6_contracts.md).
        DateOnly fechaInicioEfectiva = fechaInicioEnviada ?? existente.FechaInicio;
        DateOnly? fechaCierreEfectiva = fechaCierreEnviada ?? existente.FechaCierre;

        // Si la combinación efectiva viola la regla → 422 (la lista `detalles`
        // estaba vacía: si tuviera contenido, el primer LanzarSiHayDetalles ya
        // habría lanzado antes de llegar hasta aquí).
        ValidarRelacionFechas(detalles, fechaInicioEfectiva, fechaCierreEfectiva);
        LanzarSiHayDetalles(detalles);

        // Se arma el objeto COMPLETO mezclando lo enviado sobre lo existente:
        // así el repositorio escribe una fila válida entera sin SQL dinámico.
        var actualizado = new Programa
        {
            Id = existente.Id,
            Nombre = peticion.Nombre ?? existente.Nombre,
            Tipo = peticion.Tipo ?? existente.Tipo,
            Nivel = peticion.Nivel ?? existente.Nivel,
            FechaInicio = fechaInicioEfectiva,
            FechaCierre = fechaCierreEfectiva,
            Cohortes = peticion.Cohortes ?? existente.Cohortes,
            Graduados = peticion.Graduados ?? existente.Graduados,
            Ciudad = peticion.Ciudad ?? existente.Ciudad,
            Facultad = peticion.Facultad ?? existente.Facultad,
            Activo = existente.Activo           // un PATCH jamás cambia el estado lógico
        };

        await _repositorio.ActualizarParcialAsync(actualizado, campos);
        return actualizado;                     // 200 con el objeto completo (el resto, intacto)
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (borrado LÓGICO, Historia 3 / Artículo 4)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(int id)
    {
        // UPDATE ... SET activo = 0 WHERE id = @Id AND activo = 1
        // Un segundo DELETE no matchea ninguna fila → 404 (C4).
        int filas = await _repositorio.RetirarAsync(id);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un programa con ese id.");
        }

        // La fila NO se borra: sigue en la base para que la v2 pueda
        // consultarla con un filtro explícito (C1).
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

    // El tipo debe ser uno de los cuatro del CHECK; si no → 422 con el
    // mensaje textual del contrato.
    private static void ValidarTipo(List<DetalleValidacion> detalles, string? tipo)
    {
        if (string.IsNullOrWhiteSpace(tipo))
        {
            return;   // vacío: ya lo reportó ValidarObligatorio (evita duplicar el detalle)
        }

        if (!TiposPermitidos.Contains(tipo))   // Contains de LINQ: comparación sensible a mayúsculas
        {
            detalles.Add(new DetalleValidacion("tipo",
                "El tipo debe ser pregrado, especializacion, maestria o doctorado."));
        }
    }

    // Lee una fecha SOLO en formato estricto "YYYY-MM-DD" (C5). Cualquier otra
    // cosa ("15/01/1998", "2020-13-99", "ayer") → 422: el formato no se adivina.
    // Devuelve null si el campo no llegó (obligatorio → ya reportado; opcional → se omite).
    private static DateOnly? ParsearFecha(List<DetalleValidacion> detalles, string campo,
        string? valor, string mensajeDeError)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return null;   // ausente o vacío: nada que parsear
        }

        if (DateOnly.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly fecha))
        {
            return fecha;
        }

        detalles.Add(new DetalleValidacion(campo, mensajeDeError));
        return null;
    }

    // fecha_cierre no puede ser anterior a fecha_inicio (C5) → 422.
    private static void ValidarRelacionFechas(List<DetalleValidacion> detalles,
        DateOnly? fechaInicio, DateOnly? fechaCierre)
    {
        if (fechaInicio is not null && fechaCierre is not null && fechaCierre < fechaInicio)
        {
            detalles.Add(new DetalleValidacion("fechaCierre",
                "La fecha de cierre no puede ser anterior a la fecha de inicio."));
        }
    }

    // cohortes y graduados son enteros >= 0 (C5) → 422 si son negativos.
    private static void ValidarNoNegativo(List<DetalleValidacion> detalles, string campo, int valor)
    {
        if (valor < 0)
        {
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} no puede ser negativo."));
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
