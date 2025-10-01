using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;



namespace CargoApi.Application.Services
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepository _driverRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public DriverService(IDriverRepository driverRepository, IUserRepository userRepository, IMapper mapper, ICurrentUserService currentUserService = null)
        {
            _driverRepository = driverRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<DriverResponseDto> GetDriverByIdAsync(int id)
        {

            var driver = await _driverRepository.GetWithUserDetailsAsync(id);

            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<DriverResponseDto> GetDriverByUserIdAsync(int userId)
        {
            var driver = await _driverRepository.GetByUserIdAsync(userId);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con UserId {userId} no encontrado");
                
            driver = await _driverRepository.GetWithUserDetailsAsync(driver.Id);
            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<DriverResponseDto> GetDriverByLicenseAsync(string licenseNumber)
        {
            var driver = await _driverRepository.GetByLicenseNumberAsync(licenseNumber);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con licencia {licenseNumber} no encontrado");
                
            driver = await _driverRepository.GetWithUserDetailsAsync(driver.Id);
            return _mapper.Map<DriverResponseDto>(driver);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllWithUserDetailsAsync();
            return _mapper.Map<IEnumerable<DriverResponseDto>>(drivers);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetDriversByStatusAsync(VerificationStatus status)
        {
            var drivers = await _driverRepository.GetByVerificationStatusAsync(status);
            
            var driversWithDetails = new List<Driver>();
            foreach (var driver in drivers)
            {
                var driverWithDetails = await _driverRepository.GetWithUserDetailsAsync(driver.Id);
                driversWithDetails.Add(driverWithDetails);
            }

            return _mapper.Map<IEnumerable<DriverResponseDto>>(driversWithDetails);
        }

        public async Task<IEnumerable<DriverResponseDto>> GetAvailableDriversAsync()
        {
            var drivers = await _driverRepository.GetAvailableDriversAsync();
            
            var driversWithDetails = new List<Driver>();
            foreach (var driver in drivers)
            {
                var driverWithDetails = await _driverRepository.GetWithUserDetailsAsync(driver.Id);
                driversWithDetails.Add(driverWithDetails);
            }

            return _mapper.Map<IEnumerable<DriverResponseDto>>(driversWithDetails);
        }

        public async Task<DriverResponseDto> CreateDriverAsync(CreateDriverRequestDto driverDto)
        {
            var user = await _userRepository.GetByIdAsync(driverDto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {driverDto.UserId} no encontrado");

            var existingDriver = await _driverRepository.GetByUserIdAsync(driverDto.UserId);
            if (existingDriver != null)
                throw new InvalidOperationException("Ya existe un conductor para este usuario");

            // Verificar si la licencia ya existe
            var driverWithSameLicense = await _driverRepository.GetByLicenseNumberAsync(driverDto.LicenseNumber);
            if (driverWithSameLicense != null)
                throw new InvalidOperationException("Ya existe un conductor con este número de licencia");

            var driver = _mapper.Map<Driver>(driverDto);
            driver.VerificationStatus = VerificationStatus.Pendiente;
            driver.IsActive = false;
            driver.TermsAcceptedDate = DateTime.UtcNow;
            driver.Rating = 0;
            driver.TotalTrips = 0;

            var createdDriver = await _driverRepository.AddAsync(driver);
            createdDriver = await _driverRepository.GetWithUserDetailsAsync(createdDriver.Id);

            return _mapper.Map<DriverResponseDto>(createdDriver);
        }

        public async Task UpdateDriverAsync(int id, UpdateDriverRequestDto driverDto)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            _mapper.Map(driverDto, driver);
            await _driverRepository.UpdateAsync(driver);
        }

        public async Task DeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");
            var result = await _driverRepository.DeleteAsync(driver);
            if (!result)
                throw new InvalidOperationException("No se pudo eliminar el conductor");
        }

        
        public async Task ChangeDriverStatusAsync(int id, bool isActive)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            driver.IsActive = isActive;
            // Setear información de auditoría si es necesario
            // var currentUserId = _currentUserService.GetCurrentUserId();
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
            //var currentUserId = "system";
            // driver.UserModification = currentUserId;

            await _driverRepository.UpdateAsync(driver);
        }

        public async Task SoftDeleteDriverAsync(int id)
        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            var currentUserId = _currentUserService.GetCurrentUserId();// usuario que realiza la acción

            driver.DateDeletionAt = DateTime.UtcNow;
            driver.UserDeletion = currentUserId ?? "system";
            driver.IsActive = false;
            driver.Status = "ELIMINADO LOGICAMENTE";

            var success = await _driverRepository.SoftDeleteDriverAsync(id);

            if (!success)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");
        }

        /*
        public async Task UpdateVerificationStatusAsync(int id, VerificationStatus status, string rejectionReason = null)

        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            driver.VerificationStatus = status;

            if (status == VerificationStatus.Aprobado)
            {
                driver.IsActive = true;
            }

            await _driverRepository.UpdateAsync(driver);
        }      */

        public async Task ToggleAvailabilityAsync(int id, bool isAvailable)

        {
            var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");

            driver.IsAvailableForSharing = isAvailable;

            await _driverRepository.UpdateAsync(driver);
        }
    }
}