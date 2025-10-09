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
    public class CompanyDocumentService : ICompanyDocumentService
    {
        private readonly ICompanyDocumentRepository _repository;
        private readonly ICompanyRepository _companyRepository; 
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyDocumentService> _logger;

        public CompanyDocumentService(ICompanyDocumentRepository repository, ICompanyRepository companyRepository, IMapper mapper, ILogger<CompanyDocumentService> logger)
        {
            _repository = repository;
            _companyRepository = companyRepository;
            _mapper = mapper;
            _logger = logger;
        }

        // Obtener documentos por ID con detalles
        public async Task<CompanyDocumentResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Obteniendo documento con ID {DocumentId}", id);
            try
            {
                var doc = await _repository.GetWithDetailsAsync(id);
                if (doc == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado", id);

                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado.");
                }

                _logger.LogDebug("Documento con ID {DocumentId} obtenido exitosamente", id);

                return _mapper.Map<CompanyDocumentResponseDto>(doc);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento ID {DocumentId}", id);
                throw;
            }
        }

        // Obtener todos los documentos de la empresa
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetAllAsync()
        {
            _logger.LogDebug("Obteniendo todos los documentos");

            try
            {
                var docs = await _repository.GetAllAsync();
                _logger.LogDebug("Se obtuvieron {Count} documentos", docs.Count());
                return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos");
                throw;
            }   
        }

        // Obtener documentos por ID de la empresa
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByCompanyIdAsync(int companyId)
        {
            _logger.LogDebug("Obteniendo documentos para la empresa {CompanyId}", companyId);

            try
            {
                var docs = await _repository.GetByCompanyIdAsync(companyId);
                _logger.LogDebug("Se obtuvieron {Count} documentos para la empresa {CompanyId}", docs.Count(), companyId);
                return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos para la empresa {CompanyId}", companyId);
                throw;
            }
            
        }

        // Crear nuevo Documento de la empresa
        public async Task<CompanyDocumentResponseDto> CreateAsync(CreateCompanyDocumentRequestDto dto)
        {
            _logger.LogDebug("Creando nuevo documento para la empresa {CompanyId}", dto.CompanyId);

            try
            {
                var document = new CompanyDocument
                {
                    CompanyId = dto.CompanyId,
                    DocumentType = dto.DocumentType,
                    DocumentName = dto.DocumentName,
                    DocumentDescription = dto.DocumentDescription,
                    UserRegistry = "system",
                    FilePath = dto.FilePath,
                    MimeType = dto.MimeType,
                    ExpiryDate = dto.ExpiryDate,
                    VerificationStatus = VerificationStatus.Pendiente,
                    IsActive = dto.IsActive
                };

                var createdDocument = await _repository.AddAsync(document);
                _logger.LogInformation("Documento creado exitosamente con ID {DocumentId} para la empresa {CompanyId}", createdDocument.Id, dto.CompanyId);
                return _mapper.Map<CompanyDocumentResponseDto>(createdDocument);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento para la empresa {CompanyId}", dto.CompanyId);
                throw;
            }
            
        }

        // Actualizar Documento de la empresa
        public async Task UpdateAsync(int id, UpdateCompanyDocumentRequestDto dto)
        {
            _logger.LogDebug("Actualizando documento con ID {DocumentId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado para  la actualizacion", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                entity.UpdatedAt = DateTime.UtcNow;
                entity.UserModification = "system";
                entity.Status = "MODIFICADO POR USUARIO";
                _mapper.Map(dto, entity);
                await _repository.UpdateAsync(entity);

                _logger.LogInformation("Documento con ID {DocumentId} actualizado con exito", id);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Error al actualizar documento con ID {DocumentId}", id);
            }
            
        }

        // Eliminar Documento de la empresa
        public async Task DeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando documento con ID {DocumentId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado para su eliminacion", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                await _repository.DeleteAsync(entity);
                _logger.LogInformation("Documento con ID {DocumentId} eliminado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento con ID {DocumentId}", id);
                throw;
            }
            
        }

        // Eliminar logicamente el Documento de la empresa
        public async Task SoftDeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando logicamente documento con ID {DocumentId}", id);

            try
            {
                var document = await _repository.GetByIdAsync(id);
                if (document == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado para su eliminacion", id);
                    throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
                }

                document.DateDeletionAt = DateTime.UtcNow;
                document.UserDeletion = "system";
                document.IsActive = false;
                document.Status = "DOCUMENTO ELIMINADO LOGICAMENTE";

                var success = await _repository.SoftDeleteAsync(id);
                if (!success)
                {
                    _logger.LogWarning("No se pudo eliminar logicamente el documento con ID {DocumentId}", id);
                    throw new KeyNotFoundException($"Documento con ID: {id} no encontrado");
                }
                _logger.LogInformation("Documento con ID {DocumentId} eliminado logicamente exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar logicamente docuemnto con ID {DocumentId}", id);
                throw;
            }
        }

        // Actualizar el estado de verificacion del documento
        public async Task UpdateVerificationStatusAsync(int id, UpdateCompanyDocumentVerificationStatusRequestDto dto)
        {
            _logger.LogDebug("Actualizando estado de verificacion del documento con ID {DocumentId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado para actualizacion de estado de verificacion", id);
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
                    _logger.LogDebug("Documento con ID {DocumentId} marcado como aprobado", id);
                }
                else if (dto.VerificationStatus == VerificationStatus.Rechazado)
                {
                    entity.VerifiedAt = DateTime.UtcNow;
                    entity.VerifiedById = dto.VerifiedById;
                    entity.IsVerified = false;
                    entity.DocumentStatus = DocumentStatus.Inactivo;
                    _logger.LogDebug("Documento con ID {DocumentId} marcado como rechazado. Razon: {RejectionReason}", id, dto.RejectionReason);
                }
                else
                {
                    entity.VerifiedAt = null;
                    entity.VerifiedById = null;
                    entity.RejectionReason = null;
                    entity.IsVerified = false;
                    entity.DocumentStatus = DocumentStatus.Inactivo;
                    _logger.LogDebug("Documento con ID {DocumentId} marcado como pendiente", id);
                }

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Estado de verificacion del documento con ID {DocumentId} actualizado {PreviousStatus} -> {NewStatus}", id, previousStatus, dto.VerificationStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de verificación del documento con ID {DocumentId}", id);
                throw;
            }
            
        }

        // Actualizar el estado de documento expirado
        public async Task UpdateDocumentStatusAsync(int id, UpdateCompanyDocumentStatusRequestDto dto)
        {
            _logger.LogDebug("Actualizando estado del documento con ID {DocumentId}", id);

            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentId} no encontrado para la actualizacion de estado", id);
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
                    _logger.LogDebug("Documento con ID {DocumentId} marcado como expirado", id);
                }

                await _repository.UpdateAsync(entity);
                _logger.LogInformation("Estado del documento con ID {DocumentId} actualizado: {PreviousStatus} -> {NewStatus}", id, previousStatus, dto.DocumentStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del documento con ID {DocumentId}", id);
                throw;
            }
            
        }

        // Actualizar todos lo documentos expirados
        public async Task UpdateExpiredDocumentsAsync()
        {
            _logger.LogDebug("Actualizando documentos expirados");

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

                _logger.LogInformation("Se actualizaron {UpdateCount} documentos expirados", updatedCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documentos expirados");
                throw;
            }
            
        }

        // Actualizar la ruta del archivo del documento de una empresa
        public async Task UpdateFilePathAsync(int id, UpdateCompanyDocumentFilePathRequestDto dto)
        {
            _logger.LogDebug("Actualizando ruta de archivos del documento con ID {DocumentId}", id);

            try
            {
                var document = await _repository.GetByIdAsync(id);
                if (document == null)
                {
                    _logger.LogWarning("Documento con ID {DocumentoId} no encontrado para la actualizacion de ruta de archivo", id);
                    throw new KeyNotFoundException($"Documento con Id {id} no encontrado");
                }

                // Validar que el documento no este verificado para permitir cambios
                if (document.VerificationStatus == VerificationStatus.Aprobado)
                {
                    _logger.LogWarning("Intento de modificar documento aprobado con ID {DocumentId}", id);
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
                _logger.LogInformation("Ruta de archivo del documento con ID {DocumentId} actualizada exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar ruta de archivo del documento con ID {DocumentId}", id);
                throw;
            }
        }

        // Obtener todos los documentos expirados
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetExpiredDocumentsAsync()
        {
            _logger.LogDebug("Obteniendo todos los documentos expirados");

            try
            {
                var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
                _logger.LogDebug("Se obtuvieron {Count} documentos expirados", expiredDocuments.Count());
                return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(expiredDocuments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos expirados");
                throw;
            }
        }

        // Obtener todos los documentos filtrados por estado de verificacion
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            _logger.LogDebug("Obteniendo todos los documentos filtrados por su estado de verificacion");

            try
            {
                var documents = await _repository.GetDocumentsByVerificationStatusAsync(status);
                _logger.LogDebug("Se obtuvieron {Count} documentos con estado de verificacion {VerificationStatus}", documents.Count(), status);
                return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado de verificación {VerificationStatus}", status);
                throw;
            }
            
        }

        // Obtener todos los documentos filtrados por estado de documento
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status)
        {
            _logger.LogDebug("Obteniendo todos los documentos filtrados por su estado de documento");

            try
            {
                var documents = await _repository.GetDocumentsByDocumentStatusAsync(status);
                _logger.LogDebug("Se obtuvieron {Count} documentos con estado de documento {DocumentStatus}", documents.Count(), status);
                return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(documents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado {DocumentStatus}", status);
                throw;
            }
            
        }

        // Verificar todos los documentos de una empresa y actualiza su estado de verificacion
        public async Task<bool> VerifyCompanyDocumentsAndUpdateStatusAsync(int companyId)
        {
            _logger.LogDebug("Verificando documentos de la empresa {CompanyId}", companyId);

            try
            {
                var company = await _companyRepository.GetByIdAsync(companyId);
                if (company == null)
                {
                    _logger.LogWarning("Empresa con ID {CompanyId} no encontrada", companyId);

                    return false;
                }

                // Obtener todos los documentos activos de la empresa
                var documents = await _repository.GetByCompanyIdAsync(companyId);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();

                if (!activeDocuments.Any())
                {
                    company.VerificationStatus = VerificationStatus.Pendiente;
                    await _companyRepository.UpdateAsync(company);
                    _logger.LogInformation("Empresa {CompanyId} no tienen documentos - Estado: Pendiente", companyId);
                    return false;
                }

                var currentDate = DateTime.UtcNow;

                // Verificar documentos requiredos usando el diccionario de enums
                var requiredTypes = RequiredDocuments.CompanyRequiredDocuments.Keys.ToList();

                var existingTypes = activeDocuments.Select(d => d.DocumentType).ToList();

                // Verificar documentos aprobados y no expirados
                var approvedDocuments = activeDocuments.Count(d => d.VerificationStatus == VerificationStatus.Aprobado && (!d.ExpiryDate.HasValue || d.ExpiryDate >= currentDate));
                var expiredDocuments = activeDocuments.Count(d => d.ExpiryDate.HasValue && d.ExpiryDate < currentDate);
                var missingRequiredDocuments = requiredTypes.Except(existingTypes).ToList();

                // Determinar si esta completamente verificado
                var hasAllRequiredDocuments = !missingRequiredDocuments.Any();
                var allRequiredApproved = approvedDocuments >= requiredTypes.Count;
                var noExpiredDocuments = expiredDocuments == 0;

                var isFullyVerified = hasAllRequiredDocuments && allRequiredApproved && noExpiredDocuments;

                // Actualizar estado de la empresa
                var previousStatus = company.VerificationStatus;
                company.VerificationStatus = isFullyVerified ? VerificationStatus.Aprobado : VerificationStatus.Pendiente;

                await _companyRepository.UpdateAsync(company);

                _logger.LogInformation("Estado de verificacion de empresa {CompanyId} actualizado: {PreviousStatus} -> {NewStatus}." + "Documentos: {Approved}/{Required} aprobados, {Missing} faltantes, {Expired} expirados",
                    companyId, previousStatus, company.VerificationStatus, approvedDocuments, requiredTypes.Count, missingRequiredDocuments.Count, expiredDocuments);

                return isFullyVerified;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar documentos de empresa {CompanyId}", companyId);
                return false;
            }
        }

        // Obtener el estado de verificacion de una empresa
        public async Task<CompanyVerificationStatusDto> GetCompanyVerificationStatusAsync(int companyId)
        {
            _logger.LogDebug("Obteniendo el estado de verificacion de la empresa {CompanyId}", companyId);

            try
            {
                var company = await _companyRepository.GetByIdAsync(companyId);
                if (company == null)
                {
                    _logger.LogWarning("Empresa con ID {CompanyId} no encotrado", companyId);
                    throw new KeyNotFoundException($"Empresa con ID {companyId} no encontrada");
                }

                var documents = await _repository.GetByCompanyIdAsync(companyId);
                var activeDocuments = documents.Where(d => d.IsActive).ToList();
                var currentDate = DateTime.UtcNow;

                // Usar el diccionario de documentos requeridos
                var requiredTypes = RequiredDocuments.CompanyRequiredDocuments.Keys.ToList();
                var existingTypes = activeDocuments.Select(d => d.DocumentType).ToList();
                var approvedDocuments = activeDocuments.Count(d => d.VerificationStatus == VerificationStatus.Aprobado && (!d.ExpiryDate.HasValue || d.ExpiryDate >= currentDate));

                var expiredDocuments = activeDocuments.Count(d => d.ExpiryDate.HasValue && d.ExpiryDate < currentDate);

                // Obtener nombres de documentos faltantes
                var missingRequiredDocuments = requiredTypes.Except(existingTypes)
                    .Select(t => RequiredDocuments.CompanyRequiredDocuments[t])
                    .ToList();

                _logger.LogDebug("Estado de verificacion obtenido para la empresa {CompanyId} :  {Status}", companyId, company.VerificationStatus);

                return new CompanyVerificationStatusDto
                {
                    CompanyId = companyId,
                    VerificationStatus = company.VerificationStatus,
                    isFullyVerified = company.VerificationStatus == VerificationStatus.Aprobado,
                    TotalRequiredDocuments = requiredTypes.Count,
                    AppovedDocuments = approvedDocuments,
                    ExpiredDocuments = expiredDocuments,
                    MissingDocuments = missingRequiredDocuments,
                    TotalDocuments = activeDocuments.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el estado de verificacion de la emrpesa {CompanyId}", companyId);
                throw;
            }
            
        } 
    }
}