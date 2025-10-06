using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IVehicleDocumentService
    {
        Task<VehicleDocumentResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<VehicleDocumentResponseDto>> GetAllAsync();
        Task<IEnumerable<VehicleDocumentResponseDto>> GetByVehicleIdAsync(int vehicleId);
        Task<VehicleDocumentResponseDto> CreateAsync(CreateVehicleDocumentRequestDto dto);
        Task UpdateAsync(int id, UpdateVehicleDocumentRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
        Task UpdateVerificationStatusAsync(int id, UpdateVehicleDocumentVerificationStatusRequestDto dto);
        Task UpdateDocumentStatusAsync(int id, UpdateVehicleDocumentStatusRequestDto dto);
        Task UpdateExpiredDocumentsAsync();
        Task<IEnumerable<VehicleDocumentResponseDto>> GetExpiredDocumentsAsync();
        Task<IEnumerable<VehicleDocumentResponseDto>> GetByVerificationStatusAsync(VerificationStatus status);
        Task<IEnumerable<VehicleDocumentResponseDto>> GetByDocumentStatusAsync(DocumentStatus status);
        Task UpdateFilePathAsync(int id, UpdateVehicleDocumentFilePathRequestDto dto);
        Task<bool> VerifyVehicleDocumentsAndUpdateStatusAsync(int vehicleId);
        Task<VehicleVerificationStatusDto> GetVehicleVerificationStatusAsync(int vehicleId);
        
    }
}