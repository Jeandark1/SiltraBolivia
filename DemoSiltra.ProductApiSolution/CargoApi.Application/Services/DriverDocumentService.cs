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

namespace CargoApi.Application.Services
{
    public class DriverDocumentService : IDriverDocumentService
    {
        private readonly IDriverDocumentRepository _repository;
        private readonly IMapper _mapper;

        public DriverDocumentService(IDriverDocumentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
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
                VerificationStatus = VerificationStatus.Pendiente
            };

            var createdDocument = await _repository.AddAsync(document);
            return _mapper.Map<DriverDocumentResponseDto>(createdDocument);
        }

        public async Task UpdateAsync(int id, UpdateDriverDocumentRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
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
            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
        }
        
        // Método auxiliar para convertir string a enum
        private DocumentTypeDriver ParseDocumentType(string documentType)
        {
            if (int.TryParse(documentType, out int numericValue))
            {
                return (DocumentTypeDriver)numericValue;
            }
            
            if (Enum.TryParse<DocumentTypeDriver>(documentType, true, out var enumValue))
            {
                return enumValue;
            }

            throw new ArgumentException($"Tipo de documento inválido: {documentType}");
        }
    }
}

