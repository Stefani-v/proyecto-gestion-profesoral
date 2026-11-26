namespace GestionProfesoral.Api.Servicios;

// Configuración del JWT, resuelta una sola vez en el arranque (Program.cs).
public class ConfiguracionJwt
{
    public string Clave { get; set; } = "";
    public string Emisor { get; set; } = "GestionProfesoral";
    public string Audiencia { get; set; } = "GestionProfesoral";
    public int Minutos { get; set; } = 120;
}
