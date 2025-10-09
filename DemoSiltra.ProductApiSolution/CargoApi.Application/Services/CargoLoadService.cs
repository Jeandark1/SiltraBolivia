using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoApi.Application.Services
{
    public class CargoLoadService : ICargoLoadService
    {
        private readonly ICargoLoadRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CargoLoadService> _logger;

        public CargoLoadService(ICargoLoadRepository repository, IMapper mapper, ILogger<CargoLoadService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // Obtener una carga por su ID
        public async Task<CargoLoadResponseDto> GetByIdAsync(int id)
        {
             _logger.LogDebug("Obteniendo carga con ID {CargoLoadId}", id);
            
            try
            {
                var entity = await _repository.GetWithDetailsAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }
                
                _logger.LogDebug("Carga con ID {CargoLoadId} obtenida exitosamente", id);
                return _mapper.Map<CargoLoadResponseDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga con ID {CargoLoadId}", id);
                throw;
            }
        }

        // Obtener todas la cargas registradas
        public async Task<IEnumerable<CargoLoadResponseDto>> GetAllAsync()
        {
            _logger.LogDebug("Obteniendo todas las cargas");

            try
            {
                var list = await _repository.GetAllAsync();
                _logger.LogDebug("Se obtuvieron {Count} cargas", list.Count());
                return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las cargas");
                throw;
            }
        }
        
        //Obtener carga de un conductor
        public async Task<IEnumerable<CargoLoadResponseDto>> GetByDriverIdAsync(int driverId)
        {
            _logger.LogDebug("Obteniendo cargas para el conductor {DriverId}", driverId);
            
            try
            {
                var list = await _repository.GetByDriverIdAsync(driverId);
                _logger.LogDebug("Se obtuvieron {Count} cargas para el conductor {DriverId}", list.Count(), driverId);
                return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cargas para el conductor {DriverId}", driverId);
                throw;
            }
        }

        // Obtener carga de un vehiculo
        public async Task<IEnumerable<CargoLoadResponseDto>> GetByVehicleIdAsync(int vehicleId)
        {
            _logger.LogDebug("Obteniendo cargas para el vehículo {VehicleId}", vehicleId);
            
            try
            {
                var list = await _repository.GetByVehicleIdAsync(vehicleId);
                _logger.LogDebug("Se obtuvieron {Count} cargas para el vehículo {VehicleId}", list.Count(), vehicleId);
                return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cargas para el vehículo {VehicleId}", vehicleId);
                throw;
            }
        }

        // Crear carga
        public async Task<CargoLoadResponseDto> CreateAsync(CreateCargoLoadRequestDto dto)
        {
             _logger.LogDebug("Creando nueva carga");
            
            try
            {
                var entity = _mapper.Map<CargoLoad>(dto);
                var created = await _repository.AddAsync(entity);
                
                _logger.LogInformation("Carga creada exitosamente con ID {CargoLoadId}", created.Id);
                return _mapper.Map<CargoLoadResponseDto>(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear carga");
                throw;
            }
        }

        // Actualizar la carga
        public async Task UpdateAsync(int id, UpdateCargoLoadRequestDto dto)
        {
            _logger.LogDebug("Actualizando carga con ID {CargoLoadId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada para actualización", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UserModification = "system";
                entity.Status = "MODIFICADO POR USUARIO";
                _mapper.Map(dto, entity);
                await _repository.UpdateAsync(entity);

                _logger.LogInformation("Carga con ID {CargoLoadId} actualizada exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar carga con ID {CargoLoadId}", id);
                throw;
            }
        }

        // Cancelar la carga
        public async Task CancelAsync(int id, CancelCargoLoadRequestDto dto)
        {
            _logger.LogDebug("Cancelando carga con ID {CargoLoadId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada para cancelación", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }

                entity.CancellationReason = dto.CancellationReason;
                entity.CancelledById = dto.CancelledById;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Carga con ID {CargoLoadId} cancelada exitosamente. Razón: {CancellationReason}", 
                    id, dto.CancellationReason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar carga con ID {CargoLoadId}", id);
                throw;
            }
        }

        // Completar la carga
        public async Task CompleteAsync(int id, CompleteCargoLoadRequestDto dto)
        {
            _logger.LogDebug("Completando carga con ID {CargoLoadId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada para completar", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }

                entity.CompletedAt = DateTime.UtcNow;
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Carga con ID {CargoLoadId} completada exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al completar carga con ID {CargoLoadId}", id);
                throw;
            }
        }

        // Eliminar carga por ID
        public async Task DeleteAsync(int id)
        {
             _logger.LogDebug("Eliminando carga con ID {CargoLoadId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada para eliminación", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }

                await _repository.DeleteAsync(entity);
                _logger.LogInformation("Carga con ID {CargoLoadId} eliminada exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar carga con ID {CargoLoadId}", id);
                throw;
            }
        }


        public async Task SoftDeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando lógicamente carga con ID {CargoLoadId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Carga con ID {CargoLoadId} no encontrada para eliminación lógica", id);
                    throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
                }

                entity.DateDeletionAt = DateTime.UtcNow;
                entity.UserDeletion = "system";
                entity.IsActive = false;
                entity.Status = "CARGA ELIMINADA LOGICAMENTE";

                var success = await _repository.SoftDeleteAsync(id);
                if (!success)
                {
                    _logger.LogWarning("No se pudo eliminar lógicamente la carga con ID {CargoLoadId}", id);
                    throw new KeyNotFoundException($"Carga con ID: {id} no encontrado");
                }

                _logger.LogInformation("Carga con ID {CargoLoadId} eliminada lógicamente exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente carga con ID {CargoLoadId}", id);
                throw;
            }
        }
    }
}