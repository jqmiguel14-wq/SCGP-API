using SCGP.Application.DTOs.Gasto;

namespace SCGP.Application.Interface.Service
{
    public interface IGastoService
    {
        Task<GastoDto?> ObtenerPorIdAsync(int id);

        //  ADMIN 
        Task<IEnumerable<GastoDto>> ObtenerGastosDtosAsync(int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<IEnumerable<GastoDto>> BuscarGastosDtosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarBusquedaAsync(string valor);

        //  USUARIO 
        Task<IEnumerable<GastoDto>> ObtenerGastosPorUsuarioDtosAsync(int usuarioId, int pagina, int tamaño);
        Task<int> ContarPorUsuarioAsync(int usuarioId);
        Task<IEnumerable<GastoDto>> BuscarGastosPorUsuarioDtosAsync(int usuarioId, string valor, int pagina, int tamaño);
        Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor);
        Task<decimal> ObtenerTotalPorUsuarioAsync(int usuarioId);

        Task<GastoDto> CrearAsync(GastoCrearDto dto);
        Task<GastoDto> ActualizarAsync(int id, GastoEditarDto dto);
        Task EliminarAsync(int id);
    }
}
