using Microsoft.AspNetCore.Identity;

namespace SCGP.Domain.Entities
{
    public class Usuario : IdentityUser<int>
    {

        public DateOnly FechaRegistro { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        // Relaciones
        public virtual ICollection<Gasto> Gastos { get; set; } = new List<Gasto>();
        public virtual ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();
    }
}
