using CargoApi.Application.DTOs;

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
        Task UpdateVerificationStatusAsync(int id, UpdateDocumentVerificationStatusRequestDto dto);
        Task UpdateExpiredDocumentsAsync();
        Task<IEnumerable<CompanyDocumentResponseDto>> GetExpiredDocumentsAsync();
    }
}