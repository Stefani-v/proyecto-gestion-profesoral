namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `termino_clave` (5_data_model.md).
// Igual que AreaConocimiento, la propiedad en PascalCase necesita el alias
// en el SQL para la columna con guion bajo: "termino_ingles AS TerminoIngles".
// Las demás (termino, activo) ya coinciden en nombre.
public class TerminoClave
{
    // termino NVARCHAR(150) PRIMARY KEY — identificador NATURAL (Historia 6:
    // "no puede haber dos términos iguales: el término es el identificador").
    // Lo decide quien registra: es texto libre, puede traer espacios y va
    // codificado en la URL (D-v1-8: nada de id autogenerado inventado).
    public string Termino { get; set; } = "";

    // termino_ingles NVARCHAR(150) NOT NULL — obligatorio; es el ÚNICO campo
    // editable (ni el PUT puede renombrar la clave: 6_contracts.md §2).
    public string TerminoIngles { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Solo lo mueve el endpoint de retirar; jamás desde el cliente.
    public bool Activo { get; set; }
}
