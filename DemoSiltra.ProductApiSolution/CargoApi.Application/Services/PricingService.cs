using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using Microsoft.Extensions.Logging;
using static CargoApi.Domain.Enums.GeneralEnums;

namespace CargoApi.Application.Services
{
    public class PricingService : IPricingService
    {
        private readonly ILogger<PricingService> _logger;

        // Configurar precios desde la base de datos o archivo de configuracion
        private readonly PricingConfiguration _config;

        public PricingService(ILogger<PricingService> logger)
        {
            _logger = logger;
            _config = new PricingConfiguration();
        }

        public async Task<decimal> CalculatePackagePriceAsync(PackageLoad package)
        {
            _logger.LogDebug("Calculando precio para el paquete {PackageCode}", package.PackageCode);

            var calculation = GetDetailedCalculation(package);
            return calculation.TotalPrice;
        }

        public async Task<PackageLoad> ApplyPricingToPackageAsync(PackageLoad package)
        {
            var price = await CalculatePackagePriceAsync(package);
            package.TotalPrice = price;
            
            // Calcular precio por km para referencia
            var distance = package.Distance ?? package.DistanceFinal ?? 0;
            if (distance > 0)
            {
                package.PricePerKm = price / distance;
            }

            _logger.LogInformation("Precio calculado para paquete {PackageCode}: {TotalPrice}", 
                package.PackageCode, package.TotalPrice);

            return package;
        }

        public PricingCalcutationResult GetDetailedCalculation(PackageLoad package)
        {
            var result = new PricingCalcutationResult();

            // 1. Costo base
            result.BasePrice = _config.BasePrice;

            // 2. Costo por distancia
            result.DistanceCost = CalculateDistanceCost(package);

            // 3. Costo por peso
            result.WeightCost = CalculateWeightCost(package);

            // 4. Costo por volumen
            result.VolumeCost = CalculateVolumeCost(package);

            // 5. Costos por características especiales
            result.SpecialCharacteristicsCost = CalculateSpecialCharacteristicsCost(package);

            // 6. Recargo por prioridad
            result.PrioritySurcharge = CalculatePrioritySurcharge(package);

            // Calcular total
            result.TotalPrice = result.BasePrice + 
                              result.DistanceCost + 
                              result.WeightCost + 
                              result.VolumeCost + 
                              result.SpecialCharacteristicsCost + 
                              result.PrioritySurcharge;

            result.CalculationDetails = GenerateCalculationDetails(result, package);

            return result;
        }

        private decimal CalculateDistanceCost(PackageLoad package)
        {
            var distance = package.Distance ?? package.DistanceFinal ?? 0;
            if (distance <= 0) return 0;

            var cost = distance * _config.PricePerKm;
            
            // Aplicar descuento para distancias largas
            if (distance > _config.LongDistanceThreshold)
            {
                cost *= (1 - _config.LongDistanceDiscount);
            }

            return cost;
        }

        private decimal CalculateWeightCost(PackageLoad package)
        {
            var weight = package.CargoWeight ?? 0;
            if (weight <= 0) return 0;

            if (weight <= _config.WeightBaseLimit)
            {
                return _config.WeightBasePrice;
            }
            else
            {
                var extraWeight = weight - _config.WeightBaseLimit;
                return _config.WeightBasePrice + (extraWeight * _config.PricePerExtraKg);
            }
        }

        private decimal CalculateVolumeCost(PackageLoad package)
        {
            decimal volume = 0;
            
            if (package.CargoHeight.HasValue && package.CargoWidth.HasValue && package.CargoLength.HasValue)
            {
                volume = package.CargoHeight.Value * package.CargoWidth.Value * package.CargoLength.Value;
            }
            else if (package.CargoVolume.HasValue)
            {
                volume = package.CargoVolume.Value;
            }

            if (volume <= 0) return 0;

            if (volume <= _config.VolumeBaseLimit)
            {
                return _config.VolumeBasePrice;
            }
            else
            {
                var extraVolume = volume - _config.VolumeBaseLimit;
                return _config.VolumeBasePrice + (extraVolume * _config.PricePerExtraVolume);
            }
        }

        private decimal CalculateSpecialCharacteristicsCost(PackageLoad package)
        {
            decimal surcharge = 0;
            
            //TODO: Implementar caracteristicas especiales en PackageLoad
            if (package.IsFragile)
                surcharge += _config.FragileSurcharge;
            
            if (package.IsPerishable)
                surcharge += _config.PerishableSurcharge;
            
            if (package.IsDangerous)
                surcharge += _config.DangerousSurcharge;
            
            if (package.RequiresCooling)
                surcharge += _config.CoolingSurcharge;
            
            if (package.IshighValue)
                surcharge += _config.HighValueSurcharge; 

            return surcharge;
        }

        private decimal CalculatePrioritySurcharge(PackageLoad package)
        {
            return package.Priority switch
            {
                PriorityType.Baja => 0,
                PriorityType.Media => _config.MediumPrioritySurcharge,
                PriorityType.Alta => _config.HighPrioritySurcharge,
                PriorityType.Urgente => _config.UrgentPrioritySurcharge,
                _ => 0
            };
        }

        private string GenerateCalculationDetails(PricingCalcutationResult result, PackageLoad package)
        {
            return $"Cálculo detallado para {package.PackageCode}:\n" +
                   $" - Precio base: ${result.BasePrice}\n" +
                   $" - Distancia: ${result.DistanceCost}\n" +
                   $" - Peso: ${result.WeightCost}\n" +
                   $" - Volumen: ${result.VolumeCost}\n" +
                   $" - Características especiales: ${result.SpecialCharacteristicsCost}\n" +
                   $" - Prioridad: ${result.PrioritySurcharge}\n" +
                   $"TOTAL: ${result.TotalPrice}";
        }
    }

    // Configuración de precios (puede ser inyectada desde appsettings.json)
    public class PricingConfiguration
    {
        public decimal BasePrice { get; set; } = 10.00m;
        public decimal PricePerKm { get; set; } = 0.50m;
        public decimal LongDistanceThreshold { get; set; } = 100; // km
        public decimal LongDistanceDiscount { get; set; } = 0.10m; // 10%

        public decimal WeightBaseLimit { get; set; } = 10; // kg
        public decimal WeightBasePrice { get; set; } = 5.00m;
        public decimal PricePerExtraKg { get; set; } = 0.75m;

        public decimal VolumeBaseLimit { get; set; } = 0.5m; // m³
        public decimal VolumeBasePrice { get; set; } = 3.00m;
        public decimal PricePerExtraVolume { get; set; } = 2.00m;

        // Sobreprecios por características especiales
        public decimal FragileSurcharge { get; set; } = 8.00m;
        public decimal PerishableSurcharge { get; set; } = 12.00m;
        public decimal DangerousSurcharge { get; set; } = 25.00m;
        public decimal CoolingSurcharge { get; set; } = 15.00m;
        public decimal HighValueSurcharge { get; set; } = 20.00m;

        // Recargos por prioridad
        public decimal MediumPrioritySurcharge { get; set; } = 5.00m;
        public decimal HighPrioritySurcharge { get; set; } = 15.00m;
        public decimal UrgentPrioritySurcharge { get; set; } = 30.00m;
    }
    
}