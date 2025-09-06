using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICompanyDocumentRepository : IRepository<CompanyDocument>
    {
        Task<IEnumerable<CompanyDocument>> GetByCompanyIdAsync(int companyId);
        Task<IEnumerable<CompanyDocument>> GetByVerificationStatusAsync(int status);
        Task<CompanyDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
    }
}