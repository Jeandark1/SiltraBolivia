using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IPackageLoadRepository : IRepository<PackageLoad>
    {
        Task<IEnumerable<PackageLoad>> GetByCargoLoadIdAsync(int cargoLoadId);
        Task<IEnumerable<PackageLoad>> GetByClientIdAsync(int clientId);
        Task<IEnumerable<PackageLoad>> GetByVehicleIdAsync(int vehicleId);
        Task<PackageLoad?> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
        Task<bool> AssignVehicleAsync(int packageId, int vehicleId, int assignedById);
        Task<bool> UpdateStatusAsync(int packageId, int updatedById, string notes, int status);
        Task<bool> MarkAsPaidAsync(int packageId, int markedById, decimal? amount, DateTime? paymentDate);
    }
}