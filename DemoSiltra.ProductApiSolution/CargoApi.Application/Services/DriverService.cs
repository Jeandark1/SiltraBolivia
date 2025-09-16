using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.GeneralEnums;
using CargoApi.Application.Common.Utils;

namespace CargoApi.Application.Services
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepository _driverRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public DriverService(IDriverRepository driverRepository, IMapper mapper, ICurrentUserService currentUserService)
        {
            _driverRepository = driverRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<DriverResponseDto> GetDriverByIdAsync(int id)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<DriverResponseDto> GetDriverByUserIdAsync(int userId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(userId);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con UserId {userId} no encontrado");

            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<DriverResponseDto> GetDriverByLicenseNumberAsync(string licenseNumber)
        {
            var driver = await _driverRepository.GetByLicenseNumberAsync(licenseNumber);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con licencia {licenseNumber} no encontrado");

            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetDriversByVerificationStatusAsync(VerificationStatus status)
        {
            var drivers = await _driverRepository.GetByVerificationStatusAsync(status);
            return _mapper.Map<IEnumerable<DriverResponseDto>>(drivers);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetAvailableDriversAsync()
        {
            var drivers = await _driverRepository.GetAvailableDriversAsync();
            return _mapper.Map<IEnumerable<DriverResponseDto>>(drivers);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllWithUserDetailsAsync();
            return _mapper.Map<IEnumerable<DriverResponseDto>>(drivers);
        }

        public async Task<DriverResponseDto> CreateDriverAsync(CreateDriverRequestDto driverDto)
        {
            // Verificar si ya existe un conductor con el mismo número de licencia
            var existingDriver = await _driverRepository.GetByLicenseNumberAsync(driverDto.LicenseNumber);
            if (existingDriver != null)
                throw new InvalidOperationException("Ya existe un conductor con este número de licencia");

            var driver = _mapper.Map<Driver>(driverDto);
            // Setear información de auditoría si es necesario
            var currentUserId = _currentUserService.GetCurrentUserId();
            // driver.UserRegistry = currentUserId ?? "system";

            var createdDriver = await _driverRepository.AddAsync(driver);
            return _mapper.Map<DriverResponseDto>(createdDriver);
        }

        public async Task UpdateDriverAsync(int id, UpdateDriverRequestDto driverDto)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            _mapper.Map(driverDto, driver);
            // Setear información de auditoría si es necesario
            var currentUserId = _currentUserService.GetCurrentUserId();
            // driver.UserModification = currentUserId;

            await _driverRepository.UpdateAsync(driver);
        }

        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            await _driverRepository.DeleteAsync(driver);
        }

        public async Task ChangeDriverStatusAsync(int id, bool isActive)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            driver.IsActive = isActive;
            // Setear información de auditoría si es necesario
            var currentUserId = _currentUserService.GetCurrentUserId();
            // driver.UserModification = currentUserId;

            await _driverRepository.UpdateAsync(driver);
        }

        public async Task ChangeVerificationStatusAsync(int id, VerificationStatus status)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            driver.VerificationStatus = status;
            // Setear información de auditoría si es necesario
            var currentUserId = _currentUserService.GetCurrentUserId();
            // driver.UserModification = currentUserId;

            await _driverRepository.UpdateAsync(driver);
        }
    }
}