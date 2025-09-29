using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.DocumentEnums;
using CargoApi.Application.Interfaces.Repositories;
using static CargoApi.Domain.Enums.UserEnums;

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
            var result = await _context.DriverDocuments.ToListAsync();
            // Si result es una lista vacía, no es null
            return result;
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

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            doc.UserDeletion = "system"; // Aquí deberías obtener el usuario actual
            doc.DateDeletionAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<IEnumerable<DriverDocument>> GetExpiredDocumentsAsync()
        {
            var currentDate = DateTime.UtcNow;
            return await _dbSet
                .Where(d => d.ExpiryDate.HasValue 
                         && d.ExpiryDate < currentDate
                         && d.DocumentStatus != DocumentStatus.Expirado
                         && d.IsActive)
                .Include(d => d.Driver)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<DriverDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status)
        {
            return await _dbSet
                .Where(d => d.VerificationStatus == status && d.IsActive)
                .Include(d => d.Driver)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<DriverDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status)
        {
            return await _dbSet
                .Where(d => d.DocumentStatus == status && d.IsActive)
                .Include(d => d.Driver)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }
    }
}