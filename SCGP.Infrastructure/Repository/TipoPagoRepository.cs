using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class TipoPagoRepository : ITipoPagoRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoPagoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(TipoPago tipoPago)
        {
            _context.TiposPago.Update(tipoPago);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TipoPago>> BuscarTiposPagoAsync(string valor, int pagina, int tamaño)
        {
            var query = _context.TiposPago.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(t => t.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderBy(t => t.Nombre)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.TiposPago.CountAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.TiposPago.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(t => t.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task CrearAsync(TipoPago tipoPago)
        {
            await _context.TiposPago.AddAsync(tipoPago);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            var nombreNormalizado = nombre.Trim().ToLower();
            return await _context.TiposPago
                .AnyAsync(t => t.Nombre.ToLower() == nombreNormalizado);
        }

        public async Task<IEnumerable<TipoPago>> ObtenerTiposPagoAsync(int pagina, int tamaño)
        {
            return await _context.TiposPago
                .AsNoTracking()
                .OrderBy(t => t.Nombre)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<TipoPago?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposPago
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
