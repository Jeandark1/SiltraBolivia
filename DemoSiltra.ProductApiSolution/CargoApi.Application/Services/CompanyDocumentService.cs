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
    public class CompanyDocumentService : ICompanyDocumentService
    {
        private readonly ICompanyDocumentRepository _repository;

        private readonly IMapper _mapper;

        public CompanyDocumentService(ICompanyDocumentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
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
                DocumentType = ParseDocumentType(dto.DocumentType),
                DocumentName = dto.DocumentName,
                DocumentDescription = dto.DocumentDescription,
                UserRegistry = "system",
                FilePath = dto.FilePath,
                MimeType = dto.MimeType,
                ExpiryDate = dto.ExpiryDate,
                VerificationStatus = VerificationStatus.Pendiente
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
            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
        }
        
        // Método auxiliar para convertir string a enum
        private DocumentTypeCompany ParseDocumentType(string documentType)
        {
            if (int.TryParse(documentType, out int numericValue))
            {
                return (DocumentTypeCompany)numericValue;
            }
            
            if (Enum.TryParse<DocumentTypeCompany>(documentType, true, out var enumValue))
            {
                return enumValue;
            }

            throw new ArgumentException($"Tipo de documento inválido: {documentType}");
        }
    }
}