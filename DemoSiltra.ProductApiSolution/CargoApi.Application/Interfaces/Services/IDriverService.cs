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
        Task<IEnumerable<DriverResponseDto>> GetAvailableDriversAsync();
        Task<IEnumerable<DriverResponseDto>> GetDriversByStatusAsync(VerificationStatus status);
        Task<DriverResponseDto> CreateDriverAsync(CreateDriverRequestDto driverDto);
        Task UpdateDriverAsync(int id, UpdateDriverRequestDto driverDto);
        Task DeleteDriverAsync(int id);
        Task ChangeDriverStatusAsync(int id, bool isActive);
        // Task UpdateVerificationStatusAsync(int id, VerificationStatus status, string rejectionReason = null);
        Task ChangeVerificationStatusAsync(int id, VerificationStatus status);
        Task ToggleAvailabilityAsync(int id, bool isAvailable);
        
        // Eliminacion logica de un conductor
        Task SoftDeleteDriverAsync(int id);
}

