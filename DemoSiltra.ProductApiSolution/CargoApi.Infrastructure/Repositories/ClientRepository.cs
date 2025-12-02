using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoApi.Infrastructure.Repositories
{
    public class ClientRepository : Repository<DataClient>, IClientRepository
    {
        public ClientRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<DataClient> GetByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("El ID de usuario debe ser mayor que cero.", nameof(userId));
           
            var client = await _context.DataClients
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (client == null)
                throw new KeyNotFoundException($"No se encontró un cliente con el ID {userId}");

            return client;

        }

        public async Task<IEnumerable<DataClient>> GetActiveClientsAsync()
        {
            return await _context.DataClients
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<DataClient>> GetAllWithUserDetailsAsync()
        {
            return await _context.DataClients
                .Include(c => c.User)
                .ToListAsync();
        }

        public async Task<DataClient> GetWithUserDetailsAsync(int id)
        {

            var client = await _context.DataClients
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (client == null)
                throw new KeyNotFoundException($"No se encontró un cliente con el ID {id}");

            return client;
        }

        public async Task<bool> SoftDeleteClientAsync(int id)
        {
            var client = await GetByIdAsync(id);
            if (client == null) return false;

            await UpdateAsync(client);
            return true;
        }

        public async Task<bool> ExistsByUserIdAsync(int userId)
        {
            return await _context.DataClients
                .AnyAsync(c => c.UserId == userId);
        }

    }
}