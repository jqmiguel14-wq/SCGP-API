using System.ComponentModel.DataAnnotations;

namespace SCGP.Api.Request
{
    public class GastoEditarRequest
    {
        [Required(ErrorMessage = "La descripción es obligatoria para actualizar el gasto")]
        [MaxLength(200, ErrorMessage = "La descripción no debe exceder los 200 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateOnly Fecha { get; set; }

        [Required(ErrorMessage = "El tipo de pago es obligatorio (Efectivo, Tarjeta, etc.)")]
        [MaxLength(50, ErrorMessage = "El tipo de pago no debe exceder los 50 caracteres")]
        public string TipoPago { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public int CategoriaId { get; set; }
    }
}
