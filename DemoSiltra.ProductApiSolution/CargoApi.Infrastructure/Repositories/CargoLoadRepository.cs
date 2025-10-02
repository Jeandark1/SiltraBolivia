using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class CargoLoadRepository : Repository<CargoLoad>, ICargoLoadRepository
    {
        private readonly ApplicationDbContext _context;
        public CargoLoadRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CargoLoad>> GetByDriverIdAsync(int driverId)
        {
            return await _dbSet.Where(c => c.DriverId == driverId).ToListAsync();
        }

        public async Task<IEnumerable<CargoLoad>> GetByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet.Where(c => c.VehicleId == vehicleId).ToListAsync();
        }

        public async Task<IEnumerable<CargoLoad>> GetByStatusAsync(int status)
        {
            return await _dbSet.Where(c => (int)c.Status_Cargo == status).ToListAsync();
        }

        public async Task<CargoLoad> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Vehicle)
                .Include(c => c.Driver)
                .Include(c => c.PackageLoads)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var cargo = await _dbSet.FindAsync(id);
            if (cargo == null) return false;
            await UpdateAsync(cargo);
            return true;
        }
        
    }
}