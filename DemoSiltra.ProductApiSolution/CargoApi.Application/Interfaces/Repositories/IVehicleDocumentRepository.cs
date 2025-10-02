using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IVehicleDocumentRepository : IRepository<VehicleDocument>
    {
        Task<IEnumerable<VehicleDocument>> GetByVehicleIdAsync(int vehicleId);
        Task<IEnumerable<VehicleDocument>> GetByVerificationStatusAsync(int status);
        Task<VehicleDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
        Task<IEnumerable<VehicleDocument>> GetExpiredDocumentsAsync();
        Task<IEnumerable<VehicleDocument>> GetDocumentsByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<VehicleDocument>> GetDocumentsByDocumentStatusAsync(DocumentStatus status);
    }
}