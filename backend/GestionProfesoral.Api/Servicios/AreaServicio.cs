using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;
using System.Globalization;

namespace GestionProfesoral.Api.Servicios;

// Reglas de negocio de `area_conocimiento` (Historia 5 + 2_spec.md C2 y C3).
// Aquí viven TODAS las validaciones de la versión: la base de datos no calcula
// nada por su cuenta (5_data_model.md, "Frontera BD ↔ API").
// No conoce HTTP ni el motor de datos: solo valida y delega en el repositorio.
//
// Nace con el molde aprobado en la compuerta (D-v1-12): misma forma que
// ProgramaServicio — misma ValidarLimite, mismas auxiliares de validación.
public class AreaServicio : IServicioArea
{
    // El repositorio llega por inyección de dependencias como INTERFAZ:
    // este servicio no sabe qué motor hay debajo (Artículo 3).
    private readonly IRepositorioArea _repositorio;

    public AreaServicio(IRepositorioArea repositorio)
    {
        _repositorio = repositorio;
    }

    // ------------------------------------------------------------------
    // GET — listado paginado (Historia 8 / C6)
    // ------------------------------------------------------------------
    public async Task<PagedResult<AreaConocimiento>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);                            // 422 si no cumple la regla
        int total = await _repositorio.ContarActivasAsync();                  // total GLOBAL (sin límite)
        List<AreaConocimiento> datos = await _repositorio.ObtenerTodosAsync(limite);  // solo la página

        return new PagedResult<AreaConocimiento> { Total = total, Limite = limite, Datos = datos };
    }

    // Valida el parámetro ?limite= de los CINCO listados (misma que en programa).
    // Devuelve 20 cuando no se envió.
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
    public async Task<AreaConocimiento> ObtenerPorIdAsync(string id)
    {
        // El repositorio solo consulta activo = 1: una retirada "no existe"
        // desde afuera (C1 / Artículo 4), aunque la fila siga en la base.
        AreaConocimiento? area = await _repositorio.ObtenerPorIdAsync(id);

        if (area is null)
        {
            throw new NoEncontradoExcepcion("No existe un área de conocimiento con ese id.");
        }

        return area;
    }

    // ------------------------------------------------------------------
    // POST — Historia 5: registrar un área del catálogo institucional
    // ------------------------------------------------------------------
    public async Task<AreaConocimiento> CrearAsync(CrearAreaPeticion peticion)
    {
        // Lista que va acumulando TODOS los problemas de una vez.
        var detalles = new List<DetalleValidacion>();

        // 1) Los cuatro campos obligatorios de la Historia 5.
        ValidarObligatorio(detalles, "id", peticion.Id);
        ValidarObligatorio(detalles, "granArea", peticion.GranArea);
        ValidarObligatorio(detalles, "area", peticion.Area);
        ValidarObligatorio(detalles, "disciplina", peticion.Disciplina);

        // 2) El id del catálogo cabe en VARCHAR(6): hasta 6 caracteres (C2).
        //    (Nótese que los códigos reales son de 4: '1A01', '5C01' … — el
        //    "exactamente 6" del 6_contracts.md §1 era un erratum; ver el
        //    registro de corrección en 4_research.md.)
        if (peticion.Id is not null && peticion.Id.Length > 6)
        {
            detalles.Add(new DetalleValidacion("id", "El id no puede superar los 6 caracteres."));
        }

        // Si algo falló, el Middleware convertirá esto en 422 {error, detalles}.
        LanzarSiHayDetalles(detalles);

        // 3) El id natural ya existe — activo o retirado → 409 (C3/D-v1-11):
        // el código del catálogo sigue ocupado aunque el registro esté inactivo.
        if (await _repositorio.ExisteAsync(peticion.Id!))
        {
            throw new ConflictoExcepcion("Ya existe un registro con ese identificador.");
        }

        // Todo en regla → se arma el modelo y se pide persistirlo.
        var area = new AreaConocimiento
        {
            Id = peticion.Id!,          // el "!" es seguro: ValidarObligatorio ya garantizó que no es null
            GranArea = peticion.GranArea!,
            Area = peticion.Area!,
            Disciplina = peticion.Disciplina!,
            Activo = true               // nace activa (DEFAULT 1)
        };

        // La clave la decidió quien registra (C2); el INSERT devuelve las filas
        // afectadas, no un id autogenerado.
        await _repositorio.CrearAsync(area);
        return area;
    }

    // ------------------------------------------------------------------
    // PUT — reemplazo COMPLETO (Artículo 8)
    // ------------------------------------------------------------------
    public async Task<AreaConocimiento> ReemplazarAsync(string id, ReemplazarAreaPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // Los mismos cuatro obligatorios que el POST.
        ValidarObligatorio(detalles, "id", peticion.Id);
        ValidarObligatorio(detalles, "granArea", peticion.GranArea);
        ValidarObligatorio(detalles, "area", peticion.Area);
        ValidarObligatorio(detalles, "disciplina", peticion.Disciplina);

        // El id del cuerpo debe caber en un VARCHAR(6) (máximo 6)…
        if (peticion.Id is not null && peticion.Id.Length > 6)
        {
            detalles.Add(new DetalleValidacion("id", "El id no puede superar los 6 caracteres."));
        }

        // …y COINCIDIR con el de la URL: un PUT "re-nombra" la identidad natural,
        // y eso no se permite (6_contracts.md §1 → 422).
        if (peticion.Id is not null && peticion.Id != id)
        {
            detalles.Add(new DetalleValidacion("id", "El id del cuerpo no coincide con el de la URL."));
        }

        LanzarSiHayDetalles(detalles);

        // Primero la forma (422)… luego ¿existe y está activa? (404, C4).
        _ = await ObtenerPorIdAsync(id);

        var area = new AreaConocimiento
        {
            Id = id,                            // el id viene de la URL, no del body
            GranArea = peticion.GranArea!,
            Area = peticion.Area!,
            Disciplina = peticion.Disciplina!,
            Activo = true                       // si estaba retirada, el UPDATE no matchea → 404 arriba
        };

        int filas = await _repositorio.ReemplazarAsync(area);

        // 0 filas = no existía o estaba retirada (activo = 0) → 404 (C4).
        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un área de conocimiento con ese id.");
        }

        return area;
    }

    // ------------------------------------------------------------------
    // PATCH — corrección PARCIAL (Historia 2)
    // ------------------------------------------------------------------
    public async Task<AreaConocimiento> ActualizarParcialAsync(string id, ActualizarAreaParcialPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        // `campos` lleva los nombres de los que el cliente SÍ envió.
        var campos = new List<string>();

        // Cada campo solo se valida si llegó: un PATCH no exige los demás.
        if (peticion.GranArea is not null)
        {
            ValidarObligatorio(detalles, "granArea", peticion.GranArea);   // "" → 422
            campos.Add("granArea");
        }
        if (peticion.Area is not null)
        {
            ValidarObligatorio(detalles, "area", peticion.Area);
            campos.Add("area");
        }
        if (peticion.Disciplina is not null)
        {
            ValidarObligatorio(detalles, "disciplina", peticion.Disciplina);
            campos.Add("disciplina");
        }

        // El `id` NO tiene cláusula aquí: no se puede cambiar por PATCH.

        // Primero la forma de lo que llegó (422)…
        LanzarSiHayDetalles(detalles);

        // …después: ¿existe y está activa? (404).
        AreaConocimiento existente = await ObtenerPorIdAsync(id);

        // PATCH sin ningún campo: no hay nada que corregir → 200 con lo actual.
        if (campos.Count == 0)
        {
            return existente;
        }

        // Se arma el objeto COMPLETO mezclando lo enviado sobre lo existente:
        // así el repositorio escribe una fila válida entera sin SQL dinámico.
        var actualizada = new AreaConocimiento
        {
            Id = existente.Id,                               // el id no se toca
            GranArea = peticion.GranArea ?? existente.GranArea,
            Area = peticion.Area ?? existente.Area,
            Disciplina = peticion.Disciplina ?? existente.Disciplina,
            Activo = existente.Activo           // un PATCH jamás cambia el estado lógico
        };

        await _repositorio.ActualizarParcialAsync(actualizada, campos);
        return actualizada;                     // 200 con el objeto completo (el resto, intacto)
    }

    // ------------------------------------------------------------------
    // DELETE — retirar (borrado LÓGICO, Historia 3 / Artículo 4)
    // ------------------------------------------------------------------
    public async Task RetirarAsync(string id)
    {
        // UPDATE ... SET activo = 0 WHERE id = @Id AND activo = 1
        // Un segundo DELETE no matchea ninguna fila → 404 (C4).
        int filas = await _repositorio.RetirarAsync(id);

        if (filas == 0)
        {
            throw new NoEncontradoExcepcion("No existe un área de conocimiento con ese id.");
        }

        // La fila NO se borra: sigue en la base para futuras consultas (C1).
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