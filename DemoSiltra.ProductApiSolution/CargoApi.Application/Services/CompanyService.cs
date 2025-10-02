using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IUserRepository userRepository, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<CompanyResponseDto> GetCompanyByIdAsync(int id)
        {
            var company = await _companyRepository.GetWithUserDetailsAsync(id);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con ID {id} no encontrado");

            return _mapper.Map<CompanyResponseDto>(company);
        }

        public async Task<CompanyResponseDto> GetCompanyByUserIdAsync(int userId)
        {
            var company = await _companyRepository.GetByUserIdAsync(userId);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con UserId {userId} no encontrado");

            company = await _companyRepository.GetWithUserDetailsAsync(company.Id);
            return _mapper.Map<CompanyResponseDto>(company);
        }

        public async Task<CompanyResponseDto> GetCompanyByNitIdAsync(string nitId)
        {
            var company = await _companyRepository.GetByNitIdAsync(nitId);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con NIT {nitId} no encontrado");

            company = await _companyRepository.GetWithUserDetailsAsync(company.Id);
            return _mapper.Map<CompanyResponseDto>(company);
        }

        public async Task<IEnumerable<CompanyResponseDto>> GetAllCompaniesAsync()
        {
            var companies = await _companyRepository.GetAllWithUserDetailsAsync();
            return _mapper.Map<IEnumerable<CompanyResponseDto>>(companies);
        }

        public async Task<IEnumerable<CompanyResponseDto>> GetCompaniesByStatusAsync(VerificationStatus status)
        {
            var companies = await _companyRepository.GetByVerificationStatusAsync(status);
            
            var companiesWithDetails = new List<DataCompany>();
            foreach (var company in companies)
            {
                var companyWithDetails = await _companyRepository.GetWithUserDetailsAsync(company.Id);
                companiesWithDetails.Add(companyWithDetails);
            }

            return _mapper.Map<IEnumerable<CompanyResponseDto>>(companiesWithDetails);
        }

        public async Task<CompanyResponseDto> CreateCompanyAsync(CreateCompanyRequestDto companyDto)
        {
            var user = await _userRepository.GetByIdAsync(companyDto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {companyDto.UserId} no encontrado");

            var existingCompany = await _companyRepository.GetByUserIdAsync(companyDto.UserId);
            if (existingCompany != null)
                throw new InvalidOperationException("Ya existe una empresa para este usuario");

            // Verificar si el NIT ya existe
            if (!string.IsNullOrEmpty(companyDto.NitId))
            {
                var companyWithSameNit = await _companyRepository.GetByNitIdAsync(companyDto.NitId);
                if (companyWithSameNit != null)
                    throw new InvalidOperationException("Ya existe una empresa con este NIT");
            }

            var company = _mapper.Map<DataCompany>(companyDto);
            company.VerificationStatus = VerificationStatus.Pendiente;
            company.IsActive = false;
            company.TermsAcceptedDate = DateTime.UtcNow;

            var createdCompany = await _companyRepository.AddAsync(company);
            createdCompany = await _companyRepository.GetWithUserDetailsAsync(createdCompany.Id);
            return _mapper.Map<CompanyResponseDto>(createdCompany);
        }

        public async Task UpdateCompanyAsync(int id, UpdateCompanyRequestDto companyDto)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con ID {id} no encontrado");

            _mapper.Map(companyDto, company);
            await _companyRepository.UpdateAsync(company);
        }

        public async Task DeleteCompanyAsync(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con ID {id} no encontrado");

            var result = await _companyRepository.DeleteAsync(company);
            if (!result)
                throw new InvalidOperationException("No se pudo eliminar la empresa");
        }

         /*
        public async Task UpdateVerificationStatusAsync(int id, VerificationStatus status, string rejectionReason)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null)
                throw new KeyNotFoundException($"Empresa con ID {id} no encontrado");

            company.VerificationStatus = status;

            if (status == VerificationStatus.Aprobado)
            {
                company.IsActive = true;
            }
            else if (status == VerificationStatus.Rechazado && !string.IsNullOrEmpty(rejectionReason))
            {
                // Puedes agregar un campo para razón de rechazo si es necesario
                company.rejectionReason = rejectionReason;
            }

            await _companyRepository.UpdateAsync(company);
        }    */
    }
}