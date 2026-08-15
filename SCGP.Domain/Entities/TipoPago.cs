namespace SCGP.Domain.Entities
{
    public class TipoPago
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
    }
}