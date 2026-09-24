namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `linea_investigacion` (5_data_model.md).
// Las cuatro columnas coinciden en nombre con las propiedades (Dapper
// empareja sin alias, igual que en Programa): id, nombre, descripcion, activo.
public class LineaInvestigacion
{
    // id INT IDENTITY(1,1) PRIMARY KEY — lo asigna LA BASE al insertar
    // (C2 / Artículo 3: el sistema autogenera el identificador). Por eso
    // el cliente NUNCA lo manda y este recurso no tiene 409 posible.
    public int Id { get; set; }

    // nombre NVARCHAR(200) NOT NULL — obligatorio (422 si falta).
    public string Nombre { get; set; } = "";

    // descripcion NVARCHAR(MAX) NOT NULL — obligatoria (422 si falta);
    // único campo editable por PATCH (Historia 7, criterio 3).
    public string Descripcion { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Solo lo mueve el endpoint de retirar; jamás desde el cliente.
    public bool Activo { get; set; }
}
