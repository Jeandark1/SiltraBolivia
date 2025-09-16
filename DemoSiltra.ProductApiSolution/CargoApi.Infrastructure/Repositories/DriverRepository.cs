using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class DriverRepository : Repository<Driver>, IDriverRepository
    {
        private readonly ApplicationDbContext _context;

        public DriverRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Driver> GetByIdAsync(int id)
        {
            return await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task<Driver> GetByUserIdAsync(int userId)
        {
            return await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == userId);
        }
        public async Task<Driver> GetByLicenseNumberAsync(string licenseNumber)
        {
            return await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber);
        }

        public async Task<IEnumerable<Driver>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            return await _context.Drivers
                .Include(d => d.User)
                .Where(d => d.VerificationStatus == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Driver>> GetAvailableDriversAsync()
        {
            return await _context.Drivers
                .Include(d => d.User)
                .Where(d => d.IsActive && d.IsAvailableForSharing)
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
            return await _context.Drivers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}