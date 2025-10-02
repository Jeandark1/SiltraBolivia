using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.VehicleEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<Vehicle> GetWithDetailsAsync(int id);
        Task<IEnumerable<Vehicle>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<Vehicle>> GetAllVehiclesWithDetailsAsync();
        Task<IEnumerable<Vehicle>> GetByOperationalStatusAsync(OperationalStatus status);
        Task<Vehicle> GetByLicensePlateAsync(string licensePlate);
        Task<Vehicle> GetByChassisNumberAsync(string chassisNumber);
        Task<Vehicle> GetByPassengerCapacityAsync(int passengerCapacity);
        Task<IEnumerable<Vehicle>> GetAllVehiclesByTypeAsync(VehicleType VehicleType);
        Task<bool> SoftDeleteAsync(int id);
        Task<bool> LicensePlateExistsAsync(string licensePlate);
        Task<bool> LicensePlateExistsAsync(string licensePlate, int excludeVehicleId);
        Task<bool> ChassisNumberExistsAsync(string chassisNumber);
        Task<bool> ChassisNumberExistsAsync(string chassisNumber, int excludeVehicleId);

        //Metodos para la informacion de DriverAssingnment
        Task<bool> AssignDriverToVehicleAsync(int vehicleId, int driverId);
        Task<IEnumerable<Vehicle>> GetVehiclesByAssignedDriverAsync(int driverId);

    }
}