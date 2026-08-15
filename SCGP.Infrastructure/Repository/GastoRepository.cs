using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class GastoRepository : IGastoRepository
    {
        private readonly ApplicationDbContext _context;

        public GastoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Gasto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        // ==========================
        // ADMIN
        // ==========================

        public async Task<IEnumerable<Gasto>> ObtenerGastosAsync(int pagina, int tamaño)
        {
            return await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .AsNoTracking()
                .OrderByDescending(g => g.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Gastos.CountAsync();
        }

        public async Task<IEnumerable<Gasto>> BuscarGastosAsync(string valor, int pagina, int tamaño)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(g =>
                    g.Descripcion.ToLower().Contains(busqueda) ||
                    g.Categoria.NombreCategoria.ToLower().Contains(busqueda) ||
                    g.TipoPago.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderByDescending(g => g.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(g =>
                    g.Descripcion.ToLower().Contains(busqueda) ||
                    g.Categoria.NombreCategoria.ToLower().Contains(busqueda) ||
                    g.TipoPago.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        // ==========================
        // USUARIO
        // ==========================

        public async Task<IEnumerable<Gasto>> ObtenerGastosPorUsuarioAsync(int usuarioId, int pagina, int tamaño)
        {
            return await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .Where(g => g.UsuarioId == usuarioId)
                .AsNoTracking()
                .OrderByDescending(g => g.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarPorUsuarioAsync(int usuarioId)
        {
            return await _context.Gastos
                .CountAsync(g => g.UsuarioId == usuarioId);
        }

        public async Task<IEnumerable<Gasto>> BuscarGastosPorUsuarioAsync(int usuarioId, string valor, int pagina, int tamaño)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .Where(g => g.UsuarioId == usuarioId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(g =>
                    g.Descripcion.ToLower().Contains(busqueda) ||
                    g.Categoria.NombreCategoria.ToLower().Contains(busqueda) ||
                    g.TipoPago.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderByDescending(g => g.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.TipoPago)
                .Where(g => g.UsuarioId == usuarioId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(g =>
                    g.Descripcion.ToLower().Contains(busqueda) ||
                    g.Categoria.NombreCategoria.ToLower().Contains(busqueda) ||
                    g.TipoPago.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task<decimal> ObtenerTotalPorUsuarioAsync(
            int usuarioId)
                {
                    return await _context.Gastos
                        .Where(g => g.UsuarioId == usuarioId)
                        .Select(g => (decimal?)g.Monto)
                        .SumAsync()
                        ?? 0m;
                }

        // ==========================
        // CRUD
        // ==========================

        public async Task CrearAsync(Gasto gasto)
        {
            await _context.Gastos.AddAsync(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Gasto gasto)
        {
            _context.Gastos.Update(gasto);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Gasto gasto)
        {
            _context.Gastos.Remove(gasto);
            await _context.SaveChangesAsync();
        }
    }
}