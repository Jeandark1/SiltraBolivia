using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IPricingService
    {
        Task<decimal> CalculatePackagePriceAsync(PackageLoad package);
        Task<PackageLoad> ApplyPricingToPackageAsync(PackageLoad package);
        PricingCalcutationResult GetDetailedCalculation(PackageLoad package);
    }

    public class PricingCalcutationResult
    {
        public decimal BasePrice { get; set; }
        public decimal DistanceCost { get; set; }
        public decimal WeightCost { get; set; }
        public decimal VolumeCost { get; set; }
        public decimal SpecialCharacteristicsCost { get; set; }
        public decimal PrioritySurcharge { get; set; }
        public decimal TotalPrice { get; set; }
        public string CalculationDetails { get; set; }
    }
}