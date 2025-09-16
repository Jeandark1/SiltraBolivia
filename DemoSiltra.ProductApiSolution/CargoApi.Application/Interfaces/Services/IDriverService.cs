using System;
using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Services;

public interface IDriverService
{
        Task<DriverResponseDto> GetDriverByIdAsync(int id);
        Task<DriverResponseDto> GetDriverByUserIdAsync(int userId);
        Task<DriverResponseDto> GetDriverByLicenseAsync(string licenseNumber);
        Task<IEnumerable<DriverResponseDto>> GetAllDriversAsync();
        Task<IEnumerable<DriverResponseDto>> GetDriversByStatusAsync(VerificationStatus status);
        Task<IEnumerable<DriverResponseDto>> GetAvailableDriversAsync();
        Task<DriverResponseDto> CreateDriverAsync(CreateDriverRequestDto driverDto);
        Task UpdateDriverAsync(int id, UpdateDriverRequestDto driverDto);
        Task DeleteDriverAsync(int id);
       // Task UpdateVerificationStatusAsync(int id, VerificationStatus status, string rejectionReason = null);
        Task ToggleAvailabilityAsync(int id, bool isAvailable);
}
