using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class DriverDocumentRepository : Repository<DriverDocument>, IDriverDocumentRepository
    {
        private readonly ApplicationDbContext _context;
        public DriverDocumentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DriverDocument>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<DriverDocument>> GetByDriverIdAsync(int driverId)
        {
            return await _dbSet.Where(d => d.DriverId == driverId).ToListAsync();
        }

        public async Task<IEnumerable<DriverDocument>> GetByVerificationStatusAsync(int status)
        {
            return await _dbSet.Where(d => (int)d.VerificationStatus == status).ToListAsync();
        }

        public async Task<DriverDocument> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Driver)
                .Include(d => d.VerifiedBy)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> SoftDeleteAsync(int id, string reason)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            doc.VerificationStatus = CargoApi.Domain.Enums.UserEnums.VerificationStatus.Rechazado;
            doc.RejectionReason = reason;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}