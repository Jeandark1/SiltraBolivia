using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;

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

        public async Task<DriverDocumentResponseDto> GetByIdAsync(int id)
        {
            var doc = await _repository.GetWithDetailsAsync(id);
            if (doc == null)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
            return _mapper.Map<DriverDocumentResponseDto>(doc);
        }
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetAllAsync()
        {
            var docs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(docs);
        }
        public async Task<IEnumerable<DriverDocumentResponseDto>> GetByDriverIdAsync(int driverId)
        {
            var docs = await _repository.GetByDriverIdAsync(driverId);
            return _mapper.Map<IEnumerable<DriverDocumentResponseDto>>(docs);
        }

        public async Task<DriverDocumentResponseDto> CreateAsync(CreateDriverDocumentRequestDto dto)
        {
            var entity = _mapper.Map<DriverDocument>(dto);
            entity.UploadDate = DateTime.UtcNow;
            entity.VerificationStatus = CargoApi.Domain.Enums.UserEnums.VerificationStatus.Pendiente;
            var created = await _repository.AddAsync(entity);
            return _mapper.Map<DriverDocumentResponseDto>(created);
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

        public async Task SoftDeleteAsync(int id, string reason)
        {
            var success = await _repository.SoftDeleteAsync(id, reason);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID {id} no encontrado");
        }
    }
}

