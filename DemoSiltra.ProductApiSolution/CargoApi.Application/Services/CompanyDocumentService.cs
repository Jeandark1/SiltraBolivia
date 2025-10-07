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
            var doc = await _repository.GetWithDetailsAsync(id);
            if (doc == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado.");
            return _mapper.Map<CompanyDocumentResponseDto>(doc);
        }

        // Obtener todos los documentos de la empresa
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetAllAsync()
        {
            var docs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(docs);
        }

        // Obtener documentos por ID de la empresa
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByCompanyIdAsync(int companyId)
        {
            var docs = await _repository.GetByCompanyIdAsync(companyId);
            return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(docs);
        }

        // Crear nuevo Documento de la empresa
        public async Task<CompanyDocumentResponseDto> CreateAsync(CreateCompanyDocumentRequestDto dto)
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
            return _mapper.Map<CompanyDocumentResponseDto>(createdDocument);
        }

        // Actualizar Documento de la empresa
        public async Task UpdateAsync(int id, UpdateCompanyDocumentRequestDto dto)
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

        // Eliminar Documento de la empresa
        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
            await _repository.DeleteAsync(entity);
        }

        // Eliminar logicamente el Documento de la empresa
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

        // Actualizar el estado de verificacion del documento
        public async Task UpdateVerificationStatusAsync(int id, UpdateCompanyDocumentVerificationStatusRequestDto dto)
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

        // Actualizar el estado de documento expirado
        public async Task UpdateDocumentStatusAsync(int id, UpdateCompanyDocumentStatusRequestDto dto)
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

        // Actualizar todos lo documentos expirados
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

        // Actualizar la ruta del archivo del documento de una empresa
        public async Task UpdateFilePathAsync(int id, UpdateCompanyDocumentFilePathRequestDto dto)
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

        // Obtener todos los documentos expirados
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetExpiredDocumentsAsync()
        {
            var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
            return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(expiredDocuments);
        }

        // Obtener todos los documentos filtrados por estado de verificacion
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            var documents = await _repository.GetDocumentsByVerificationStatusAsync(status);
            return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(documents);
        }

        // Obtener todos los documentos filtrados por estado de documento
        public async Task<IEnumerable<CompanyDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status)
        {
            var documents = await _repository.GetDocumentsByDocumentStatusAsync(status);
            return _mapper.Map<IEnumerable<CompanyDocumentResponseDto>>(documents);
        }

        // Verificar todos los documentos de una empresa y actualiza su estado de verificacion
        public async Task<bool> VerifyCompanyDocumentsAndUpdateStatusAsync(int companyId)
        {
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
            var company = await _companyRepository.GetByIdAsync(companyId);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con ID {companyId} no encontrada");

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
    }
}