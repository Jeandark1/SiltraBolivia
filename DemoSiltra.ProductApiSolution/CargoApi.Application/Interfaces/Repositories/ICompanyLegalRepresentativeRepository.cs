using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICompanyLegalRepresentativeRepository : IRepository<CompanyLegalRepresentative>
    {
        Task<IEnumerable<CompanyLegalRepresentative>> GetByCompanyIdAsync(int companyId);
        Task<CompanyLegalRepresentative> GetByCompanyIdAndIdentityAsync(int companyId, string identityNumber);
        Task<CompanyLegalRepresentative> GetPrimaryRepresentativeAsync(int companyId);
        Task<IEnumerable<CompanyLegalRepresentative>> GetActiveRepresentativesAsync(int companyId);
        Task<bool> IdentityNumberExistsAsync(string identityNumber, int excludeId = 0);
        Task<bool> SoftDeleteAsync(int id);
    }
}