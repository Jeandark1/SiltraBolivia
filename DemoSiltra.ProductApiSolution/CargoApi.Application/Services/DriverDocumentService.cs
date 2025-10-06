using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CargoApi.Domain.Enums;

namespace CargoApi.Application.Services
{
    public class DriverDocumentService : IDriverDocumentService
    {
        private readonly IDriverDocumentRepository _repository;
        private readonly IDriverRepository _driverRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<DriverDocumentService> _logger;

        public DriverDocumentService(IDriverDocumentRepository repository, IDriverRepository driverRepository, IMapper mapper, ILogger<DriverDocumentService> logger)
        {
            _repository = repository;
            _driverRepository = driverRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // Obtener documentos por ID con detalles
        public async Task<DriverDocumentResponseDto> GetByIdAsync(int id)
        {
            var doc = await _repository.GetWithDetailsAsync(id);
            if (doc == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
            return _mapper.Map<DriverDocumentResponseDto>(doc);
        }

        // Obtener todos los documentos de conductores
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetAllAsync()
        {
            var docs = await _repository.GetAllAsync();
            if (docs == null)
            {
                throw new KeyNotFoundException($"Documentos: {docs}");
            }
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(docs);
        }

        // Obtener documentos por ID de conductor
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetByDriverIdAsync(int driverId)
        {
            var docs = await _repository.GetByDriverIdAsync(driverId);
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(docs);
        }

        //Crear nuevo Documento del conductor
        public async Task<DriverDocumentResponseDto> CreateAsync(CreateDriverDocumentRequestDto dto)
        {
            // Convertir el string DocumentType a enum si es necesario
            var document = new DriverDocument
            {
                DriverId = dto.DriverId,
                DocumentType = dto.DocumentType,
                DocumentName = dto.DocumentName,
                DocumentDescription = dto.DocumentDescription,
                FilePath = dto.FilePath,
                MimeType = dto.MimeType,
                ExpiryDate = dto.ExpiryDate,
                VerificationStatus = VerificationStatus.Pendiente,
                IsActive = dto.IsActive
            };

            var createdDocument = await _repository.AddAsync(document);
            return _mapper.Map<DriverDocumentResponseDto>(createdDocument);
        }

        public async Task UpdateAsync(int id, UpdateDriverDocumentRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UserModification = "system";
            entity.Status = "MODIFICADO POR USUARIO";

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
            await _repository.DeleteAsync(entity);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");

            document.DateDeletionAt = DateTime.UtcNow;
            document.UserDeletion = "system";
            document.IsActive = false;
            document.Status = "DOCUMENTO ELIMINADO LOGICAMENTE";

            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID: {id} no encontrado");
        }
        public async Task UpdateVerificationStatusAsync(int id, UpdateDriverDocumentVerificationStatusRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");

            entity.VerificationStatus = dto.VerificationStatus;
            entity.RejectionReason = dto.RejectionReason;

            if (dto.VerificationStatus == VerificationStatus.Aprobado)
            {
                entity.VerifiedAt = DateTime.UtcNow;
                entity.VerifiedById = dto.VerifiedById;
                entity.IsVerified = true;
                entity.DocumentStatus = DocumentStatus.Activo;
            }
            else if (dto.VerificationStatus == VerificationStatus.Rechazado)
            {
                entity.VerifiedAt = DateTime.UtcNow;
                entity.VerifiedById = dto.VerifiedById;
                entity.IsVerified = false;
                entity.DocumentStatus = DocumentStatus.Inactivo;
            }
            else
            {
                entity.VerifiedAt = null;
                entity.VerifiedById = null;
                entity.RejectionReason = null;
                entity.IsVerified = false;
            }

            await _repository.UpdateAsync(entity);
        }

        public async Task UpdateDocumentStatusAsync(int id, UpdateDriverDocumentStatusRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");

            entity.DocumentStatus = dto.DocumentStatus;

            // Si se marca como expirado, actualizar también VerificationStatus
            if (dto.DocumentStatus == DocumentStatus.Expirado)
            {
                entity.VerificationStatus = VerificationStatus.Rechazado;
                entity.RejectionReason = "Documento expirado";
                entity.VerifiedAt = DateTime.UtcNow;
            }

            await _repository.UpdateAsync(entity);
        }

        public async Task UpdateExpiredDocumentsAsync()
        {
            var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
            var currentDate = DateTime.UtcNow;

            foreach (var document in expiredDocuments)
            {
                if (document.DocumentStatus != DocumentStatus.Expirado)
                {
                    document.DocumentStatus = DocumentStatus.Expirado;
                    document.VerificationStatus = VerificationStatus.Rechazado;
                    document.VerifiedAt = currentDate;
                    document.RejectionReason = "Documento marcado como expirado automáticamente por el sistema";
                    await _repository.UpdateAsync(document);
                }
            }
        }

        // Actualizar la ruta del documento de un conductor
        public async Task UpdateFilePathAsync(int id, UpdateDriverDocumentFilePathRequestDto dto)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new KeyNotFoundException($"Documento con Id {id} no encontrado");

            // Validar que el documento no este verificado para permitir cambios
            if (document.VerificationStatus == VerificationStatus.Aprobado)
                throw new InvalidOperationException("No se puede modificar un documento que ya ha sido aprobado");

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
        }

        public async Task<IEnumerable<DriverDocumentResponseDto>> GetExpiredDocumentsAsync()
        {
            var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(expiredDocuments);
        }
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            var documents = await _repository.GetDocumentsByVerificationStatusAsync(status);
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(documents);
        }
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status)
        {
            var documents = await _repository.GetDocumentsByDocumentStatusAsync(status);
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(documents);
        }

        // Verificar todos los documentos de un conductor y actualiza su estado de verificacion
        public async Task<bool> VerifyDriverDocumentsAndUpdateStatusAsync(int driverId)
        {
            try
            {
                var driver = await _driverRepository.GetByIdAsync(driverId);
                if (driver == null)
                {
                    _logger.LogWarning("Conductor con ID {DriverId} no encontrado", driverId);

                    return false;
                }

                var documents = await _repository.GetByDriverIdAsync(driverId);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();

                if (!activeDocuments.Any())
                {
                    driver.VerificationStatus = VerificationStatus.Pendiente;
                    await _driverRepository.UpdateAsync(driver);
                    _logger.LogInformation("Conductor {DriverId} no tiene documentos - Estado: Pendiente", driverId);
                    return false;
                }

                var currentDate = DateTime.UtcNow;

                // USAR EL DICCIONARIO DE DOCUMENTOS REQUERIDOS
                var requiredTypes = RequiredDocuments.DriverRequiredDocuments.Keys.ToList();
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

                var previousStatus = driver.VerificationStatus;
                driver.VerificationStatus = isFullyVerified ?
                    VerificationStatus.Aprobado : VerificationStatus.Pendiente;

                await _driverRepository.UpdateAsync(driver);

                _logger.LogInformation(
                    "Estado de verificación de conductor {DriverId} actualizado: {PreviousStatus} -> {NewStatus}. " +
                    "Documentos: {Approved}/{Required} aprobados, {Missing} faltantes, {Expired} expirados",
                    driverId, previousStatus, driver.VerificationStatus,
                    approvedDocuments, requiredTypes.Count, missingRequiredDocuments.Count, expiredDocuments);

                return isFullyVerified;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando documentos de conductor {DriverId}", driverId);
                return false;
            }
        }

        public async Task<DriverVerificationStatusDto> GetDriverVerificationStatusAsync(int driverId)
        {
            var driver = await _driverRepository.GetByIdAsync(driverId);
            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {driverId} no encontrado");

            var documents = await _repository.GetByDriverIdAsync(driverId);
            var activeDocuments = documents.Where(d => d.IsActive).ToList();
            var currentDate = DateTime.UtcNow;

            // USAR EL DICCIONARIO DE DOCUMENTOS REQUERIDOS
            var requiredTypes = RequiredDocuments.DriverRequiredDocuments.Keys.ToList();
            var existingTypes = activeDocuments.Select(d => d.DocumentType).ToList();

            var approvedDocuments = activeDocuments.Count(d => 
                d.VerificationStatus == VerificationStatus.Aprobado && 
                (!d.ExpiryDate.HasValue || d.ExpiryDate >= currentDate));

            var expiredDocuments = activeDocuments.Count(d => 
                d.ExpiryDate.HasValue && d.ExpiryDate < currentDate);

            var missingRequiredDocuments = requiredTypes.Except(existingTypes)
                .Select(t => RequiredDocuments.DriverRequiredDocuments[t])
                .ToList();

            return new DriverVerificationStatusDto
            {
                DriverId = driverId,
                VerificationStatus = driver.VerificationStatus,
                IsFullyVerified = driver.VerificationStatus == VerificationStatus.Aprobado,
                TotalRequiredDocuments = requiredTypes.Count,
                ApprovedDocuments = approvedDocuments,
                ExpiredDocuments = expiredDocuments,
                MissingDocuments = missingRequiredDocuments,
                TotalDocuments = activeDocuments.Count
            };
        }
    }
}

