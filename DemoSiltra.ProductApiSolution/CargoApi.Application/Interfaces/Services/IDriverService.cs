using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IDriverService
    {
        Task<DriverResponseDto> GetDriverByIdAsync(int id);
        Task<DriverResponseDto> GetDriverByUserIdAsync(int userId);
        Task<DriverResponseDto> GetDriverByLicenseNumberAsync(string licenseNumber);
        Task<IEnumerable<DriverResponseDto>> GetDriversByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<DriverResponseDto>> GetAvailableDriversAsync();
        Task<IEnumerable<DriverResponseDto>> GetAllDriversAsync();
        Task<DriverResponseDto> CreateDriverAsync(CreateDriverRequestDto driverDto);
        Task UpdateDriverAsync(int id, UpdateDriverRequestDto driverDto);
        Task DeleteDriverAsync(int id);
        Task ChangeDriverStatusAsync(int id, bool isActive);
        Task ChangeVerificationStatusAsync(int id, VerificationStatus status);
    }
}