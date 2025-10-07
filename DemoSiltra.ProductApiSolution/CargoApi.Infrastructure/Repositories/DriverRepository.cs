
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Infrastructure.Repositories
{
    public class DriverRepository : Repository<Driver>, IDriverRepository
    {
        public DriverRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Driver> GetByUserIdAsync(int userId)
        {

            var driver = await _context.Drivers
                    .FirstOrDefaultAsync(d => d.UserId == userId);

            if (driver == null)
                throw new KeyNotFoundException($"No se encontró un conductor con el ID de usuario {userId}");

            return driver;
        }

        public async Task<Driver> GetByLicenseNumberAsync(string licenseNumber)
        {
            var driver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber);

            if (driver == null)
                throw new KeyNotFoundException($"No se encontró un conductor con la licencia {licenseNumber}");

            return driver;
        }

        public async Task<IEnumerable<Driver>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            return await _context.Drivers
                .Where(d => d.VerificationStatus == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Driver>> GetAvailableDriversAsync()
        {
            return await _context.Drivers

                .Where(d => d.IsActive && d.IsAvailableForSharing && d.VerificationStatus == VerificationStatus.Aprobado  )
                .ToListAsync();
        }

        public async Task<IEnumerable<Driver>> GetAllWithUserDetailsAsync()
        {
            return await _context.Drivers
                .Include(d => d.User)
                .ToListAsync();
        }

        public async Task<Driver> GetWithUserDetailsAsync(int id)
        {
            var driver = await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (driver == null)
                throw new KeyNotFoundException($"No se encontró un conductor con el ID {id}");

            return driver;

        }
        
        public async Task<bool> SoftDeleteDriverAsync(int id)
        {
            var driver = await GetByIdAsync(id);
            if (driver == null) return false;

            await UpdateAsync(driver);
            return true;
        }

    }
}