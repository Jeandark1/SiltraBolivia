using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IDriverDocumentRepository : IRepository<DriverDocument>
    {
        Task<IEnumerable<DriverDocument>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<DriverDocument>> GetByVerificationStatusAsync(int status);
        Task<DriverDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id, string reason);
    }
}