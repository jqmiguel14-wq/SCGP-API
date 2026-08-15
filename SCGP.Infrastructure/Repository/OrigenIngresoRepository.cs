using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class OrigenIngresoRepository : IOrigenIngresoRepository
    {
        private readonly ApplicationDbContext _context;

        public OrigenIngresoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(OrigenIngreso origenIngreso)
        {
            _context.OrigenesIngreso.Update(origenIngreso);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<OrigenIngreso>> BuscarOrigenesIngresoAsync(string valor, int pagina, int tamaño)
        {
            var query = _context.OrigenesIngreso.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(o => o.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderBy(o => o.Nombre)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.OrigenesIngreso.CountAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.OrigenesIngreso.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(o => o.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task CrearAsync(OrigenIngreso origenIngreso)
        {
            await _context.OrigenesIngreso.AddAsync(origenIngreso);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            var nombreNormalizado = nombre.Trim().ToLower();
            return await _context.OrigenesIngreso
                .AnyAsync(o => o.Nombre.ToLower() == nombreNormalizado);
        }

        public async Task<IEnumerable<OrigenIngreso>> ObtenerOrigenesIngresoAsync(int pagina, int tamaño)
        {
            return await _context.OrigenesIngreso
                .AsNoTracking()
                .OrderBy(o => o.Nombre)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<OrigenIngreso?> ObtenerPorIdAsync(int id)
        {
            return await _context.OrigenesIngreso
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task EliminarAsync(OrigenIngreso origenIngreso)
        {
            _context.OrigenesIngreso.Remove(origenIngreso);

            await _context.SaveChangesAsync();
        }
    }
}
