using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using static CargoApi.Domain.Enums.VehicleEnums;

namespace CargoApi.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IVehicleDocumentRepository _vehicleDocumentRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<VehicleService> _logger;

        // Constructor
        public VehicleService(IVehicleRepository vehicleRepository, IDriverRepository driverRepository, IVehicleDocumentRepository vehicleDocumentRepository, IMapper mapper, ILogger<VehicleService> logger)
        {
            _vehicleRepository = vehicleRepository;
            _driverRepository = driverRepository;
            _vehicleDocumentRepository = vehicleDocumentRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // Metodos CRUD y otros
        // Obtener vehiculos por id con detalles
        public async Task<VehicleResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Obteniendo vehiculo con ID {VehicleId} con detalles", id);

            try
            {
                var vehicle = await GetWithDetailsAsync(id);
                _logger.LogDebug("Vehiculo con ID {VehiculoId} obtenido exitosamente", id);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erroe al obtener vehiculo con ID {VehicleId}", id);
                throw;
            }
            
        }

        // Metodo para obtener el vehiculo con detalles
        public async Task<Vehicle> GetWithDetailsAsync(int id)
        {
            _logger.LogDebug("Obteniendo vehículo con detalles para ID {VehicleId}", id);
            
            try
            {
                var vehicle = await _vehicleRepository.GetWithDetailsAsync(id);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado", id);
                    throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");
                }

                _logger.LogDebug("Vehículo con detalles para ID {VehicleId} obtenido exitosamente", id);
                return vehicle;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con detalles para ID {VehicleId}", id);
                throw;
            }
        }

        // Obtener todos los vehiculos
        public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesWithDetailsAsync()
        {
            _logger.LogDebug("Obteniendo todos los vehículos con detalles");
            
            try
            {
                var vehicles = await _vehicleRepository.GetAllVehiclesWithDetailsAsync();
                _logger.LogDebug("Se obtuvieron {Count} vehículos con detalles", vehicles.Count());
                return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los vehículos con detalles");
                throw;
            }
        }

        // Obtener vehiculos por id del conductor
        public async Task<IEnumerable<VehicleResponseDto>> GetByDriverIdAsync(int driverId)
        {
            _logger.LogDebug("Obteniendo vehículos para el conductor {DriverId}", driverId);
            
            try
            {
                var vehicles = await _vehicleRepository.GetByDriverIdAsync(driverId);
                _logger.LogDebug("Se obtuvieron {Count} vehículos para el conductor {DriverId}", vehicles.Count(), driverId);
                return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos para el conductor {DriverId}", driverId);
                throw;
            }
        }

        // Obtener vehiculos por estado operacional
        public async Task<IEnumerable<VehicleResponseDto>> GetByOperationalStatusAsync(OperationalStatus status)
        {
            _logger.LogDebug("Obteniendo vehículos con estado operacional {OperationalStatus}", status);
            
            try
            {
                var vehicles = await _vehicleRepository.GetByOperationalStatusAsync(status);
                _logger.LogDebug("Se obtuvieron {Count} vehículos con estado operacional {OperationalStatus}", vehicles.Count(), status);
                return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos con estado operacional {OperationalStatus}", status);
                throw;
            }
        }

        // Crear nuevo vehiculo
        public async Task<VehicleResponseDto> CreateAsync(CreateVehicleRequestDto dto)
        {
            _logger.LogDebug("Creando nuevo vehículo con placa {LicensePlate}", dto.LicensePlate);
            
            try
            {
                // Validar la existencia del conductor
                await ValidateDriverAsync(dto.DriverId);

                // Validar placa única
                if (await _vehicleRepository.LicensePlateExistsAsync(dto.LicensePlate))
                {
                    _logger.LogWarning("Intento de crear vehículo con placa duplicada: {LicensePlate}", dto.LicensePlate);
                    throw new ArgumentException("La placa ya está en uso.");
                }

                // Validar número de chasis único (si se proporciona)
                if (!string.IsNullOrEmpty(dto.ChassisNumber) && await _vehicleRepository.ChassisNumberExistsAsync(dto.ChassisNumber))
                {
                    _logger.LogWarning("Intento de crear vehículo con número de chasis duplicado: {ChassisNumber}", dto.ChassisNumber);
                    throw new ArgumentException("El número de chasis ya está en uso.");
                }

                var vehicle = _mapper.Map<Vehicle>(dto);
                vehicle.UserRegistry = "system"; // O obtener del contexto actual
                var createdVehicle = await _vehicleRepository.AddAsync(vehicle);
                
                _logger.LogInformation("Vehículo creado exitosamente con ID {VehicleId} y placa {LicensePlate}", 
                    createdVehicle.Id, dto.LicensePlate);
                return _mapper.Map<VehicleResponseDto>(createdVehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear vehículo con placa {LicensePlate}", dto.LicensePlate);
                throw;
            }
        }

        // Actualizar vehiculo
        public async Task<VehicleResponseDto> UpdateAsync(int id, UpdateVehicleRequestDto dto)
        {
            _logger.LogDebug("Actualizando vehículo con ID {VehicleId}", id);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByIdAsync(id);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado para actualización", id);
                    throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");
                }

                // Validar placa única (excluyendo el vehículo actual)
                if (dto.LicensePlate != null && await _vehicleRepository.LicensePlateExistsAsync(dto.LicensePlate, id))
                {
                    _logger.LogWarning("Intento de actualizar vehículo con placa duplicada: {LicensePlate}", dto.LicensePlate);
                    throw new ArgumentException("La placa ya está en uso.");
                }

                // Validar número de chasis único (excluyendo el vehículo actual)
                if (dto.ChassisNumber != null && await _vehicleRepository.ChassisNumberExistsAsync(dto.ChassisNumber, id))
                {
                    _logger.LogWarning("Intento de actualizar vehículo con número de chasis duplicado: {ChassisNumber}", dto.ChassisNumber);
                    throw new ArgumentException("El número de chasis ya está en uso.");
                }

                _mapper.Map(dto, vehicle);
                await _vehicleRepository.UpdateAsync(vehicle);
                
                _logger.LogInformation("Vehículo con ID {VehicleId} actualizado exitosamente", id);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar vehículo con ID {VehicleId}", id);
                throw;
            }
        }

        // Eliminar vehiculo
        public async Task DeleteAsync(int id)
        {
             _logger.LogDebug("Eliminando vehículo con ID {VehicleId}", id);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByIdAsync(id);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado para eliminación", id);
                    throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");
                }

                await _vehicleRepository.DeleteAsync(vehicle);
                _logger.LogInformation("Vehículo con ID {VehicleId} eliminado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar vehículo con ID {VehicleId}", id);
                throw;
            }
        }

        // Eliminar logicamente el Documento de un vehiculo
        public async Task SoftDeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Iniciando eliminación lógica en cascada del vehículo {VehicleId}", id);

                // 1. Obtener y validar vehículo
                var entity = await _vehicleRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado para eliminación lógica", id);
                    throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado");
                }

                if (!entity.IsActive)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} ya está eliminado lógicamente", id);
                    throw new InvalidOperationException($"El vehículo con ID {id} ya está eliminado");
                }

                // 2. Eliminar lógicamente el vehículo
                entity.DateDeletionAt = DateTime.UtcNow;
                entity.UserDeletion = "system";
                entity.Status = "VEHICULO ELIMINADO LOGICAMENTE";
                entity.IsActive = false;

                await _vehicleRepository.UpdateAsync(entity);
                _logger.LogInformation("Vehículo {VehicleId} marcado como eliminado lógicamente", id);

                // 3. Eliminación lógica de documentos asociados al vehículo
                var documents = await _vehicleDocumentRepository.GetByVehicleIdAsync(id);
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
                        document.Status = "DOCUMENTO ELIMINADO POR ELIMINACION DE VEHICULO";
                        document.IsActive = false;

                        await _vehicleDocumentRepository.UpdateAsync(document);
                        documentsProcessed++;
                        _logger.LogDebug("Documento {DocumentId} del vehículo {VehicleId} eliminado lógicamente", 
                            document.Id, id);
                    }
                    catch (Exception docEx)
                    {
                        documentsFailed++;
                        _logger.LogError(docEx, 
                            "Error eliminando documento {DocumentId} del vehículo {VehicleId}. Continuando con otros documentos...", 
                            document.Id, id);
                        // Continuamos con los demás documentos en caso de error
                    }
                }

                _logger.LogInformation(
                    "Eliminación en cascada completada: Vehículo {VehicleId} procesado. " +
                    "Documentos: {Processed} eliminados, {Failed} errores", 
                    id, documentsProcessed, documentsFailed);

                if (documentsFailed > 0)
                {
                    _logger.LogWarning(
                        "Algunos documentos no se pudieron eliminar para el vehículo {VehicleId}. " +
                        "Errores: {FailedCount}", id, documentsFailed);
                }

            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo no encontrado durante eliminación: {VehicleId}", id);
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Operación inválida durante eliminación del vehículo {VehicleId}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, 
                    "Error inesperado durante la eliminación en cascada del vehículo {VehicleId}", 
                    id);
                throw new Exception($"Error durante la eliminación del vehículo {id}: {ex.Message}", ex);
            }
        }
        // Obtener vehiculo por placa
        public async Task<VehicleResponseDto> GetByLicensePlateAsync(string licensePlate)
        {
            _logger.LogDebug("Obteniendo vehículo con placa {LicensePlate}", licensePlate);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByLicensePlateAsync(licensePlate);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con placa {LicensePlate} no encontrado", licensePlate);
                    throw new KeyNotFoundException($"Vehículo con placa {licensePlate} no encontrado.");
                }

                _logger.LogDebug("Vehículo con placa {LicensePlate} obtenido exitosamente", licensePlate);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con placa {LicensePlate}", licensePlate);
                throw;
            }
        }

        // Obtener vehiculo por numero de chasis
        public async Task<VehicleResponseDto> GetByChassisNumberAsync(string chassisNumber)
        {
            _logger.LogDebug("Obteniendo vehículo con número de chasis {ChassisNumber}", chassisNumber);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByChassisNumberAsync(chassisNumber);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con número de chasis {ChassisNumber} no encontrado", chassisNumber);
                    throw new KeyNotFoundException($"Vehículo con número de chasis {chassisNumber} no encontrado.");
                }

                _logger.LogDebug("Vehículo con número de chasis {ChassisNumber} obtenido exitosamente", chassisNumber);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con número de chasis {ChassisNumber}", chassisNumber);
                throw;
            }
        }

        // Obtener vehiculo por cantidad de pasajeros
        public async Task<VehicleResponseDto> GetByPassengerCapacityAsync(int passengerCapacity)
        {
            _logger.LogDebug("Obteniendo vehículo con capacidad para {PassengerCapacity} pasajeros", passengerCapacity);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByPassengerCapacityAsync(passengerCapacity);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con capacidad para {PassengerCapacity} pasajeros no encontrado", passengerCapacity);
                    throw new KeyNotFoundException($"Vehículo con capacidad para {passengerCapacity} pasajeros no encontrado.");
                }

                _logger.LogDebug("Vehículo con capacidad para {PassengerCapacity} pasajeros obtenido exitosamente", passengerCapacity);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con capacidad para {PassengerCapacity} pasajeros", passengerCapacity);
                throw;
            }
        }

        // Metodo para obtener todos los vehiculos segun su tipo 
        public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesByTypeAsync(VehicleType vehicleType)
        {
            _logger.LogDebug("Obteniendo vehículos de tipo {VehicleType}", vehicleType);
            
            try
            {
                var vehicles = await _vehicleRepository.GetAllVehiclesByTypeAsync(vehicleType);
                _logger.LogDebug("Se obtuvieron {Count} vehículos de tipo {VehicleType}", vehicles.Count(), vehicleType);
                return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos de tipo {VehicleType}", vehicleType);
                throw;
            }
        }

        // Actualizar el estado operacional de un vehiculo
        public async Task<VehicleResponseDto> UpdateOperationalStatusAsync(int id, OperationalStatus status)
        {
            _logger.LogDebug("Actualizando estado operacional del vehículo {VehicleId} a {OperationalStatus}", id, status);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByIdAsync(id);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado para actualización de estado operacional", id);
                    throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");
                }

                // Validar que el nuevo estado sea válido
                if (!Enum.IsDefined(typeof(OperationalStatus), status))
                {
                    _logger.LogWarning("Estado operacional {OperationalStatus} no válido para el vehículo {VehicleId}", status, id);
                    throw new ArgumentException($"Estado operacional {status} no válido");
                }

                var previousStatus = vehicle.OperationalStatus;
                vehicle.OperationalStatus = status;
                await _vehicleRepository.UpdateAsync(vehicle);

                _logger.LogInformation("Estado operacional del vehículo {VehicleId} actualizado: {PreviousStatus} -> {NewStatus}", 
                    id, previousStatus, status);

                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado operacional del vehículo {VehicleId}", id);
                throw;
            }
        }
        
        //Asignacion de vehiculo a un conductor temporal
        public async Task<VehicleResponseDto> AssignDriverToVehicleAsync(int vehicleId, int driverId)
        {
            _logger.LogDebug("Asignando conductor temporal {DriverId} al vehículo {VehicleId}", driverId, vehicleId);
            
            try
            {
                // Obtener el vehículo para verificar el dueño original
                var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado para asignación de conductor", vehicleId);
                    throw new KeyNotFoundException($"Vehículo con ID {vehicleId} no encontrado.");
                }

                // Validar que el conductor a asignar no sea el dueño original del vehículo
                if (vehicle.DriverId == driverId)
                {
                    _logger.LogWarning("Intento de asignar vehículo {VehicleId} temporalmente al mismo dueño {DriverId}", vehicleId, driverId);
                    throw new ArgumentException("No se puede asignar el vehículo temporalmente al mismo dueño del vehículo.");
                }

                // Validar que el conductor existe
                await ValidateDriverAsync(driverId);

                var success = await _vehicleRepository.AssignDriverToVehicleAsync(vehicleId, driverId);
                if (!success)
                {
                    _logger.LogWarning("No se pudo asignar el conductor {DriverId} al vehículo {VehicleId}", driverId, vehicleId);
                    throw new Exception("No se pudo asignar el conductor al vehículo");
                }

                _logger.LogInformation("Conductor temporal {DriverId} asignado exitosamente al vehículo {VehicleId}", driverId, vehicleId);
                return _mapper.Map<VehicleResponseDto>(vehicle);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar conductor temporal {DriverId} al vehículo {VehicleId}", driverId, vehicleId);
                throw;
            }
        }

        // Obtener vehiculos que se encuentran asignados a otros conductores
        public async Task<IEnumerable<VehicleResponseDto>> GetVehiclesByAssignedDriverAsync(int driverId)
        {
            _logger.LogDebug("Obteniendo vehículos asignados temporalmente al conductor {DriverId}", driverId);
            
            try
            {
                var vehicles = await _vehicleRepository.GetVehiclesByAssignedDriverAsync(driverId);
                _logger.LogDebug("Se obtuvieron {Count} vehículos asignados temporalmente al conductor {DriverId}", vehicles.Count(), driverId);
                return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos asignados temporalmente al conductor {DriverId}", driverId);
                throw;
            }
        }

        // Metodo para validar la existencia del conductor atravez de su ID
        private async Task ValidateDriverAsync(int? driverId)
        {
            _logger.LogDebug("Validando conductor con ID {DriverId}", driverId);
            
            try
            {
                if (!driverId.HasValue || driverId.Value <= 0)
                {
                    _logger.LogWarning("DriverId no válido: {DriverId}", driverId);
                    throw new ArgumentException("DriverId es requerido");
                }

                var driver = await _driverRepository.GetByIdAsync(driverId.Value);

                if (driver == null)
                {
                    _logger.LogWarning("Conductor con ID {DriverId} no encontrado", driverId);
                    throw new KeyNotFoundException($"Conductor con ID {driverId} no encontrado");
                }

                //if (!driver.IsActive)
                //{
                //    _logger.LogWarning("Conductor con ID {DriverId} no está activo", driverId);
                //    throw new KeyNotFoundException($"El conductor con ID {driverId} no está activo");
                //}

                _logger.LogDebug("Conductor con ID {DriverId} validado exitosamente", driverId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar conductor con ID {DriverId}", driverId);
                throw;
            }
        }
    }
}