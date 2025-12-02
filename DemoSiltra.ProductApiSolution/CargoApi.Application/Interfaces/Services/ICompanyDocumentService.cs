using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;


namespace CargoApi.Application.Interfaces.Services
{
    public interface ICompanyDocumentService
    {
        // Operaciones CRUD para documentos de la empresa
        Task<CompanyDocumentResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<CompanyDocumentResponseDto>> GetAllAsync();
        Task<IEnumerable<CompanyDocumentResponseDto>> GetByCompanyIdAsync(int companyId);
        Task<CompanyDocumentResponseDto> CreateAsync(CreateCompanyDocumentRequestDto dto);
        Task UpdateAsync(int id, UpdateCompanyDocumentRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
        Task UpdateVerificationStatusAsync(int id, UpdateCompanyDocumentVerificationStatusRequestDto dto);
        Task UpdateDocumentStatusAsync(int id, UpdateCompanyDocumentStatusRequestDto dto);
        Task UpdateExpiredDocumentsAsync();
        Task<IEnumerable<CompanyDocumentResponseDto>> GetExpiredDocumentsAsync();
        Task<IEnumerable<CompanyDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<CompanyDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status);
        Task UpdateFilePathAsync(int id, UpdateCompanyDocumentFilePathRequestDto dto);
        Task<bool> VerifyCompanyDocumentsAndUpdateStatusAsync(int companyId);
        Task<CompanyVerificationStatusDto> GetCompanyVerificationStatusAsync(int companyId);
        
    }
}