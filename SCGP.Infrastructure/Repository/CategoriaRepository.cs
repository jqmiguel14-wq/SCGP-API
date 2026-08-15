using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;


        public CategoriaRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }





        public async Task ActualizarAsync(
            Categoria categoria)
        {
            _context.Categorias.Update(categoria);

            await _context.SaveChangesAsync();
        }





        public async Task<IEnumerable<Categoria>> BuscarCategoriasAsync(
            string valor,
            int pagina,
            int tamaño)
        {
            var query =
                _context.Categorias
                .AsNoTracking();



            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda =
                    valor.Trim().ToLower();


                query = query.Where(c =>
                    c.NombreCategoria
                        .ToLower()
                        .Contains(busqueda)
                    ||
                    (c.Descripcion != null &&
                     c.Descripcion
                        .ToLower()
                        .Contains(busqueda)));
            }



            return await query
                .OrderBy(c => c.NombreCategoria)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }





        public async Task<int> ContarAsync()
        {
            return await _context.Categorias
                .CountAsync();
        }





        public async Task<int> ContarBusquedaAsync(
            string valor)
        {
            var query =
                _context.Categorias
                .AsNoTracking();



            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda =
                    valor.Trim().ToLower();


                query = query.Where(c =>
                    c.NombreCategoria
                    .ToLower()
                    .Contains(busqueda));
            }



            return await query.CountAsync();
        }





        public async Task CrearAsync(
            Categoria categoria)
        {
            await _context.Categorias
                .AddAsync(categoria);


            await _context.SaveChangesAsync();
        }





        public async Task<bool> ExisteNombreAsync(
            string nombre,
            int idExcluir)
        {
            var nombreNormalizado =
                nombre.Trim().ToLower();


            return await _context.Categorias
                .AnyAsync(c =>
                    c.Id != idExcluir &&
                    c.NombreCategoria
                        .ToLower()
                        == nombreNormalizado);
        }





        public async Task<IEnumerable<Categoria>> ObtenerCategoriasAsync(
            int pagina,
            int tamaño)
        {
            return await _context.Categorias
                .AsNoTracking()
                .OrderBy(c => c.NombreCategoria)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }





        public async Task<Categoria?> ObtenerPorIdAsync(
            int id)
        {
            return await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c =>
                    c.Id == id);
        }





        public async Task EliminarAsync(
            int id)
        {
            var categoria =
                await _context.Categorias
                .Include(c => c.Gastos)
                .FirstOrDefaultAsync(c =>
                    c.Id == id);



            if (categoria == null)
            {
                throw new Exception(
                    "La categoría no existe.");
            }



            if (categoria.Gastos.Any())
            {
                throw new Exception(
                    "No se puede eliminar la categoría porque tiene gastos registrados.");
            }



            _context.Categorias.Remove(categoria);


            await _context.SaveChangesAsync();
        }
    }
}