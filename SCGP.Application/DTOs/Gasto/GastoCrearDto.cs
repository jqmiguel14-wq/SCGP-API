namespace SCGP.Application.DTOs.Gasto
{
    public class GastoCrearDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public string TipoPago { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public int UsuarioId { get; set; }
    }
}
