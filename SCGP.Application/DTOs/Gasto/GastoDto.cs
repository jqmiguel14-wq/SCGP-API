public class GastoDto
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateOnly Fecha { get; set; }

    public int TipoPagoId { get; set; }
    public int CategoriaId { get; set; }
    public int UsuarioId { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;
    public string TipoPago { get; set; } = string.Empty; // Nombre del tipo de pago
}