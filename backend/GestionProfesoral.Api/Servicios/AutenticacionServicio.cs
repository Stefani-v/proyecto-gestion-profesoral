using BCrypt.Net;
using GestionProfesoral.Api.Excepciones;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Peticiones;
using GestionProfesoral.Api.Repositorios;

namespace GestionProfesoral.Api.Servicios;

public class AutenticacionServicio : IAutenticacionServicio
{
    // Hash señuelo: se usa para que el tiempo de respuesta no delate si el
    // usuario existe. Se calcula una sola vez por proceso.
    private static readonly string HashSenyuelo = BCrypt.Net.BCrypt.HashPassword("dummy", 11);

    private readonly IAutenticacionRepositorio _repositorio;
    private readonly ITokenServicio _token;

    public AutenticacionServicio(IAutenticacionRepositorio repositorio, ITokenServicio token)
    {
        _repositorio = repositorio;
        _token = token;
    }

    public async Task<LoginRespuesta> IniciarSesionAsync(LoginPeticion peticion)
    {
        var detalles = new List<DetalleValidacion>();

        if (string.IsNullOrWhiteSpace(peticion.Username))
        {
            detalles.Add(new DetalleValidacion("username", "El nombre de usuario es obligatorio."));
        }
        if (string.IsNullOrWhiteSpace(peticion.Password))
        {
            detalles.Add(new DetalleValidacion("password", "La contraseña es obligatoria."));
        }
        if (detalles.Count > 0)
        {
            throw new ValidacionExcepcion(detalles);
        }

        string username = peticion.Username!.Trim();
        string password = peticion.Password!;

        var usuario = await _repositorio.BuscarParaLoginAsync(username);

        bool claveOk;
        if (usuario is null || !usuario.Activo)
        {
            // Se verifica contra el señuelo para no filtrar por tiempo.
            BCrypt.Net.BCrypt.Verify(password, HashSenyuelo);
            claveOk = false;
        }
        else
        {
            claveOk = BCrypt.Net.BCrypt.Verify(password, usuario.Password);
        }

        if (usuario is null || !usuario.Activo || !claveOk)
        {
            throw new NoAutenticadoExcepcion("Usuario o contraseña incorrectos.");
        }

        LoginToken generado = _token.Generar(usuario.Id, usuario.Username);

        return new LoginRespuesta
        {
            Token = generado.Token,
            ExpiraEn = generado.ExpiraEn,
            Usuario = new YoUsuario
            {
                Id = usuario.Id,
                Username = usuario.Username,
                Email = usuario.Email,
                NombreCompleto = usuario.NombreCompleto
            }
        };
    }
}
