using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Services
{
    public class VehicleDocumentService : IVehicleDocumentService
    {
        private readonly IVehicleDocumentRepository _repository;
        private readonly IMapper _mapper;

        public VehicleDocumentService(IVehicleDocumentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Obtener documento de vehiculo por su id
        public async Task<VehicleDocumentResponseDto> GetByIdAsync(int id)
        {
            var doc = await _repository.GetWithDetailsAsync(id);
            if (doc == null)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
            return _mapper.Map<VehicleDocumentResponseDto>(doc);
        }

        // Obtener todos los documentos de vehiculos registrados
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetAllAsync()
        {
            var docs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
        }

        // Obtener Vehiculo por su id
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByVehicleIdAsync(int vehicleId)
        {
            var docs = await _repository.GetByVehicleIdAsync(vehicleId);
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
        }

        // Crear un documento de vehiculo
        public async Task<VehicleDocumentResponseDto> CreateAsync(CreateVehicleDocumentRequestDto dto)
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
                VerificationStatus = VerificationStatus.Pendiente
            };

            var createdDocument = await _repository.AddAsync(document);
            return _mapper.Map<VehicleDocumentResponseDto>(createdDocument);
        }
        public async Task UpdateAsync(int id, UpdateVehicleDocumentRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");

            entity.DocumentName = dto.DocumentName ?? entity.DocumentName;
            entity.DocumentDescription = dto.DocumentDescription ?? entity.DocumentDescription;
            entity.FilePath = dto.FilePath ?? entity.FilePath;
            entity.MimeType = dto.MimeType ?? entity.MimeType;
            entity.ExpiryDate = dto.ExpiryDate ?? entity.ExpiryDate;
            entity.RejectionReason = dto.RejectionReason ?? entity.RejectionReason;

            await _repository.UpdateAsync(entity);
        }

        // Eliminar Documento de vehiculo
        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
            await _repository.DeleteAsync(entity);
        }

        // Eliminacion logica de un documento
        public async Task SoftDeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");

            entity.DateDeletionAt = DateTime.UtcNow;
            entity.UserDeletion = "system";
            entity.Status = "DOCUMENTO ELIMINADO LOGICAMENTE";

            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID: {id} no encontrado");
        }

        // Actualizar 
        public async Task UpdateVerificationStatusAsync(int id, UpdateVehicleDocumentVerificationStatusRequestDto dto)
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

        public async Task UpdateDocumentStatusAsync(int id, UpdateVehicleDocumentStatusRequestDto dto)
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

        // Actualizar todos los 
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

        // Actualizar la ruta del documento del vehiculo
        public async Task UpdateFilePathAsync(int id, UpdateVehicleDocumentFilePathRequestDto dto)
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

        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetExpiredDocumentsAsync()
        {
            var expiredDocuments = await _repository.GetExpiredDocumentsAsync();
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(expiredDocuments);
        }
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status)
        {
            var documents = await _repository.GetDocumentsByVerificationStatusAsync(status);
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(documents);
        }
        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status)
        {
            var documents = await _repository.GetDocumentsByDocumentStatusAsync(status);
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(documents);
        }
    }

}