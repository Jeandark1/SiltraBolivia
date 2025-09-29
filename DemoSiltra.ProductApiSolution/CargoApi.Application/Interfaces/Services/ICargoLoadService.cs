using CargoApi.Application.DTOs;

namespace CargoApi.Application.Interfaces.Services
{
    public interface ICargoLoadService
    {
        Task<CargoLoadResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<CargoLoadResponseDto>> GetAllAsync();
        Task<IEnumerable<CargoLoadResponseDto>> GetByDriverIdAsync(int driverId);
        Task<IEnumerable<CargoLoadResponseDto>> GetByVehicleIdAsync(int vehicleId);
        Task<CargoLoadResponseDto> CreateAsync(CreateCargoLoadRequestDto dto);
        Task UpdateAsync(int id, UpdateCargoLoadRequestDto dto);
        Task CancelAsync(int id, CancelCargoLoadRequestDto dto);
        Task CompleteAsync(int id, CompleteCargoLoadRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
    }
}