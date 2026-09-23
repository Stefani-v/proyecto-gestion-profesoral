namespace GestionProfesoral.Api.Modelos;

// Sobre de respuesta de TODO listado paginado (Artículo 9):

public class PagedResult<T>
{
    // Total GLOBAL de filas activas que cumplen el filtro, SIN aplicar el límite
    // así el cliente sabe si quedan más páginas.
    public int Total { get; set; }

    // El límite que se aplicó a esta página.
    public int Limite { get; set; }

    // Solo la página pedida (hasta "limite" elementos).
    public List<T> Datos { get; set; } = new();
}