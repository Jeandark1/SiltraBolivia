using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICompanyDocumentRepository : IRepository<CompanyDocument>
    {
        Task<IEnumerable<CompanyDocument>> GetByCompanyIdAsync(int companyId);
        Task<IEnumerable<CompanyDocument>> GetByVerificationStatusAsync(int status);
        Task<CompanyDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
        Task<IEnumerable<CompanyDocument>> GetExpiredDocumentsAsync();
        Task<IEnumerable<CompanyDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<CompanyDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status);
    }
}