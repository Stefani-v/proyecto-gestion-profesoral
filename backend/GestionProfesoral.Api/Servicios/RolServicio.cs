using Microsoft.Data.SqlClient;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public interface IRolServicio
{
    Task<PagedResult<RolListItem>> ListarAsync(string? limiteEnTexto);
    Task<RolDetalle> ObtenerPorIdAsync(int id);
    Task<RolDetalle> CrearAsync(CrearRolPeticion peticion);
    Task<RolDetalle> ReemplazarAsync(int id, ReemplazarRolPeticion peticion);
    Task<RolDetalle> ActualizarParcialAsync(int id, ActualizarRolParcialPeticion peticion);
    Task RetirarAsync(int id);
    Task<List<Ruta>> ListarRutasAsync();
    Task<RolDetalle> ReemplazarPermisosAsync(int rolId, ReemplazarPermisosPeticion peticion);
}

public class RolServicio : IRolServicio
{
    private readonly IRolRepositorio _repo;

    public RolServicio(IRolRepositorio repo) => _repo = repo;

    public async Task<PagedResult<RolListItem>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);
        var (total, datos) = await _repo.ListarAsync(limite);
        return new PagedResult<RolListItem> { Total = total, Limite = limite, Datos = datos };
    }

    public async Task<RolDetalle> ObtenerPorIdAsync(int id)
    {
        var r = await _repo.ObtenerPorIdAsync(id);
        if (r is null) throw new NoEncontradoExcepcion("No existe un rol con ese id.");
        return r;
    }

    public async Task<RolDetalle> CrearAsync(CrearRolPeticion p)
    {
        var detalles = new List<DetalleValidacion>();
        ValidarObligatorio(detalles, "nombre", p.Nombre);
        if (p.Nombre is not null)
        {
            if (p.Nombre.Length < 2 || p.Nombre.Length > 100)
                detalles.Add(new DetalleValidacion("nombre", "El nombre debe tener entre 2 y 100 caracteres."));
        }
        if (p.Descripcion is not null && p.Descripcion.Length > 500)
            detalles.Add(new DetalleValidacion("descripcion", "La descripcion no puede superar los 500 caracteres."));
        LanzarSiHayDetalles(detalles);

        try
        {
            return await _repo.CrearAsync(p.Nombre!, p.Descripcion);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un rol con ese nombre.");
        }
    }

    public async Task<RolDetalle> ReemplazarAsync(int id, ReemplazarRolPeticion p)
    {
        var detalles = new List<DetalleValidacion>();
        ValidarObligatorio(detalles, "nombre", p.Nombre);
        if (p.Nombre is not null && (p.Nombre.Length < 2 || p.Nombre.Length > 100))
            detalles.Add(new DetalleValidacion("nombre", "El nombre debe tener entre 2 y 100 caracteres."));
        if (p.Descripcion is not null && p.Descripcion.Length > 500)
            detalles.Add(new DetalleValidacion("descripcion", "La descripcion no puede superar los 500 caracteres."));
        LanzarSiHayDetalles(detalles);

        _ = await ObtenerPorIdAsync(id);

        try
        {
            var actualizado = await _repo.ReemplazarAsync(id, p.Nombre!, p.Descripcion);
            if (actualizado is null) throw new NoEncontradoExcepcion("No existe un rol con ese id.");
            return actualizado;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un rol con ese nombre.");
        }
    }

    public async Task<RolDetalle> ActualizarParcialAsync(int id, ActualizarRolParcialPeticion p)
    {
        var detalles = new List<DetalleValidacion>();
        var campos = new List<string>();

        if (p.Nombre is not null)
        {
            ValidarObligatorio(detalles, "nombre", p.Nombre);
            if (p.Nombre.Length < 2 || p.Nombre.Length > 100)
                detalles.Add(new DetalleValidacion("nombre", "El nombre debe tener entre 2 y 100 caracteres."));
            campos.Add("nombre");
        }
        if (p.Descripcion is not null)
        {
            if (p.Descripcion.Length > 500)
                detalles.Add(new DetalleValidacion("descripcion", "La descripcion no puede superar los 500 caracteres."));
            campos.Add("descripcion");
        }

        LanzarSiHayDetalles(detalles);

        if (campos.Count == 0)
            throw new ValidacionExcepcion("El cuerpo de la peticion no puede estar vacio.");

        var existente = await ObtenerPorIdAsync(id);

        try
        {
            var actualizado = await _repo.ReemplazarAsync(id,
                p.Nombre ?? existente.Nombre,
                p.Descripcion ?? existente.Descripcion);
            if (actualizado is null) throw new NoEncontradoExcepcion("No existe un rol con ese id.");
            return actualizado;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un rol con ese nombre.");
        }
    }

    public async Task RetirarAsync(int id)
    {
        int filas = await _repo.RetirarAsync(id);
        if (filas == 0) throw new NoEncontradoExcepcion("No existe un rol con ese id.");
    }

    public async Task<List<Ruta>> ListarRutasAsync() => await _repo.ListarRutasAsync();

    public async Task<RolDetalle> ReemplazarPermisosAsync(int rolId, ReemplazarPermisosPeticion p)
    {
        _ = await ObtenerPorIdAsync(rolId);

        if (p.Rutas is null)
            throw new ValidacionExcepcion(new DetalleValidacion("rutas", "El campo rutas es obligatorio."));

        var rutasValidas = await _repo.ListarRutasAsync();
        var clavesValidas = rutasValidas.Select(r => r.Clave).ToHashSet();

        foreach (var clave in p.Rutas)
        {
            if (!clavesValidas.Contains(clave))
                throw new ValidacionExcepcion(new DetalleValidacion("rutas", $"La ruta {clave} no existe o no esta activa."));
        }

        try
        {
            await _repo.ReemplazarPermisosAsync(rolId, p.Rutas.Distinct().ToList());
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            throw new ConflictoExcepcion(ex.Message.Split('\n')[0].Trim());
        }

        return await ObtenerPorIdAsync(rolId);
    }

    private static int ValidarLimite(string? texto)
    {
        if (texto is null) return 20;
        if (!int.TryParse(texto, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out int limite))
            throw new ValidacionExcepcion(new DetalleValidacion("limite", "El limite debe ser un numero entero."));
        if (limite < 1 || limite > 100)
            throw new ValidacionExcepcion(new DetalleValidacion("limite", "El limite debe estar entre 1 y 100."));
        return limite;
    }

    private static void ValidarObligatorio(List<DetalleValidacion> detalles, string campo, string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            detalles.Add(new DetalleValidacion(campo, $"El campo {campo} es obligatorio."));
    }

    private static void LanzarSiHayDetalles(List<DetalleValidacion> detalles)
    {
        if (detalles.Count > 0) throw new ValidacionExcepcion(detalles);
    }
}
