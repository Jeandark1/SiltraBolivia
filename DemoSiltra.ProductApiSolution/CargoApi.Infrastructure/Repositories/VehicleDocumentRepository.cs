using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class VehicleDocumentRepository : Repository<VehicleDocument>, IVehicleDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public VehicleDocumentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VehicleDocument>> GetByVehicleIdAsync(int vehicleId)
        {
            return await _dbSet.Where(vd => vd.VehicleId == vehicleId).ToListAsync();
        }

        public async Task<IEnumerable<VehicleDocument>> GetByVerificationStatusAsync(int status)
        {
            return await _dbSet.Where(vd => (int)vd.VerificationStatus == status).ToListAsync();
        }

        public async Task<VehicleDocument> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(vd => vd.Vehicle)
                .Include(vd => vd.VerifiedBy)
                    .ThenInclude(v => v.Driver)
                .FirstOrDefaultAsync(vd => vd.Id == id);
        }


        public async Task<bool> SoftDeleteAsync(int id)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            doc.UserDeletion = "system";
            doc.DateDeletionAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<VehicleDocument>> GetExpiredDocumentsAsync()
        {
            var currentDate = DateTime.UtcNow;
            return await _dbSet
                .Where(d => d.ExpiryDate.HasValue 
                         && d.ExpiryDate < currentDate
                         && d.DocumentStatus != DocumentStatus.Expirado
                         && d.IsActive)
                .Include(d => d.Vehicle)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<VehicleDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status)
        {
            return await _dbSet
                .Where(d => d.VerificationStatus == status && d.IsActive)
                .Include(d => d.Vehicle)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<VehicleDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status)
        {
            return await _dbSet
                .Where(d => d.DocumentStatus == status && d.IsActive)
                .Include(d => d.Vehicle)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }
    }
}