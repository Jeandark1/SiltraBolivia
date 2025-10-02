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
    public class CompanyLegalRepresentativeService : ICompanyLegalRepresentativeService
    {
        private readonly ICompanyLegalRepresentativeRepository _repository;
        private readonly IMapper _mapper;

        public CompanyLegalRepresentativeService(ICompanyLegalRepresentativeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Obtener representante legal por su ID
        public async Task<CompanyLegalRepresentativeResponseDto> GetByIdAsync(int id)
        {
            var representative = await _repository.GetByIdAsync(id);
            if (representative == null)
                throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");

            return _mapper.Map<CompanyLegalRepresentativeResponseDto>(representative);
        }

        // Obtener todos los representates legales registrados
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetAllAsync()
        {
            var representatives = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
        }

        // Obtener representante legal por medio del id de una empresa
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetByCompanyIdAsync(int companyId)
        {
            var representatives = await _repository.GetByCompanyIdAsync(companyId);
            return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
        }

        // Obtener representantes legales activos por medio del id de una empresa
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetActiveByCompanyIdAsync(int companyId)
        {
            var representatives = await _repository.GetActiveRepresentativesAsync(companyId);
            return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
        }

        // Crear un nuevo representante legal de una empresa
        public async Task<CompanyLegalRepresentativeResponseDto> CreateAsync(CreateCompanyLegalRepresentativeRequestDto dto)
        {
            // Validar que el número de identificación sea único
            if (await _repository.IdentityNumberExistsAsync(dto.IdentityNumber))
                throw new ArgumentException("El número de identificación ya está en uso.");

            // Si es el representante principal, desmarcar otros representantes principales
            if (dto.IsPrimary)
            {
                var currentPrimary = await _repository.GetPrimaryRepresentativeAsync(dto.CompanyId);
                if (currentPrimary != null)
                {
                    currentPrimary.IsPrimary = false;
                    await _repository.UpdateAsync(currentPrimary);
                }
            }

            var representative = _mapper.Map<CompanyLegalRepresentative>(dto);
            var createdRepresentative = await _repository.AddAsync(representative);
            return _mapper.Map<CompanyLegalRepresentativeResponseDto>(createdRepresentative);
        }

        // Actualizar representante legal 
        public async Task<CompanyLegalRepresentativeResponseDto> UpdateAsync(int id, UpdateCompanyLegalRepresentativeRequestDto dto)
        {
            var representative = await _repository.GetByIdAsync(id);
            if (representative == null)
                throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");

            // Validar que el número de identificación sea único (excluyendo el actual)
            if (!string.IsNullOrEmpty(dto.IdentityNumber) &&
                await _repository.IdentityNumberExistsAsync(dto.IdentityNumber, id))
                throw new ArgumentException("El número de identificación ya está en uso.");

            // Si se está marcando como principal, desmarcar otros representantes principales
            if (dto.IsPrimary.HasValue && dto.IsPrimary.Value)
            {
                var currentPrimary = await _repository.GetPrimaryRepresentativeAsync(representative.CompanyId);
                if (currentPrimary != null && currentPrimary.Id != id)
                {
                    currentPrimary.IsPrimary = false;
                    await _repository.UpdateAsync(currentPrimary);
                }
            }
            
            representative.UpdatedAt = DateTime.UtcNow;
            representative.UserModification = "system";
            representative.Status = "MODIFICADO POR USUARIO";

            _mapper.Map(dto, representative);
            await _repository.UpdateAsync(representative);
            return _mapper.Map<CompanyLegalRepresentativeResponseDto>(representative);
        }

        // Eliminar un repesentante de una empresa por su id
        public async Task DeleteAsync(int id)
        {
            var representative = await _repository.GetByIdAsync(id);
            if (representative == null)
                throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");

            await _repository.DeleteAsync(representative);
        }

        // Eliminar logicamente el Documento de la empresa
        public async Task SoftDeleteAsync(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
                throw new KeyNotFoundException($"Representante con ID {id} no encontrado");
            
            document.DateDeletionAt = DateTime.UtcNow;
            document.UserDeletion = "system";
            document.IsActive = false;
            document.Status = "DOCUMENTO ELIMINADO LOGICAMENTE";

            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Documento con ID: {id} no encontrado");
        }
        
        // Obtener representante legal principal por medio del id de una empresa
        public async Task<CompanyLegalRepresentativeResponseDto> GetPrimaryByCompanyIdAsync(int companyId)
        {
            var primary = await _repository.GetPrimaryRepresentativeAsync(companyId);
            if (primary == null)
                throw new KeyNotFoundException($"No se encontró un representante principal para la compañía con ID {companyId}.");

            return _mapper.Map<CompanyLegalRepresentativeResponseDto>(primary);
        }
    }
}