using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface ICargoLoadRepository : IRepository<CargoLoad>
    {
        Task<IEnumerable<CargoLoad>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<CargoLoad>> GetByVehicleIdAsync(int vehicleId);
        Task<IEnumerable<CargoLoad>> GetByStatusAsync(int status);
        Task<CargoLoad> GetWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id);
    }
}