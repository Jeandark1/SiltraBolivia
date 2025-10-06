using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IDriverDocumentService
    {
        Task<DriverDocumentResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<DriverDocumentResponseDto>> GetAllAsync();
        Task<IEnumerable<DriverDocumentResponseDto>> GetByDriverIdAsync(int driverId);
        Task<DriverDocumentResponseDto> CreateAsync(CreateDriverDocumentRequestDto dto);
        Task UpdateAsync(int id, UpdateDriverDocumentRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
        Task UpdateVerificationStatusAsync(int id, UpdateDriverDocumentVerificationStatusRequestDto dto);
        Task UpdateDocumentStatusAsync(int id, UpdateDriverDocumentStatusRequestDto dto);
        Task UpdateExpiredDocumentsAsync();
        Task<IEnumerable<DriverDocumentResponseDto>> GetExpiredDocumentsAsync();
        Task<IEnumerable<DriverDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<DriverDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status);
        Task UpdateFilePathAsync(int id, UpdateDriverDocumentFilePathRequestDto dto);
        Task<bool> VerifyDriverDocumentsAndUpdateStatusAsync(int driverId);
        Task<DriverVerificationStatusDto> GetDriverVerificationStatusAsync(int driverId);
    }
}