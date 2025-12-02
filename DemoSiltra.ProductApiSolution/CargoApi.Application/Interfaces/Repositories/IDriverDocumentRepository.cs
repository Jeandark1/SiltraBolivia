using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IDriverDocumentRepository : IRepository<DriverDocument>
    {
        Task<IEnumerable<DriverDocument>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<DriverDocument>> GetByVerificationStatusAsync(int status);
        Task<DriverDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
        Task<IEnumerable<DriverDocument>> GetExpiredDocumentsAsync();
        Task<IEnumerable<DriverDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<DriverDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status);
    }
}