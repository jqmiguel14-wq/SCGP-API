using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface IIngresoRepository
    {
        Task<Ingreso?> ObtenerPorIdAsync(int id);

        // Métodos Admin
        Task<IEnumerable<Ingreso>> ObtenerIngresosAsync(int pagina, int tamaño);
        Task<IEnumerable<Ingreso>> BuscarIngresosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);

        // Métodos Usuario (Aislamiento)
        Task<IEnumerable<Ingreso>> ObtenerIngresosPorUsuarioAsync(int usuarioId, int pagina, int tamaño);
        Task<IEnumerable<Ingreso>> BuscarIngresosPorUsuarioAsync(int usuarioId, string valor, int pagina, int tamaño);
        Task<int> ContarPorUsuarioAsync(int usuarioId);
        Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor);
        Task<decimal> ObtenerTotalPorUsuarioAsync(int usuarioId);

        Task CrearAsync(Ingreso ingreso);
        Task ActualizarAsync(Ingreso ingreso);
        Task EliminarAsync(Ingreso ingreso);
    }
}
