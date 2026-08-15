using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface IOrigenIngresoRepository
    {
        Task<OrigenIngreso?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<OrigenIngreso>> ObtenerOrigenesIngresoAsync(int pagina, int tamaño);
        Task<IEnumerable<OrigenIngreso>> BuscarOrigenesIngresoAsync(string valor, int pagina, int tamaño);
        Task<bool> ExisteNombreAsync(string nombre);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        Task CrearAsync(OrigenIngreso origenIngreso);
        Task ActualizarAsync(OrigenIngreso origenIngreso);
        Task EliminarAsync(OrigenIngreso origenIngreso);
    }
}
