namespace GestionProfesoral.Api.Modelos
{
    public class InteresFuturo
    {
        public int Id { get; set; }
        public int DocenteId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
