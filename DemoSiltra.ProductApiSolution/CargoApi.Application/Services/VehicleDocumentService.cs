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

        public async Task<VehicleDocumentResponseDto> GetByIdAsync(int id)
        {
            var doc = await _repository.GetWithDetailsAsync(id);
            if (doc == null)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
            return _mapper.Map<VehicleDocumentResponseDto>(doc);
        }

        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetAllAsync()
        {
            var docs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
        }

        public async Task<IEnumerable<VehicleDocumentResponseDto>> GetByVehicleIdAsync(int vehicleId)
        {
            var docs = await _repository.GetByVehicleIdAsync(vehicleId);
            return _mapper.Map<IEnumerable<VehicleDocumentResponseDto>>(docs);
        }

        public async Task<VehicleDocumentResponseDto> CreateAsync(CreateVehicleDocumentRequestDto dto)
        {
            var document = new VehicleDocument
            {
                VehicleId = dto.VehicleId,
                DocumentType = ParseDocumentType(dto.DocumentType),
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

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
            await _repository.DeleteAsync(entity);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento de vehículo con ID {id} no encontrado");
        }

        private DocumentTypeVehicle ParseDocumentType(string documentType)
        {
            if (int.TryParse(documentType, out int numericValue))
            {
                return (DocumentTypeVehicle)numericValue;
            }

            if (Enum.TryParse<DocumentTypeVehicle>(documentType, true, out var enumValue))
            {
                return enumValue;
            }

            throw new ArgumentException($"Tipo de documento inválido: {documentType}");
        }

    }

}