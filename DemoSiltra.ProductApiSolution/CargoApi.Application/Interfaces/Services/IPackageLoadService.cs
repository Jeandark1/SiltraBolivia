using CargoApi.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IPackageLoadService
    {
        Task<PackageLoadResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<PackageLoadListItemDto>> GetAllAsync(PackageLoadFilterDto filter);
        Task<PackageLoadDetailResponseDto> CreateAsync(CreatePackageLoadRequestDto dto);
        Task UpdateAsync(int id, UpdatePackageLoadRequestDto dto);
        Task DeleteAsync(int id);
        Task SoftDeleteAsync(int id);
        Task UpdateStatusAsync(int packageId, UpdatePackageStatusRequestDto dto);
        Task MarkAsPaidAsync(int packageId, MarkPackageAsPaidRequestDto dto);
        Task UpdateLocationAsync(int packageId, UpdatePackageLocationRequestDto dto);
        Task<PackageLoadDetailResponseDto> RecalculatePriceAsync(int packageId);
        Task<PricingCalcutationResult> GetPricingDetailsAsync(int packageId);
    }
}