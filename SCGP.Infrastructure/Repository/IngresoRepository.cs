using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class IngresoRepository : IIngresoRepository
    {
        private readonly ApplicationDbContext _context;

        public IngresoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Ingreso?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        // ==========================
        // USUARIO
        // ==========================

        public async Task<IEnumerable<Ingreso>> ObtenerIngresosPorUsuarioAsync(int usuarioId, int pagina, int tamaño)
        {
            return await _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .Where(i => i.UsuarioId == usuarioId)
                .AsNoTracking()
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarPorUsuarioAsync(int usuarioId)
        {
            return await _context.Ingresos
                .Where(i => i.UsuarioId == usuarioId)
                .CountAsync();
        }

        public async Task<IEnumerable<Ingreso>> BuscarIngresosPorUsuarioAsync(int usuarioId, string valor, int pagina, int tamaño)
        {
            var query = _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .Where(i => i.UsuarioId == usuarioId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(i =>
                    i.Descripcion.ToLower().Contains(busqueda) ||
                    i.OrigenIngreso.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor)
        {
            var query = _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .Where(i => i.UsuarioId == usuarioId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(i =>
                    i.Descripcion.ToLower().Contains(busqueda) ||
                    i.OrigenIngreso.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        public async Task<decimal> ObtenerTotalPorUsuarioAsync(
            int usuarioId)
                {
                    return await _context.Ingresos
                        .Where(i => i.UsuarioId == usuarioId)
                        .Select(i => (decimal?)i.Monto)
                        .SumAsync()
                        ?? 0m;
                }

        // ==========================
        // ADMIN
        // ==========================

        public async Task<IEnumerable<Ingreso>> ObtenerIngresosAsync(int pagina, int tamaño)
        {
            return await _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .AsNoTracking()
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Ingresos.CountAsync();
        }

        public async Task<IEnumerable<Ingreso>> BuscarIngresosAsync(string valor, int pagina, int tamaño)
        {
            var query = _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(i =>
                    i.Descripcion.ToLower().Contains(busqueda) ||
                    i.OrigenIngreso.Nombre.ToLower().Contains(busqueda));
            }

            return await query
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.Ingresos
                .Include(i => i.OrigenIngreso)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();

                query = query.Where(i =>
                    i.Descripcion.ToLower().Contains(busqueda) ||
                    i.OrigenIngreso.Nombre.ToLower().Contains(busqueda));
            }

            return await query.CountAsync();
        }

        // ==========================
        // CRUD
        // ==========================

        public async Task CrearAsync(Ingreso ingreso)
        {
            await _context.Ingresos.AddAsync(ingreso);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Ingreso ingreso)
        {
            _context.Ingresos.Update(ingreso);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Ingreso ingreso)
        {
            _context.Ingresos.Remove(ingreso);
            await _context.SaveChangesAsync();
        }
    }
}