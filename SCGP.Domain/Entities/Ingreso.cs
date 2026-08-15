namespace SCGP.Domain.Entities
{
    public class Ingreso
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }

        // Llave Foránea hacia Usuario
        public int UsuarioId { get; set; }
        public int OrigenIngresoId { get; set; }



        // Propiedad de Navegación
        public virtual Usuario Usuario { get; set; } = null!;
        public virtual OrigenIngreso OrigenIngreso { get; set; } = null!;
    }
}
