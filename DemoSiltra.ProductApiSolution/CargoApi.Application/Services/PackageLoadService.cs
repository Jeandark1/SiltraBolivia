using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace CargoApi.Application.Services
{
    public class PackageLoadService : IPackageLoadService
    {
        private readonly IPackageLoadRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<PackageLoadService> _logger;
        private readonly IPricingService _pricingService;
        
        public PackageLoadService(IPackageLoadRepository repository, IMapper mapper, ILogger<PackageLoadService> logger, IPricingService pricingService)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _pricingService = pricingService;
        }

        // Obtene un paquete por su id
        public async Task<PackageLoadResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Obteniendo paquete con ID {PackageId}", id);
            
            try
            {
                var package = await _repository.GetWithDetailsAsync(id);
                if (package == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado", id);
                    throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
                }
                
                _logger.LogDebug("Paquete con ID {PackageId} obtenido exitosamente", id);
                return _mapper.Map<PackageLoadResponseDto>(package);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener paquete con ID {PackageId}", id);
                throw;
            }
        }

        // Obtener todos los paquetes con filtros
        public async Task<IEnumerable<PackageLoadListItemDto>> GetAllAsync(PackageLoadFilterDto filter)
        {
            _logger.LogDebug("Obteniendo todos los paquetes con filtros");
            
            try
            {
                var packages = await _repository.GetAllAsync();
                // Aquí podrías aplicar filtros adicionales si no usas IQueryable
                _logger.LogDebug("Se obtuvieron {Count} paquetes", packages.Count());
                return _mapper.Map<IEnumerable<PackageLoadListItemDto>>(packages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los paquetes con filtros");
                throw;
            }
        }

        // Crear un paquete
        public async Task<PackageLoadDetailResponseDto> CreateAsync(CreatePackageLoadRequestDto dto)
        {
            _logger.LogDebug("Creando nuevo paquete");
            
            try
            {
                var entity = _mapper.Map<PackageLoad>(dto);

                entity = await _pricingService.ApplyPricingToPackageAsync(entity);
                var created = await _repository.AddAsync(entity);
                
                _logger.LogInformation("Paquete creado exitosamente con ID {PackageId}, Precio calculado: {Price}", created.Id, created.TotalPrice);
                return _mapper.Map<PackageLoadDetailResponseDto>(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear paquete");
                throw;
            }
        }

        // Actualizar el paquete
        public async Task UpdateAsync(int id, UpdatePackageLoadRequestDto dto)
        {
            _logger.LogDebug("Actualizando paquete con ID {PackageId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado para actualización", id);
                    throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
                }

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UserModification = "system";
                entity.Status = "MODIFICADO POR USUARIO";

                _mapper.Map(dto, entity);
                await _repository.UpdateAsync(entity);
                
                _logger.LogInformation("Paquete con ID {PackageId} actualizado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar paquete con ID {PackageId}", id);
                throw;
            }
        }

        // Eliminar el paquete 
        public async Task DeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando paquete con ID {PackageId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado para eliminación", id);
                    throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
                }
                
                await _repository.DeleteAsync(entity);
                _logger.LogInformation("Paquete con ID {PackageId} eliminado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar paquete con ID {PackageId}", id);
                throw;
            }
        }

        // Eliminar de manera logica un paquete
        public async Task SoftDeleteAsync(int id)
        {
             _logger.LogDebug("Eliminando lógicamente paquete con ID {PackageId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado para eliminación lógica", id);
                    throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
                }

                entity.DateDeletionAt = DateTime.UtcNow;
                entity.UserDeletion = "system";
                entity.Status = "PAQUETE ELIMINADO LOGICAMENTE";

                var success = await _repository.SoftDeleteAsync(id);
                if (!success)
                {
                    _logger.LogWarning("No se pudo eliminar lógicamente el paquete con ID {PackageId}", id);
                    throw new KeyNotFoundException($"Paquete con ID: {id} no encontrado");
                }

                _logger.LogInformation("Paquete con ID {PackageId} eliminado lógicamente exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente paquete con ID {PackageId}", id);
                throw;
            }
        }

        // Actualizar el estado de un paquete
        public async Task UpdateStatusAsync(int packageId, UpdatePackageStatusRequestDto dto)
        {
            _logger.LogDebug("Actualizando estado del paquete {PackageId} a {PackageStatus}", packageId, dto.PackStatusProcess);
            
            try
            {
                var success = await _repository.UpdateStatusAsync(packageId, dto.UpdatedById, dto.StatusNotes, (int)dto.PackStatusProcess);
                if (!success)
                {
                    _logger.LogWarning("No se pudo actualizar el estado del paquete {PackageId}", packageId);
                    throw new Exception("No se pudo actualizar el estado del paquete");
                }

                _logger.LogInformation("Estado del paquete {PackageId} actualizado exitosamente a {PackageStatus}", 
                    packageId, dto.PackStatusProcess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del paquete {PackageId}", packageId);
                throw;
            }
        }

        // Registrar un paquete como pagado
        public async Task MarkAsPaidAsync(int packageId, MarkPackageAsPaidRequestDto dto)
        {
            _logger.LogDebug("Marcando paquete {PackageId} como pagado", packageId);
            
            try
            {
                var success = await _repository.MarkAsPaidAsync(packageId, dto.MarkedById, dto.ActualPaymentAmount, dto.PaymentDate);
                if (!success)
                {
                    _logger.LogWarning("No se pudo marcar el paquete {PackageId} como pagado", packageId);
                    throw new Exception("No se pudo marcar el paquete como pagado");
                }

                _logger.LogInformation("Paquete {PackageId} marcado como pagado exitosamente. Monto: {PaymentAmount}", 
                    packageId, dto.ActualPaymentAmount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al marcar paquete {PackageId} como pagado", packageId);
                throw;
            }
        }

        // Actualizar la ubicacion de un paquete
        public async Task UpdateLocationAsync(int packageId, UpdatePackageLocationRequestDto dto)
        {
            _logger.LogDebug("Actualizando ubicación del paquete {PackageId}", packageId);

            try
            {
                var entity = await _repository.GetByIdAsync(packageId);
                if (entity == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado para actualización de ubicación", packageId);
                    throw new KeyNotFoundException($"Paquete con ID {packageId} no encontrado");
                }

                // Mapear los datos de ubicación del DTO a la entidad
                _mapper.Map(dto, entity);
                entity.UpdatedAt = DateTime.UtcNow;
                entity.UserModification = "system";

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Ubicación del paquete {PackageId} actualizada exitosamente", packageId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar ubicación del paquete {PackageId}", packageId);
                throw;
            }
        }

        public async Task<PackageLoadDetailResponseDto> RecalculatePriceAsync(int packageId)
        {
            _logger.LogDebug("Recalculando precio para paquete {PackageId}", packageId);

            try
            {
                var package = await _repository.GetWithDetailsAsync(packageId);
                if (package == null)
                {
                    _logger.LogWarning("Paquete con ID {PackageId} no encontrado", packageId);
                    throw new KeyNotFoundException($"Paquete con ID {packageId} no encontrado");
                }

                package = await _pricingService.ApplyPricingToPackageAsync(package);
                await _repository.UpdateAsync(package);

                _logger.LogInformation("Precio recalculado para paquete {PackageId}: {Price}",
                    packageId, package.TotalPrice);

                return _mapper.Map<PackageLoadDetailResponseDto>(package);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al recalcular precio para paquete {PackageId}", packageId);
                throw;
            }
        }
        // Método para obtener cálculo detallado
        public async Task<PricingCalcutationResult> GetPricingDetailsAsync(int packageId)
        {
            var package = await _repository.GetWithDetailsAsync(packageId);
            if (package == null)
            {
                throw new KeyNotFoundException($"Paquete con ID {packageId} no encontrado");
            }

            return _pricingService.GetDetailedCalculation(package);
        }
    }
}