
namespace SCGP.Domain.Entities
{
    public class Ingreso
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public string Origen { get; set; } = string.Empty; 

        // Llave Foránea hacia Usuario
        public int UsuarioId { get; set; }

        // Propiedad de Navegación
        public virtual Usuario Usuario { get; set; } = null!;
    }
}
