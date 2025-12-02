using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.VehicleEnums;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IVehicleService
    {
        Task<VehicleResponseDto> GetByIdAsync(int id);
        Task<Vehicle> GetWithDetailsAsync(int id);
        Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesWithDetailsAsync();
        Task<IEnumerable<VehicleResponseDto>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<VehicleResponseDto>> GetByOperationalStatusAsync(OperationalStatus status);
        Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesByTypeAsync(VehicleType vehicleType);
        Task<VehicleResponseDto> UpdateOperationalStatusAsync(int id, OperationalStatus status);
        Task<VehicleResponseDto> CreateAsync(CreateVehicleRequestDto dto);
        Task<VehicleResponseDto> UpdateAsync(int id, UpdateVehicleRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
        Task<VehicleResponseDto> GetByLicensePlateAsync(string licensePlate);
        Task<VehicleResponseDto> GetByChassisNumberAsync(string chassisNumber);
        Task<VehicleResponseDto> GetByPassengerCapacityAsync(int passengerCapacity);

        //Metodos para DriverAssignment
        Task<VehicleResponseDto> AssignDriverToVehicleAsync(int vehicleId, int driverId);
        Task<IEnumerable<VehicleResponseDto>> GetVehiclesByAssignedDriverAsync(int driverId);
    }
}