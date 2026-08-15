
namespace SCGP.Application.DTOs.Gasto
{
    public class GastoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public int TipoPagoId { get; set; }
        public int CategoriaId { get; set; }
        public int UsuarioId { get; set; }
    }
}
