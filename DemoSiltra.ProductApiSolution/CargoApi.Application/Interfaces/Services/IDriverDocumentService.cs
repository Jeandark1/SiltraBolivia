using CargoApi.Application.DTOs;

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
        Task SoftDeleteAsync(int id, string reason);
    }
}