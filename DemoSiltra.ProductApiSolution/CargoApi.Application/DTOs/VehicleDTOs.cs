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
        [Required] public int DriverId { get; set; }

        [Required] public required string VehicleType { get; set; }

        [Required] public required string Brand { get; set; }
        [Required] public required string Model { get; set; }

        [Required] public int Year { get; set; }

        [Required] public required string Color { get; set; }

        [Required] public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public OperationalStatus OperationalStatus { get; set; }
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
        public OwnerType OwnerType { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateVehicleRequestDto
    {
        public string? VehicleType { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public string? Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public required OperationalStatus OperationalStatus { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public DateTime? EstimatedAvailabilityTime { get; set; }
        public string? CurrentRoute { get; set; }
        public string? ScheduledDestination { get; set; }
        public decimal? RentalRatePerHour { get; set; }
        public decimal? RentalRatePerKm { get; set; }
        public bool? IsAvailableForRental { get; set; }
        public string? MaintenanceNotes { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public OwnerType OwnerType { get; set; }
        public string? DriverAssingnment { get; set; }
    }

    public class UpdateOperationalStatusVehicleRequestDto
    {
        [Required] public OperationalStatus OperationalStatus { get; set; }
    }

    public class VehicleResponseDto
    {
        public int Id { get; set; }
        public int DriverId { get; set; }
        public required string DriverName { get; set; }
        public VehicleType VehicleType { get; set; }
        public required string Brand { get; set; }
        public required string Model { get; set; }
        public int Year { get; set; }
        public required string Color { get; set; }
        public string? LicensePlate { get; set; }
        public string? ChassisNumber { get; set; }
        public int? PassengerCapacity { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
        public OperationalStatus OperationalStatus { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public DateTime? EstimatedAvailabilityTime { get; set; }
        public required string CurrentRoute { get; set; }
        public required string ScheduledDestination { get; set; }
        public decimal? RentalRatePerHour { get; set; }
        public decimal? RentalRatePerKm { get; set; }
        public bool IsAvailableForRental { get; set; }
        public string? MaintenanceNotes { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
        public string? DriverAssingnment { get; set; }
    }

    // DTO para la verificacion del vehiculo
    public class VehicleVerificationStatusDto
    {
        public int VehicleId { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool IsFullyVerified { get; set; }
        public int TotalRequiredDocuments { get; set; }
        public int ApprovedDocuments { get; set; }
        public int ExpiredDocuments { get; set; }
        public int TotalDocuments { get; set; }
        public List<string> MissingDocuments { get; set; } = new();
        public string VerificationMessage { get; set; } = string.Empty;
        public DateTime LastVerificationCheck { get; set; } = DateTime.UtcNow;
    }
    public class VerifyVehicleDocumentsRequestDto
    {
        public bool ForceVerification { get; set; }
    }
}