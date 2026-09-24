namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `area_conocimiento` (5_data_model.md).
// Los nombres de columna en snake_case (gran_area) no coinciden con las
// propiedades (GranArea), así que el SQL de cada consulta trae el alias
// explícito: "gran_area AS GranArea". Las demás sí coinciden.
public class AreaConocimiento
{
    // id VARCHAR(6) — el identificador lo asigna quien registra (2_spec.md C2):
    // son los códigos del catálogo institucional ('1A01', '5C01', …), así que
    // es natural y no autogenerado, igual que `termino` en términos clave.
    public string Id { get; set; } = "";

    // gran_area NVARCHAR(150) NOT NULL — obligatorio.
    public string GranArea { get; set; } = "";

    // area NVARCHAR(150) NOT NULL — obligatorio.
    public string Area { get; set; } = "";

    // disciplina NVARCHAR(150) NOT NULL — obligatorio.
    public string Disciplina { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Nunca es editable desde el cliente: solo lo cambia el endpoint de retirar.
    public bool Activo { get; set; }
}