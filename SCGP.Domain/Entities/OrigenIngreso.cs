namespace SCGP.Domain.Entities
{
    public class OrigenIngreso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public virtual ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();
    }
}
