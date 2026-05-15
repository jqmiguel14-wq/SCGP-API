namespace SCGP.Application.DTOs.Gasto
{
    public class GastoDto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public string TipoPago { get; set; } = string.Empty;
        public int CategoriaId { get; set; }

        public int UsuarioId { get; set; }
        public string NombreCategoria { get; set; } = string.Empty; // Para mostrar al usuario
    }
}
