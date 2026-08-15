namespace SCGP.Domain.Entities
{
    public class Gasto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        public DateOnly Fecha { get; set; }

        // Llaves Foráneas
        public int UsuarioId { get; set; }
        public int CategoriaId { get; set; }
        public int TipoPagoId { get; set; }



        // Propiedades de Navegación
        public virtual Usuario Usuario { get; set; } = null!;
        public virtual Categoria Categoria { get; set; } = null!;
        public virtual TipoPago TipoPago { get; set; } = null!;
    }
}
