using SCGP.Application.DTOs.Ingreso;

namespace SCGP.Application.Interface.Service
{
    public interface IIngresoService
    {
        Task<IngresoDto?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<IngresoDto>> ObtenerIngresosDtosAsync(int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<IEnumerable<IngresoDto>> BuscarIngresosDtosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarBusquedaAsync(string valor);

        Task<IEnumerable<IngresoDto>> ObtenerIngresosPorUsuarioDtosAsync(int usuarioId, int pagina, int tamaño);
        Task<int> ContarPorUsuarioAsync(int usuarioId);
        Task<IEnumerable<IngresoDto>> BuscarIngresosPorUsuarioDtosAsync(int usuarioId, string valor, int pagina, int tamaño);
        Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor);
        Task<decimal> ObtenerTotalPorUsuarioAsync(int usuarioId);

        Task<IngresoDto> CrearAsync(IngresoCrearDto dto);
        Task<IngresoDto> ActualizarAsync(int id, IngresoEditarDto dto);
        Task EliminarAsync(int id);
    }
}
