using System.ComponentModel.DataAnnotations;

namespace SCGP.Api.Request
{
    public class IngresoEditarRequest
    {
        [Required(ErrorMessage = "La descripción es obligatoria para actualizar")]
        [MaxLength(200, ErrorMessage = "La descripción no debe exceder los 200 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateOnly Fecha { get; set; }

        [Required(ErrorMessage = "El origen es obligatorio")]
        [MaxLength(100, ErrorMessage = "El origen no debe exceder los 100 caracteres")]
        public string Origen { get; set; } = string.Empty;
    }
}
