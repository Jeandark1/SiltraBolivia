using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IVehicleDocumentRepository : IRepository<VehicleDocument>
    {
        Task<IEnumerable<VehicleDocument>> GetByVehicleIdAsync(int vehicleId);
        Task<IEnumerable<VehicleDocument>> GetByVerificationStatusAsync(int status);
        Task<VehicleDocument> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
    }
}