
using Microsoft.EntityFrameworkCore;
using SCGP.Application.Interface.Repository;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;

namespace SCGP.Infrastructure.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ApplicationDbContext _context;

        public UsuarioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> ContarAsync()
        {
            return await _context.Users.CountAsync();
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync(int pagina, int tamano)
        {
            return await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserName)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();
        }

        public async Task<IEnumerable<Usuario>> ObtenerUsuariosConMovimientosAsync(
            int pagina,
            int tamano)
                {
                    return await _context.Users
                        .Include(u => u.Gastos)
                        .Include(u => u.Ingresos)
                        .AsNoTracking()
                        .OrderBy(u => u.UserName)
                        .Skip((pagina - 1) * tamano)
                        .Take(tamano)
                        .ToListAsync();
                }
    }
}
