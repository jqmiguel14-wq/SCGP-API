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
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id);
        }


        public async Task<IEnumerable<Ingreso>> ObtenerIngresosPorUsuarioAsync(int usuarioId, int pagina, int tamaño)
        {
            return await _context.Ingresos
                .Where(i => i.UsuarioId == usuarioId)
                .AsNoTracking()
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarPorUsuarioAsync(int usuarioId)
        {
            return await _context.Ingresos.CountAsync(i => i.UsuarioId == usuarioId);
        }

        public async Task<IEnumerable<Ingreso>> BuscarIngresosPorUsuarioAsync(int usuarioId, string valor, int pagina, int tamaño)
        {
            var query = _context.Ingresos.Where(i => i.UsuarioId == usuarioId).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(i => i.Descripcion.ToLower().Contains(busqueda) || i.Origen.ToLower().Contains(busqueda));
            }

            return await query
                .OrderByDescending(i => i.Fecha)
                .Skip((pagina - 1) * tamaño)
                .Take(tamaño)
                .ToListAsync();
        }

        public async Task<int> ContarBusquedaPorUsuarioAsync(int usuarioId, string valor)
        {
            var query = _context.Ingresos.Where(i => i.UsuarioId == usuarioId).AsNoTracking();
            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(i => i.Descripcion.ToLower().Contains(busqueda) || i.Origen.ToLower().Contains(busqueda));
            }
            return await query.CountAsync();
        }


        public async Task<IEnumerable<Ingreso>> ObtenerIngresosAsync(int pagina, int tamaño)
        {
            return await _context.Ingresos.AsNoTracking().OrderByDescending(i => i.Fecha).Skip((pagina - 1) * tamaño).Take(tamaño).ToListAsync();
        }

        public async Task<int> ContarAsync() => await _context.Ingresos.CountAsync();

        public async Task<IEnumerable<Ingreso>> BuscarIngresosAsync(string valor, int pagina, int tamaño)
        {
            var query = _context.Ingresos.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(i => i.Descripcion.ToLower().Contains(busqueda) || i.Origen.ToLower().Contains(busqueda));
            }
            return await query.OrderByDescending(i => i.Fecha).Skip((pagina - 1) * tamaño).Take(tamaño).ToListAsync();
        }

        public async Task<int> ContarBusquedaAsync(string valor)
        {
            var query = _context.Ingresos.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(valor))
            {
                var busqueda = valor.Trim().ToLower();
                query = query.Where(i => i.Descripcion.ToLower().Contains(busqueda) || i.Origen.ToLower().Contains(busqueda));
            }
            return await query.CountAsync();
        }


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
