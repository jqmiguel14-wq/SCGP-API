
namespace SCGP.Application.DTOs.Ingreso
{
    public class IngresoEditarDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public int OrigenIngresoId { get; set; }
    }
}
