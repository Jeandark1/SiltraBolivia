using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CargoApi.Application.DTOs;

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
    }
}