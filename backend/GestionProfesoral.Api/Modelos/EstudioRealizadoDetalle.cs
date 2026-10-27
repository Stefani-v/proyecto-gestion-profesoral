namespace GestionProfesoral.Api.Modelos;

// Vista de DETALLE de un estudio realizado: los mismos campos del estudio
// MÁS sus relaciones uno a uno. En el JSON siempre aparecen las dos claves,
// con el objeto o con `null`, tal como fija 6_contracts.md para el GET por id
// y para los endpoints anidados del docente.
//
// Los listados normales usan `EstudioRealizado` (sin estas dos claves).
public class EstudioRealizadoDetalle : EstudioRealizado
{
    // null si el estudio no tiene apoyo profesoral.
    public ApoyoProfesoral? ApoyoProfesoral { get; set; }

    // null si el estudio no tiene beca.
    public Beca? Beca { get; set; }

    // Copia los campos del estudio base. Se evita duplicar el mapeo en cada
    // consulta: el repositorio siempre trae `EstudioRealizado`.
    public static EstudioRealizadoDetalle Desde(EstudioRealizado estudio)
    {
        return new EstudioRealizadoDetalle
        {
            Id = estudio.Id,
            Titulo = estudio.Titulo,
            Universidad = estudio.Universidad,
            Fecha = estudio.Fecha,
            Tipo = estudio.Tipo,
            Ciudad = estudio.Ciudad,
            Docente = estudio.Docente,
            InsAcreditada = estudio.InsAcreditada,
            Metodologia = estudio.Metodologia,
            PerfilEgresado = estudio.PerfilEgresado,
            Pais = estudio.Pais,
            Activo = estudio.Activo
        };
    }
}
