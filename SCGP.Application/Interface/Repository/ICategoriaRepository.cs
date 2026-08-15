
using SCGP.Domain.Entities;

namespace SCGP.Application.Interface.Repository
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Categoria>> ObtenerCategoriasAsync(int pagina, int tamaño);
        Task<IEnumerable<Categoria>> BuscarCategoriasAsync(string valor, int pagina, int tamaño);
        Task<bool> ExisteNombreAsync(
            string nombre,
            int idExcluir);
        Task<int> ContarAsync();
        Task<int> ContarBusquedaAsync(string valor); 


        Task CrearAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(int id);
    }
}
