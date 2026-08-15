
using SCGP.Application.DTOs.Categoria;

namespace SCGP.Application.Interface.Service
{
    public interface ICategoriaService
    {
        Task<CategoriaDto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<CategoriaDto>> ObtenerCategoriasDtosAsync(int pagina, int tamaño);
        Task<IEnumerable<CategoriaDto>> BuscarCategoriasDtosAsync(string valor, int pagina, int tamaño);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor);



        Task<CategoriaDto> CrearAsync(CategoriaCrearDto dto);
        Task<CategoriaDto> ActualizarAsync(int id, CategoriaEditarDto dto);
        Task EliminarAsync(int id);
    }
}
