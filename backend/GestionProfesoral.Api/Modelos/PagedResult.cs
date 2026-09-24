namespace GestionProfesoral.Api.Modelos;

// Sobre de respuesta de TODO listado paginado (Artículo 9):
// {"total": 42, "limite": 5, "datos": [...]}
// Es genérico (<T>) porque los cinco recursos de la v1 lo reutilizan igual.
public class PagedResult<T>
{
    // Total GLOBAL de filas activas que cumplen el filtro, SIN aplicar el límite
    // (2_spec.md C6 / D-v1-10): así el cliente sabe si quedan más páginas.
    public int Total { get; set; }

    // El límite que se aplicó a esta página: default 20, rango 1..100 (C6).
    public int Limite { get; set; }

    // Solo la página pedida (hasta "limite" elementos).
    public List<T> Datos { get; set; } = new();
}
