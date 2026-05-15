

namespace SCGP.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public string? Descripcion {  get; set; }


        public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
    }
}
