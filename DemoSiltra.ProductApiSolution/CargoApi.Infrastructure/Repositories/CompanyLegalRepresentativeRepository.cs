using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.DocumentEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class CompanyLegalRepresentativeRepository : Repository<CompanyLegalRepresentative>, ICompanyLegalRepresentativeRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyLegalRepresentativeRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyLegalRepresentative>> GetByCompanyIdAsync(int companyId)
        {
            return await _context.CompanyLegalRepresentatives
                .Where(clr => clr.CompanyId == companyId)
                .ToListAsync();
        }
        public async Task<CompanyLegalRepresentative> GetByCompanyIdAndIdentityAsync(int companyId, string identityNumber)
        {
            return await _context.CompanyLegalRepresentatives
                .FirstOrDefaultAsync(clr => clr.CompanyId == companyId && clr.IdentityNumber == identityNumber);
        }

        public async Task<CompanyLegalRepresentative> GetPrimaryRepresentativeAsync(int companyId)
        {
            return await _context.CompanyLegalRepresentatives
                .FirstOrDefaultAsync(clr => clr.CompanyId == companyId && clr.IsPrimary);
        }
        public async Task<bool> IdentityNumberExistsAsync(string identityNumber, int excludeId = 0)
        {
            return await _context.CompanyLegalRepresentatives
                .AnyAsync(clr => clr.IdentityNumber == identityNumber && clr.Id != excludeId);
        }
        public async Task<IEnumerable<CompanyLegalRepresentative>> GetActiveRepresentativesAsync(int companyId)
        {
            return await _context.CompanyLegalRepresentatives
                .Where(clr => clr.CompanyId == companyId && clr.IsActive)
                .ToListAsync();
        }
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var load = await _dbSet.FindAsync(id);
            if (load == null) return false;
            load.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAllPrimariesAsync(int companyId, int excludeId = 0)
        {
            var primaries = await _context.CompanyLegalRepresentatives
                .Where(clr => clr.CompanyId == companyId && clr.IsPrimary && clr.Id != excludeId)
                .ToListAsync();

            foreach (var primary in primaries)
            {
                primary.IsPrimary = false;
            }

            if (primaries.Any())
            {
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}