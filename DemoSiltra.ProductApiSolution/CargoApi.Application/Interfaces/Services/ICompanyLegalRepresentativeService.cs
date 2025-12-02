
using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.VehicleEnums;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Services
{
    public interface ICompanyLegalRepresentativeService
    {
        Task<CompanyLegalRepresentativeResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetAllAsync();
        Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetByCompanyIdAsync(int companyId);
        Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetActiveByCompanyIdAsync(int companyId);
        Task<CompanyLegalRepresentativeResponseDto> GetPrimaryByCompanyIdAsync(int companyId);
        Task<CompanyLegalRepresentativeResponseDto> CreateAsync(CreateCompanyLegalRepresentativeRequestDto dto);
        Task<CompanyLegalRepresentativeResponseDto> UpdateAsync(int id, UpdateCompanyLegalRepresentativeRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);

    }
}