using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.VehicleEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.DTOs
{
    public class CreateVehicleRequestDto
    {
        [Required]
        public int DriverId { get; set; }

        [Required]
        public string VehicleType { get; set; }

        [Required]
        public string Brand { get; set; }
        [Required]
        public string Model { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public string Color { get; set; }

        [Required]
        public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public string OperationalStatus { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public DateTime? EstimatedAvailabilityTime { get; set; }
        public string? CurrentRoute { get; set; }
        public string? ScheduledDestination { get; set; }
        public decimal? RentalRatePerHour { get; set; }
        public decimal? RentalRatePerKm { get; set; }
        public bool IsAvailableForRental { get; set; } 
        public string? MaintenanceNotes { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public string OwnerType { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateVehicleRequestDto
    {
        public string VehicleType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int? Year { get; set; }
        public string Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public string OperationalStatus { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public DateTime? EstimatedAvailabilityTime { get; set; }
        public string CurrentRoute { get; set; }
        public string ScheduledDestination { get; set; }
        public decimal? RentalRatePerHour { get; set; }
        public decimal? RentalRatePerKm { get; set; }
        public bool? IsAvailableForRental { get; set; }
        public string? MaintenanceNotes { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public string OwnerType { get; set; }
        public string? DriverAssingnment { get; set; }
    }

    public class UpdateOperationalStatusVehicleRequestDto
    {
        [Required]
        public string OperationalStatus { get; set; }
    }

    public class VehicleResponseDto
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public string DriverName { get; set; }
        public string VehicleType { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public string OperationalStatus { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public DateTime? EstimatedAvailabilityTime { get; set; }
        public string CurrentRoute { get; set; }
        public string ScheduledDestination { get; set; }
        public decimal? RentalRatePerHour { get; set; }
        public decimal? RentalRatePerKm { get; set; }
        public bool IsAvailableForRental { get; set; }
        public string? MaintenanceNotes { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public string? DriverAssingnment { get; set; }
    }
}