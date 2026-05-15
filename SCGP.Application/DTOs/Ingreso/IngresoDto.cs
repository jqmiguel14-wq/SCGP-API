namespace SCGP.Application.DTOs.Ingreso
{
    public class IngresoDto
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateOnly Fecha { get; set; }
        public string Origen { get; set; } = string.Empty;

        public int UsuarioId { get; set; }
    }
}
