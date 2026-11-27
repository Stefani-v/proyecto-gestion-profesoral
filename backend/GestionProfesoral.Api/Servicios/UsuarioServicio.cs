using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using BCrypt.Net;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public class UsuarioServicio : IUsuarioServicio
{
    private readonly IUsuarioRepositorio _repo;
    private readonly IRolRepositorio _rolRepo;

    public UsuarioServicio(IUsuarioRepositorio repo, IRolRepositorio rolRepo)
    {
        _repo = repo;
        _rolRepo = rolRepo;
    }

    public async Task<PagedResult<UsuarioListItem>> ListarAsync(string? limiteEnTexto)
    {
        int limite = ValidarLimite(limiteEnTexto);
        var (total, datos) = await _repo.ListarAsync(limite);
        return new PagedResult<UsuarioListItem> { Total = total, Limite = limite, Datos = datos };
    }

    public async Task<UsuarioDetalle> ObtenerPorIdAsync(int id)
    {
        var u = await _repo.ObtenerPorIdAsync(id);
        if (u is null) throw new NoEncontradoExcepcion("No existe un usuario con ese id.");
        return u;
    }

    public async Task<UsuarioDetalle> CrearAsync(CrearUsuarioPeticion p)
    {
        var detalles = new List<DetalleValidacion>();

        ValidarObligatorio(detalles, "username", p.Username);
        if (p.Username is not null)
        {
            if (p.Username.Length < 3 || p.Username.Length > 100)
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario debe tener entre 3 y 100 caracteres."));
            else if (!Regex.IsMatch(p.Username, @"^[A-Za-z0-9.\-_]+$"))
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario solo puede contener letras, numeros, '.', '-' y '_'."));
        }

        ValidarObligatorio(detalles, "password", p.Password);
        if (p.Password is not null && (p.Password.Length < 8 || p.Password.Length > 72))
            detalles.Add(new DetalleValidacion("password", "La contrasena debe tener entre 8 y 72 caracteres."));

        ValidarObligatorio(detalles, "email", p.Email);
        if (p.Email is not null && !EsEmailValido(p.Email))
            detalles.Add(new DetalleValidacion("email", "El correo no tiene un formato valido."));

        if (p.NombreCompleto is not null && p.NombreCompleto.Length > 200)
            detalles.Add(new DetalleValidacion("nombreCompleto", "El nombre completo no puede superar los 200 caracteres."));

        LanzarSiHayDetalles(detalles);

        string hash = BCrypt.Net.BCrypt.HashPassword(p.Password!, 11);
        try
        {
            return await _repo.CrearAsync(p.Username!, hash, p.Email!, p.NombreCompleto);
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un usuario con ese nombre de usuario o correo.");
        }
    }

    public async Task<UsuarioDetalle> ReemplazarAsync(int id, ReemplazarUsuarioPeticion p)
    {
        var detalles = new List<DetalleValidacion>();

        if (p.Extra is not null)
        {
            if (p.Extra.ContainsKey("password"))
                detalles.Add(new DetalleValidacion("password", "El campo password no es editable."));
            if (p.Extra.ContainsKey("activo"))
                detalles.Add(new DetalleValidacion("activo", "El campo activo no es editable."));
        }

        ValidarObligatorio(detalles, "username", p.Username);
        if (p.Username is not null)
        {
            if (p.Username.Length < 3 || p.Username.Length > 100)
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario debe tener entre 3 y 100 caracteres."));
            else if (!Regex.IsMatch(p.Username, @"^[A-Za-z0-9.\-_]+$"))
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario solo puede contener letras, numeros, '.', '-' y '_'."));
        }

        ValidarObligatorio(detalles, "email", p.Email);
        if (p.Email is not null && !EsEmailValido(p.Email))
            detalles.Add(new DetalleValidacion("email", "El correo no tiene un formato valido."));

        if (p.NombreCompleto is not null && p.NombreCompleto.Length > 200)
            detalles.Add(new DetalleValidacion("nombreCompleto", "El nombre completo no puede superar los 200 caracteres."));

        LanzarSiHayDetalles(detalles);

        _ = await ObtenerPorIdAsync(id);

        try
        {
            var actualizado = await _repo.ReemplazarAsync(id, p.Username!, p.Email!, p.NombreCompleto);
            if (actualizado is null) throw new NoEncontradoExcepcion("No existe un usuario con ese id.");
            return actualizado;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un usuario con ese nombre de usuario o correo.");
        }
    }

    public async Task<UsuarioDetalle> ActualizarParcialAsync(int id, ActualizarUsuarioParcialPeticion p)
    {
        var detalles = new List<DetalleValidacion>();

        if (p.Extra is not null)
        {
            if (p.Extra.ContainsKey("password"))
                detalles.Add(new DetalleValidacion("password", "El campo password no es editable."));
            if (p.Extra.ContainsKey("activo"))
                detalles.Add(new DetalleValidacion("activo", "El campo activo no es editable."));
        }

        var campos = new List<string>();

        if (p.Username is not null)
        {
            ValidarObligatorio(detalles, "username", p.Username);
            if (p.Username.Length < 3 || p.Username.Length > 100)
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario debe tener entre 3 y 100 caracteres."));
            else if (!Regex.IsMatch(p.Username, @"^[A-Za-z0-9.\-_]+$"))
                detalles.Add(new DetalleValidacion("username", "El nombre de usuario solo puede contener letras, numeros, '.', '-' y '_'."));
            campos.Add("username");
        }
        if (p.Email is not null)
        {
            ValidarObligatorio(detalles, "email", p.Email);
            if (!EsEmailValido(p.Email))
                detalles.Add(new DetalleValidacion("email", "El correo no tiene un formato valido."));
            campos.Add("email");
        }
        if (p.NombreCompleto is not null)
        {
            if (p.NombreCompleto.Length > 200)
                detalles.Add(new DetalleValidacion("nombreCompleto", "El nombre completo no puede superar los 200 caracteres."));
            campos.Add("nombreCompleto");
        }

        LanzarSiHayDetalles(detalles);

        if (campos.Count == 0)
            throw new ValidacionExcepcion("El cuerpo de la peticion no puede estar vacio.");

        var existente = await ObtenerPorIdAsync(id);

        var actualizado = new UsuarioDetalle
        {
            Id = existente.Id,
            Username = p.Username ?? existente.Username,
            Email = p.Email ?? existente.Email,
            NombreCompleto = p.NombreCompleto ?? existente.NombreCompleto,
            FechaCreacion = existente.FechaCreacion,
            Roles = existente.Roles
        };

        try
        {
            var res = await _repo.ReemplazarAsync(id, actualizado.Username, actualizado.Email, actualizado.NombreCompleto);
            if (res is null) throw new NoEncontradoExcepcion("No existe un usuario con ese id.");
            return res;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new ConflictoExcepcion("Ya existe un usuario con ese nombre de usuario o correo.");
        }
    }

    public async Task RetirarAsync(int id, string usernameActual)
    {
        var usuario = await ObtenerPorIdAsync(id);
        if (usuario.Username == usernameActual)
            throw new ConflictoExcepcion("No puede retirar su propio usuario.");

        int filas = await _repo.RetirarAsync(id);
        if (filas == 0) throw new NoEncontradoExcepcion("No existe un usuario con ese id.");
    }

    public async Task CambiarPasswordAsync(int id, CambiarPasswordPeticion p)
    {
        var detalles = new List<DetalleValidacion>();
        ValidarObligatorio(detalles, "password", p.Password);
        if (p.Password is not null && (p.Password.Length < 8 || p.Password.Length > 72))
            detalles.Add(new DetalleValidacion("password", "La contrasena debe tener entre 8 y 72 caracteres."));
        LanzarSiHayDetalles(detalles);

        _ = await ObtenerPorIdAsync(id);
        string hash = BCrypt.Net.BCrypt.HashPassword(p.Password!, 11);
        int filas = await _repo.CambiarPasswordAsync(id, hash);
        if (filas == 0) throw new NoEncontradoExcepcion("No existe un usuario con ese id.");
    }

    public async Task<bool> AsignarRolAsync(int usuarioId, int rolId)
    {
        _ = await ObtenerPorIdAsync(usuarioId);
        var rol = await _rolRepo.ObtenerRolBasicoPorIdAsync(rolId);
        if (rol is null) throw new NoEncontradoExcepcion("No existe un rol con ese id.");
        if (!rol.Activo) throw new ConflictoExcepcion("No se puede asignar un rol retirado.");

        try
        {
            return await _repo.AsignarRolAsync(usuarioId, rolId);
        }
        catch (SqlException ex) when (ex.Number == 50000)
        {
            throw new ConflictoExcepcion(ex.Message.Split('\n')[0].Trim());
        }
    }

    public async Task RetirarRolAsync(int usuarioId, int rolId)
    {
        _ = await ObtenerPorIdAsync(usuarioId);
        int filas = await _repo.RetirarRolAsync(usuarioId, rolId);
        if (filas == 0) throw new NoEncontradoExcepcion("No existe la asignacion de ese rol al usuario.");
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

    private static bool EsEmailValido(string email)
    {
        try { var a = new System.Net.Mail.MailAddress(email); return a.Address == email; }
        catch { return false; }
    }
}
