using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class CompanyDocumentRepository : Repository<CompanyDocument>, ICompanyDocumentRepository
    {
        private readonly ApplicationDbContext _context;
        public CompanyDocumentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyDocument>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<CompanyDocument>> GetByCompanyIdAsync(int companyId)
        {
            return await _dbSet.Where(d => d.CompanyId == companyId).ToListAsync();
        }

        public async Task<IEnumerable<CompanyDocument>> GetByVerificationStatusAsync(int status)
        {
            return await _dbSet.Where(d => (int)d.VerificationStatus == status).ToListAsync();
        }

        public async Task<CompanyDocument> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(d => d.Company)
                .Include(d => d.VerifiedBy)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var doc = await _dbSet.FindAsync(id);
            if (doc == null) return false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CompanyDocument>> GetExpiredDocumentsAsync()
        {
            var currentDate = DateTime.UtcNow.Date;
            return await _dbSet
                .Where(d => d.ExpiryDate.HasValue 
                         && d.ExpiryDate.Value.Date < currentDate
                         && d.DocumentStatus != DocumentStatus.Expirado
                         && d.IsActive)
                .Include(d => d.Company)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<CompanyDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status)
        {
            return await _dbSet
                .Where(d => d.VerificationStatus == status && d.IsActive)
                .Include(d => d.Company)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<CompanyDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status)
        {
            return await _dbSet
                .Where(d => d.DocumentStatus == status && d.IsActive)
                .Include(d => d.Company)
                .Include(d => d.VerifiedBy)
                .ToListAsync();
        }
    }
}