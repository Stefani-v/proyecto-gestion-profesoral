namespace GestionProfesoral.Api.Modelos
{
    public class DocenteDepartamento
    {
        public int Id { get; set; }
        public int DocenteId { get; set; }
        public int DepartamentoId { get; set; }
        public bool Activo { get; set; } = true;
    }
}
