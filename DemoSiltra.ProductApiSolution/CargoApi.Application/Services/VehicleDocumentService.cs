using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Enums;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Services
{
    public class VehicleDocumentService : IVehicleDocumentService
    {
        private readonly IVehicleDocumentRepository _repository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<VehicleDocumentService> _logger;

        public VehicleDocumentService(IVehicleDocumentRepository repository, IVehicleRepository vehicleRepository, IMapper mapper, ILogger<VehicleDocumentService> logger)
        {
            _repository = repository;
            _vehicleRepository = vehicleRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // Obtener documento de vehiculo por su id
        public async Task<VehicleDocumentResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Obteniendo documento del vehiculo {VehicleDocumentId}", id);
            try
            {
                var doc = await _repository.GetWithDetailsAsync(id);
                if (doc == null)
                {
                    _logger.LogWarning("Documento de vehiculo con ID {id} no encontrado", id);
                    throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
                }
                _logger.LogDebug("Documento de vehiculo con ID {DocumentVehicleId} obtenido exitosamente", id);

                return _mapper.Map<VehicleDocumentResponseDto>(doc);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento de vehículo con ID {DocumentId}", id);
                throw;
            }
            
        }

        // Obtener todos los documentos de vehiculos registrados
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetAllAsync()
        {
            _logger.LogDebug("Obteniendo todos los documentos de vehículos");
            
            try
            {
                var docs = await _repository.GetAllAsync();
                _logger.LogDebug("Se obtuvieron {Count} documentos de vehículos", docs.Count());
                return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos de vehículos");
                throw;
            }
        }

        // Obtener Vehiculo por su id
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByVehicleIdAsync(int vehicleId)
        {
            _logger.LogDebug("Obteniendo documentos para el vehículo {VehicleId}", vehicleId);
            
            try
            {
                var docs = await _repository.GetByVehicleIdAsync(vehicleId);
                _logger.LogDebug("Se obtuvieron {Count} documentos para el vehículo {VehicleId}", docs.Count(), vehicleId);
                return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos para el vehículo {VehicleId}", vehicleId);
                throw;
            }
        }

        // Crear un documento de vehiculo
        public async Task<VehicleDocumentResponseDto> CreateAsync(CreateVehicleDocumentRequestDto dto)
        {
            _logger.LogDebug("Creando documento para el vehículo {VehicleId}", dto.VehicleId);

            try
            {
                var document = new VehicleDocument
                {
                    VehicleId = dto.VehicleId,
                    DocumentType = dto.DocumentType,
                    DocumentName = dto.DocumentName,
                    DocumentDescription = dto.DocumentDescription,
                    FilePath = dto.FilePath,
                    MimeType = dto.MimeType,
                    ExpiryDate = dto.ExpiryDate,
                    UserRegistry = "system",
                    VerificationStatus = VerificationStatus.Pendiente,
                    IsActive = dto.IsActive
                };

                var createdDocument = await _repository.AddAsync(document);
                _logger.LogInformation("Documento creado exitosamente con ID {DocumentId} para el vehículo {VehicleId}",
                    createdDocument.Id, dto.VehicleId);
                return _mapper.Map<VehicleDocumentResponseDto>(createdDocument);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento para el vehículo {VehicleId}", dto.VehicleId);
                throw;
            }
        }
        
        // Actualizar documento de vehiculo
        public async Task UpdateAsync(int id, UpdateVehicleDocumentRequestDto dto)
        {
            _logger.LogDebug("Actualizando documento de vehículo con ID {DocumentId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para actualización", id);
                    throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
                }

                entity.DocumentName = dto.DocumentName ?? entity.DocumentName;
                entity.DocumentDescription = dto.DocumentDescription ?? entity.DocumentDescription;
                entity.FilePath = dto.FilePath ?? entity.FilePath;
                entity.MimeType = dto.MimeType ?? entity.MimeType;
                entity.ExpiryDate = dto.ExpiryDate ?? entity.ExpiryDate;
                entity.RejectionReason = dto.RejectionReason ?? entity.RejectionReason;

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Documento de vehículo con ID {DocumentId} actualizado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        // Eliminar Documento de vehiculo
        public async Task DeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando documento de vehículo con ID {DocumentId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para eliminación", id);
                    throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
                }
                
                await _repository.DeleteAsync(entity);
                _logger.LogInformation("Documento de vehículo con ID {DocumentId} eliminado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        // Eliminacion logica de un documento
        public async Task SoftDeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando lógicamente documento de vehículo con ID {DocumentId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para eliminación lógica", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                entity.DateDeletionAt = DateTime.UtcNow;
                entity.UserDeletion = "system";
                entity.Status = "DOCUMENTO ELIMINADO LOGICAMENTE";

                var success = await _repository.SoftDeleteAsync(id);
                if (!success)
                {
                    _logger.LogWarning("No se pudo eliminar lógicamente el documento de vehículo con ID {DocumentId}", id);
                    throw new KeyNotFoundException($"Documento con ID: {id} no encontrado");
                }

                _logger.LogInformation("Documento de vehículo con ID {DocumentId} eliminado lógicamente exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        // Actualizar el estado de verificacion de un documento
        public async Task UpdateVerificationStatusAsync(int id, UpdateVehicleDocumentVerificationStatusRequestDto dto)
        {
            _logger.LogDebug("Actualizando estado de verificación del documento de vehículo con ID {DocumentId}", id);
            
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para actualización de estado de verificación", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                var previousStatus = entity.VerificationStatus;
                entity.VerificationStatus = dto.VerificationStatus;
                entity.RejectionReason = dto.RejectionReason;

                if (dto.VerificationStatus == VerificationStatus.Aprobado)
                {
                    entity.VerifiedAt = DateTime.UtcNow;
                    entity.VerifiedById = dto.VerifiedById;
                    entity.IsVerified = true;
                    entity.DocumentStatus = DocumentStatus.Activo;
                    _logger.LogDebug("Documento de vehículo con ID {DocumentId} marcado como aprobado", id);
                }
                else if (dto.VerificationStatus == VerificationStatus.Rechazado)
                {
                    entity.VerifiedAt = DateTime.UtcNow;
                    entity.VerifiedById = dto.VerifiedById;
                    entity.IsVerified = false;
                    entity.DocumentStatus = DocumentStatus.Inactivo;
                    _logger.LogDebug("Documento de vehículo con ID {DocumentId} marcado como rechazado. Razón: {RejectionReason}", 
                        id, dto.RejectionReason);
                }
                else
                {
                    entity.VerifiedAt = null;
                    entity.VerifiedById = null;
                    entity.RejectionReason = null;
                    entity.IsVerified = false;
                    _logger.LogDebug("Documento de vehículo con ID {DocumentId} marcado como pendiente", id);
                }

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Estado de verificación del documento de vehículo con ID {DocumentId} actualizado: {PreviousStatus} -> {NewStatus}", 
                    id, previousStatus, dto.VerificationStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de verificación del documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        // Actualizar el estado del documento de un vehiculo
        public async Task UpdateDocumentStatusAsync(int id, UpdateVehicleDocumentStatusRequestDto dto)
        {
            _logger.LogDebug("Actualizando estado del documento de vehículo con ID {DocumentId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para actualización de estado", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                var previousStatus = entity.DocumentStatus;
                entity.DocumentStatus = dto.DocumentStatus;

                // Si se marca como expirado, actualizar también VerificationStatus
                if (dto.DocumentStatus == DocumentStatus.Expirado)
                {
                    entity.VerificationStatus = VerificationStatus.Rechazado;
                    entity.RejectionReason = "Documento expirado";
                    entity.VerifiedAt = DateTime.UtcNow;
                    _logger.LogDebug("Documento de vehículo con ID {DocumentId} marcado como expirado", id);
                }

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Estado del documento de vehículo con ID {DocumentId} actualizado: {PreviousStatus} -> {NewStatus}",
                    id, previousStatus, dto.DocumentStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        // Actualizar el estado del documento de todos los documentos expirados 
        public async Task UpdateExpiredDocumentsAsync()
        {
            _logger.LogDebug("Actualizando documentos de vehículos expirados");
            
            try
            {
                var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
                var currentDate = DateTime.UtcNow;
                var updatedCount = 0;

                foreach (var document in expiredDocuments)
                {
                    if (document.DocumentStatus != DocumentStatus.Expirado)
                    {
                        document.DocumentStatus = DocumentStatus.Expirado;
                        document.VerificationStatus = VerificationStatus.Rechazado;
                        document.VerifiedAt = currentDate;
                        document.RejectionReason = "Documento marcado como expirado automáticamente por el sistema";
                        await _repository.UpdateAsync(document);
                        updatedCount++;
                    }
                }

                _logger.LogInformation("Se actualizaron {UpdatedCount} documentos de vehículos expirados", updatedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documentos de vehículos expirados");
                throw;
            }
        }

        // Actualizar la ruta del documento del vehiculo
        public async Task UpdateFilePathAsync(int id, UpdateVehicleDocumentFilePathRequestDto dto)
        {
            _logger.LogDebug("Actualizando ruta de archivo del documento de vehículo con ID {DocumentId}", id);
            
            try
            {
                var document = await _repository.GetByIdAsync(id);
                if (document == null)
                {
                    _logger.LogWarning("Documento de vehículo con ID {DocumentId} no encontrado para actualización de ruta de archivo", id);
                    throw new KeyNotFoundException($"Documento con Id {id} no encontrado");
                }

                // Validar que el documento no este verificado para permitir cambios
                if (document.VerificationStatus == VerificationStatus.Aprobado)
                {
                    _logger.LogWarning("Intento de modificar documento de vehículo aprobado con ID {DocumentId}", id);
                    throw new InvalidOperationException("No se puede modificar un documento que ya ha sido aprobado");
                }

                // Actualizar la informacion del documento
                document.FilePath = dto.FilePath;
                document.MimeType = dto.MimeType;

                // Reiniciar estado de verificacion cuando se sube un nuevo documento
                document.VerificationStatus = VerificationStatus.Pendiente;
                document.VerifiedAt = null;
                document.VerifiedBy = null;
                document.RejectionReason = null;
                document.IsVerified = false;

                await _repository.UpdateAsync(document);
                _logger.LogInformation("Ruta de archivo del documento de vehículo con ID {DocumentId} actualizada exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar ruta de archivo del documento de vehículo con ID {DocumentId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetExpiredDocumentsAsync()
        {
            _logger.LogDebug("Obteniendo documentos de vehículos expirados");

            try
            {
                var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
                _logger.LogDebug("Se obtuvieron {Count} documentos de vehículos expirados", expiredDocuments.Count());
                return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(expiredDocuments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos de vehículos expirados");
                throw;
            }
        }

        // Obtener el estado de verificacion de un documento
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            _logger.LogDebug("Obteniendo documentos de vehículos con estado de verificación {VerificationStatus}", status);

            try
            {
                var documents = await _repository.GetDocumentsByVerificationStatusAsync(status);
                _logger.LogDebug("Se obtuvieron {Count} documentos de vehículos con estado de verificación {VerificationStatus}",
                    documents.Count(), status);
                return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos de vehículos con estado de verificación {VerificationStatus}", status);
                throw;
            }
        }
        
        // Obtener el estado de documento de un documento de vehiculo
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status)
        {
            _logger.LogDebug("Obteniendo documentos de vehículos con estado {DocumentStatus}", status);
            
            try
            {
                var documents = await _repository.GetDocumentsByDocumentStatusAsync(status);
                _logger.LogDebug("Se obtuvieron {Count} documentos de vehículos con estado {DocumentStatus}", 
                    documents.Count(), status);
                return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos de vehículos con estado {DocumentStatus}", status);
                throw;
            }
        }

        // Verificar todos los documentos de una empresa y actualiza su estado de verificacion 
        public async Task<bool> VerifyVehicleDocumentsAndUpdateStatusAsync(int vehicleId)
        {
            try
            {
                var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado", vehicleId);
                    return false;
                }

                var documents = await _repository.GetByVehicleIdAsync(vehicleId);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();

                if (!activeDocuments.Any())
                {
                    vehicle.VerificationStatus = VerificationStatus.Pendiente;
                    await _vehicleRepository.UpdateAsync(vehicle);
                    _logger.LogInformation("Vehículo {VehicleId} no tiene documentos - Estado: Pendiente", vehicleId);
                    return false;
                }

                var currentDate = DateTime.UtcNow;
                
                // USAR EL DICCIONARIO DE DOCUMENTOS REQUERIDOS
                var requiredTypes = RequiredDocuments.VehicleRequiredDocuments.Keys.ToList();
                var existingTypes = activeDocuments.Select(d => d.DocumentType).ToList();

                var approvedDocuments = activeDocuments.Count(d => 
                    d.VerificationStatus == VerificationStatus.Aprobado && 
                    (!d.ExpiryDate.HasValue || d.ExpiryDate >= currentDate));

                var expiredDocuments = activeDocuments.Count(d => 
                    d.ExpiryDate.HasValue && d.ExpiryDate < currentDate);

                var missingRequiredDocuments = requiredTypes.Except(existingTypes).ToList();

                var hasAllRequiredDocuments = !missingRequiredDocuments.Any();
                var allRequiredApproved = approvedDocuments >= requiredTypes.Count;
                var noExpiredDocuments = expiredDocuments == 0;

                var isFullyVerified = hasAllRequiredDocuments && allRequiredApproved && noExpiredDocuments;

                var previousStatus = vehicle.VerificationStatus;
                vehicle.VerificationStatus = isFullyVerified ? 
                    VerificationStatus.Aprobado : VerificationStatus.Pendiente;

                await _vehicleRepository.UpdateAsync(vehicle);

                _logger.LogInformation(
                    "Estado de verificación de vehículo {VehicleId} actualizado: {PreviousStatus} -> {NewStatus}. " +
                    "Documentos: {Approved}/{Required} aprobados, {Missing} faltantes, {Expired} expirados", 
                    vehicleId, previousStatus, vehicle.VerificationStatus, 
                    approvedDocuments, requiredTypes.Count, missingRequiredDocuments.Count, expiredDocuments);

                return isFullyVerified;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando documentos de vehículo {VehicleId}", vehicleId);
                return false;
            }
        }

        public async Task<VehicleVerificationStatusDto> GetVehicleVerificationStatusAsync(int vehicleId)
        {
            _logger.LogDebug("Obteniendo estado de verificación del vehículo {VehicleId}", vehicleId);
            
            try
            {
                var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
                if (vehicle == null)
                {
                    _logger.LogWarning("Vehículo con ID {VehicleId} no encontrado", vehicleId);
                    throw new KeyNotFoundException($"Vehículo con ID {vehicleId} no encontrado");
                }

                var documents = await _repository.GetByVehicleIdAsync(vehicleId);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();
                var currentDate = DateTime.UtcNow;

                // USAR EL DICCIONARIO DE DOCUMENTOS REQUERIDOS
                var requiredTypes = RequiredDocuments.VehicleRequiredDocuments.Keys.ToList();
                var existingTypes = activeDocuments.Select(d => d.DocumentType).ToList();

                var approvedDocuments = activeDocuments.Count(d => 
                    d.VerificationStatus == VerificationStatus.Aprobado && 
                    (!d.ExpiryDate.HasValue || d.ExpiryDate >= currentDate));

                var expiredDocuments = activeDocuments.Count(d => 
                    d.ExpiryDate.HasValue && d.ExpiryDate < currentDate);

                var missingRequiredDocuments = requiredTypes.Except(existingTypes)
                    .Select(t => RequiredDocuments.VehicleRequiredDocuments[t])
                    .ToList();

                _logger.LogDebug("Estado de verificación obtenido para vehículo {VehicleId}: {Status}", 
                    vehicleId, vehicle.VerificationStatus);

                return new VehicleVerificationStatusDto
                {
                    VehicleId = vehicleId,
                    VerificationStatus = vehicle.VerificationStatus,
                    IsFullyVerified = vehicle.VerificationStatus == VerificationStatus.Aprobado,
                    TotalRequiredDocuments = requiredTypes.Count,
                    ApprovedDocuments = approvedDocuments,
                    ExpiredDocuments = expiredDocuments,
                    MissingDocuments = missingRequiredDocuments,
                    TotalDocuments = activeDocuments.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estado de verificación del vehículo {VehicleId}", vehicleId);
                throw;
            }
        }

    }

}