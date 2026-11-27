using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestionProfesoral.Api.Peticiones;

public class CrearUsuarioPeticion
{
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
    public string? NombreCompleto { get; set; }

    // Captura campos no declarados (password/activo en otros verbos, etc.)
    // para poder responder 422 cuando el cliente intenta editarlos.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}

public class ReemplazarUsuarioPeticion
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? NombreCompleto { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}

public class ActualizarUsuarioParcialPeticion
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? NombreCompleto { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}

public class CambiarPasswordPeticion
{
    public string? Password { get; set; }
}

public class AsignarRolPeticion
{
    public int? RolId { get; set; }
}
