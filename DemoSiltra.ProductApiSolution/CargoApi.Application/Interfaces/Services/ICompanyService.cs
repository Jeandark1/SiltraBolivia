
using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.UserEnums;
namespace CargoApi.Application.Interfaces.Services;

public interface ICompanyService
{

        // obtener empresa por id, userId, nitId
        Task<CompanyResponseDto> GetCompanyByIdAsync(int id);
        Task<CompanyResponseDto> GetCompanyByUserIdAsync(int userId);
        Task<CompanyResponseDto> GetCompanyByNitIdAsync(string nitId);

        // obtener todas las empresas
        Task<IEnumerable<CompanyResponseDto>> GetAllCompaniesAsync();

        // obtener empresas por estado
        Task<IEnumerable<CompanyResponseDto>> GetCompaniesByStatusAsync(VerificationStatus status);

        // operaciones CRUD
        Task<CompanyResponseDto> CreateCompanyAsync(CreateCompanyRequestDto companyDto);
        Task UpdateCompanyAsync(int id, UpdateCompanyRequestDto companyDto);
        Task DeleteCompanyAsync(int id);
        
        // eliminar logica de una empresa
        Task SoftDeleteCompanyAsync(int id);

        // Task UpdateVerificationStatusAsync(int id, VerificationStatus status, string rejectionReason = null);


}
