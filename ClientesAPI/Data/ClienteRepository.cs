using Microsoft.EntityFrameworkCore;
using ClientesAPI.Models;

namespace ClientesAPI.Data
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Cliente>> GetAllAsync()
        {
            return await _context.Clientes
                .Where(c => c.Activo)
                .OrderBy(c => c.Apellido)
                .ThenBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Id == id && c.Activo);
        }

        public async Task<Cliente?> GetByDNIAsync(string dni)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.DNI == dni && c.Activo);
        }

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            cliente.FechaCreacion = DateTime.Now;
            cliente.Activo = true;
            
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<Cliente> UpdateAsync(Cliente cliente)
        {
            cliente.FechaModificacion = DateTime.Now;
            
            _context.Entry(cliente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
                return false;

            // Soft delete - marcar como inactivo
            cliente.Activo = false;
            cliente.FechaModificacion = DateTime.Now;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Id == id && c.Activo);
        }

        public async Task<bool> ExistsByDNIAsync(string dni, int? excludeId = null)
        {
            var query = _context.Clientes.Where(c => c.DNI == dni && c.Activo);
            
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }
            
            return await query.AnyAsync();
        }
    }
} 