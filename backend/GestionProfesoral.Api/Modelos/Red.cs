namespace GestionProfesoral.Api.Modelos;

// Mapea la tabla `red` (5_data_model.md).
// Las cinco columnas coinciden en nombre con las propiedades (Dapper
// empareja sin alias, igual que en Programa): idr, nombre, url, pais, activo.
public class Red
{
    // idr INT IDENTITY(1,1) PRIMARY KEY — lo asigna LA BASE al insertar
    // (C2 / Artículo 3: el sistema autogenera el identificador). Por eso
    // el cliente NUNCA lo manda y este recurso no tiene 409 posible.
    public int Idr { get; set; }

    // nombre NVARCHAR(200) NOT NULL — obligatorio (422 si falta).
    public string Nombre { get; set; } = "";

    // url NVARCHAR(300) NULL — OPCIONAL (Historia 4): la representación de
    // "sin url" es `null`, no cadena vacía (el contrato la muestra como
    // null y el quickstart exige "url": null en el 201).
    public string? Url { get; set; }        // anulable: puede ser null de verdad

    // pais NVARCHAR(100) NOT NULL — obligatorio (422 si falta).
    public string Pais { get; set; } = "";

    // activo BIT NOT NULL DEFAULT 1 — borrado LÓGICO (Artículo 4).
    // Solo lo mueve el endpoint de retirar; jamás desde el cliente.
    public bool Activo { get; set; }
}
