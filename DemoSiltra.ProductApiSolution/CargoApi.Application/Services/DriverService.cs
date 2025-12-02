using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using static CargoApi.Domain.Enums.UserEnums;



namespace CargoApi.Application.Services
{
    public class DriverService : IDriverService
    {
        private readonly IUserRepository _userRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IUserService _userService;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IVehicleService _vehicleService;
         private readonly IDriverDocumentRepository _driverDocumentRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DriverService> _logger;

        public DriverService(
         IUserRepository userRepository, 
         IDriverRepository driverRepository,
         IUserService userService,
         IVehicleService vehicleService,
         IVehicleRepository vehicleRepository,
         IDriverDocumentRepository driverDocumentRepository,
         IMapper mapper, 
         ICurrentUserService currentUserService = null,
         ILogger<DriverService> logger = null 
         )
        {
            _userRepository = userRepository;
            _driverRepository = driverRepository;
            _vehicleRepository = vehicleRepository;
            _driverDocumentRepository = driverDocumentRepository;
            _logger = logger;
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
            
            // Validar datos de entrada
            if (driverDto == null)
                throw new ArgumentNullException(nameof(driverDto));
            
            if (!driverDto.TermsAccepted || !driverDto.PoliticsAccepted)
            throw new ValidationException("Debe aceptar los términos y condiciones y las políticas de privacidad");
            
            if (string.IsNullOrWhiteSpace(driverDto.LicenseNumber))
                throw new ValidationException("El número de licencia es requerido");

            if (string.IsNullOrWhiteSpace(driverDto.LicenseCategory))
                throw new ValidationException("La categoría de licencia es requerida");
            
            // Verificar si el usuario existe
            var user = await _userRepository.GetByIdAsync(driverDto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {driverDto.UserId} no encontrado");

             // Validar que el usuario sea de tipo Chofer
            if (user.UserType != UserType.Chofer)
            {
                throw new InvalidOperationException(
                    $"El usuario debe ser de tipo Chofer. Tipo actual: {user.UserType}. " +
                    $"Si el usuario es de tipo {user.UserType}, debe usar el endpoint correspondiente."
                );
            }

            // Verificar si ya existe un conductor para este usuario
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

            // Setear información de auditoría si es necesario
            var currentUserId = _currentUserService.GetCurrentUserId();// usuario que realiza laacción
            driver.UserRegistry = currentUserId ?? "system";
            driver.CreatedAt = DateTime.UtcNow;
            driver.Status = " CREADO Y PENDIENTE DE VERIFICACION";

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
            
            try
            {
                _logger.LogInformation("Iniciando eliminación lógica en cascada del conductor {DriverId}", id);
            
            // 1. Obtener y validar conductor
             var driver = await _driverRepository.GetByIdAsync(id);
            if (driver == null)
            {
                _logger.LogWarning("Conductor con ID {DriverId} no encontrado para eliminación lógica", id);
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");
            }
            
            if (!driver.IsActive)
            {
                _logger.LogWarning("Conductor con ID {DriverId} ya está eliminado lógicamente", id);
                throw new InvalidOperationException($"El conductor con ID {id} ya está eliminado");
            }

            var currentUserId = _currentUserService.GetCurrentUserId();// usuario que realiza la acción
            
            // 2. Eliminar lógicamente el conductor
            driver.DateDeletionAt = DateTime.UtcNow;
            driver.UserDeletion = currentUserId ?? "system";
            driver.IsActive = false;
            driver.Status = "ELIMINADO LOGICAMENTE";
            driver.IsAvailableForSharing = false; // Desactivar la disponibilidad del conductor

           //-- var success = await _driverRepository.SoftDeleteDriverAsync(id);
            await _driverRepository.SoftDeleteDriverAsync(id);
            _logger.LogInformation("Conductor {DriverId} marcado como eliminado lógicamente", id);

            /*if (!success)
                throw new KeyNotFoundException($"Conductor con ID {id} no encontrado");
            */

            // 3. Eliminación en cascada de relaciones del conductor
            
            // a) Documentos del conductor

            // 3. Eliminación lógica de documentos asociados al driver
                var documents = await _driverDocumentRepository.GetByDriverIdAsync(id);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();
                
                _logger.LogInformation("Encontrados {DocumentCount} documentos activos para el vehículo {VehicleId}", 
                    activeDocuments.Count, id);
                
                int documentsProcessed = 0;
                int documentsFailed = 0;
           
                foreach (var document in activeDocuments)
                {
                    try
                    {
                        document.DateDeletionAt = DateTime.UtcNow;
                        document.UserDeletion = "system";
                        document.Status = "DOCUMENTO ELIMINADO POR ELIMINACION DE DRIVER";
                        document.IsActive = false;

                        await _driverDocumentRepository.UpdateAsync(document);
                        documentsProcessed++;
                        _logger.LogDebug("Documento {DocumentId} del driver {DriverId} eliminado lógicamente", 
                            document.Id, id);
                    }
                    catch (Exception docEx)
                    {
                        documentsFailed++;
                        _logger.LogError(docEx, 
                            "Error eliminando documento {DocumentId} del driver {DriverId}. Continuando con otros documentos...", 
                            document.Id, id);
                    }
                }

                _logger.LogInformation(
                    "Eliminación en cascada completada: driver {DriverId} procesado. " +
                    "Documentos: {Processed} eliminados, {Failed} errores", 
                    id, documentsProcessed, documentsFailed);

                if (documentsFailed > 0)
                {
                    _logger.LogWarning(
                        "Algunos documentos no se pudieron eliminar para el driver {DriverId}. " +
                        "Errores: {FailedCount}", id, documentsFailed);
                }

            // b) Vehículos asociados al conductor

            // 3. Eliminación lógica de vehiculos asociados al driver
            var vehicles = await _vehicleRepository.GetByDriverIdAsync(id);
            var activeVehicles = vehicles.Where(d => d.IsActive).ToList();
            
            _logger.LogInformation("Encontrados {VehicleCount} vehiculos activos para el driver {driverId}", 
                activeVehicles.Count, id);

            int vehiclesProcessed = 0;
            int vehiclesFailed = 0;
            
                foreach (var vehicle in activeVehicles)
                {
                    try
                    {
                        await _vehicleService.SoftDeleteAsync(vehicle.Id);

                        /*vehicle.DateDeletionAt = DateTime.UtcNow;
                        vehicle.UserDeletion = "system";
                        vehicle.Status = "VEHICULO ELIMINADO POR ELIMINACION DE DRIVER";
                        vehicle.IsActive = false;  

                        await _vehicleRepository.UpdateAsync(vehicle); */


                        vehiclesProcessed++;
                        _logger.LogDebug("Vehiculo {vehicleId} del driver {driverId} eliminado lógicamente", 
                            vehicle.Id, id);
                    }
                    catch (Exception docEx)
                    {
                        vehiclesFailed++;
                        _logger.LogError(docEx, 
                            "Error eliminando vehiculo {VehicleId} del driver {DriverId}. Continuando con otros documentos...", 
                            vehicle.Id, id);
                    }
                }

                _logger.LogInformation(
                    "Eliminación en cascada completada: driver {DriverId} procesado. " +
                    "Vehiculos: {Processed} eliminados, {Failed} errores", 
                    id, vehiclesProcessed, vehiclesFailed);

                if (vehiclesFailed > 0)
                {
                    _logger.LogWarning(
                        "Algunos vehiculos no se pudieron eliminar para el driver {DriverId}. " +
                        "Errores: {FailedCount}", id, vehiclesFailed);
                }      

            /*
            await SoftDeleteDriverVehiclesAsync(id, currentUserId);      
            // c) Cargas asignadas al conductor
            await SoftDeleteDriverCargoLoadsAsync(id, currentUserId);

            // d) Alquileres de vehículos del conductor
            await SoftDeleteDriverVehicleRentalsAsync(id, currentUserId);
            */

            // e) Actualizar estado del usuario asociado
            await _userService.SoftDeleteUserAsync(driver.UserId);
            _logger.LogInformation("Eliminación en cascada completada para el conductor {DriverId}", id);

            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor no encontrado durante eliminación: {DriverId}", id);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operación inválida durante eliminación del conductor {DriverId}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, 
                    "Error inesperado durante la eliminación en cascada del conductor {DriverId}", 
                    id);
                throw new Exception($"Error durante la eliminación del conductor {id}: {ex.Message}", ex);
            }
             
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