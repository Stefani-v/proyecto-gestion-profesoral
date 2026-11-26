namespace GestionProfesoral.Api.Peticiones;

// Body del POST /api/login. Todos los campos anulables a propósito: el
// servicio responde 422 con {error, detalles} si falta alguno.
public class LoginPeticion
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}
