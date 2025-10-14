using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.GeneralEnums;
using static CargoApi.Domain.Enums.CargoEnums;

namespace CargoApi.Application.DTOs
{
    // =============================
    // CARGO LOAD DTOs
    // =============================

    // DTO para la creacion de una carga vinculado a un vehiculo
    public class CreateCargoLoadRequestDto
    {
        [Required] public required int VehicleId { get; set; }
        [Required] public required int DriverId { get; set; }
        public int? SharingGroupId { get; set; }
        public bool IsShared { get; set; } = false;
        [Required] public required string CargoType { get; set; }
        [Required] public required string LoadCode { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }
        [Required] public required ServiceType ServiceType { get; set; }
        public int? MaxSharingVehicles { get; set; }

        // Propiedades de capacidad 
        [Required] public required decimal MaxWeightCapacity { get; set; }
        [Required] public required decimal MaxVolumeCapacity { get; set; }
        [Required] public required decimal MaxHeightCapacity { get; set; }
        [Required] public required decimal MaxWidthCapacity { get; set; }
        [Required] public required decimal MaxLengthCapacity { get; set; }
        
        // Propiedades de estado inicial
        public decimal CurrentWeight { get; set; } = 0;
        public decimal CurrentVolume { get; set; } = 0;
        
        // Propiedades de fechas y estado
        public DateTime DeliveryDate { get; set; }
        public StatusCargo Status_Cargo { get; set; } = StatusCargo.Iniciado;
        public DateTime? ReservationDate { get; set; }
        public DateTime? PickupDatetime { get; set; }
        public int? EstimatedDuration { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // DTO para actualizar un carga existente
    public class UpdateCargoLoadRequestDto
    {
        public int? VehicleId { get; set; }
        public int? DriverId { get; set; }
        public int? SharingGroupId { get; set; }
        public bool? IsShared { get; set; }
        public string? CargoType { get; set; }
        public string? LoadCode { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }
        public ServiceType? ServiceType { get; set; }
        public int? MaxSharingVehicles { get; set; }

        // Propiedades de capacidad para actualización
        public decimal? MaxWeightCapacity { get; set; }
        public decimal? MaxVolumeCapacity { get; set; }
        public decimal? MaxHeightCapacity { get; set; }
        public decimal? MaxWidthCapacity { get; set; }
        public decimal? MaxLengthCapacity { get; set; }

        // Propiedades de estado actual
        public decimal? CurrentWeight { get; set; }
        public decimal? CurrentVolume { get; set; }

        public DateTime? DeliveryDate { get; set; }
        public StatusCargo? Status_Cargo { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? PickupDatetime { get; set; }
        public int? EstimatedDuration { get; set; }
        public string? CancellationReason { get; set; }
        public int? CancelledById { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
    }
    
    // DTO para cancelar un carga
    public class CancelCargoLoadRequestDto
    {
        [Required] public required string CancellationReason { get; set; }
        [Required] public int CancelledById { get; set; }
    }

    //DTO para completar una carga
    public class CompleteCargoLoadRequestDto
    {
        [Required] public int CompleteById { get; set; }
    }

    // DTO para confirmar una carga
    public class ConfirmCargoLoadRequestDto
    {
        [Required] public int ConfirmedById { get; set; }
    }

    // DTO para actualizar métricas de carga
    public class UpdateCargoMetricsRequestDto
    {
        [Required] public decimal CurrentWeight { get; set; }
        [Required] public decimal CurrentVolume { get; set; }
    }

    //DTO basico de respuesta
    public class CargoLoadResponseDto
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public int DriverId { get; set; }
        public int? SharingGroupId { get; set; }
        public bool IsShared { get; set; }
        public string? CargoType { get; set; }
        public string? LoadCode { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }
        public string? ServiceType { get; set; }
        public int? MaxSharingVehicles { get; set; }

        // Propiedades de capacidad
        public decimal MaxWeightCapacity { get; set; }
        public decimal MaxVolumeCapacity { get; set; }
        public decimal MaxHeightCapacity { get; set; }
        public decimal MaxWidthCapacity { get; set; }
        public decimal MaxLengthCapacity { get; set; }

        // Propiedades de estado actual
        public decimal CurrentWeight { get; set; }
        public decimal CurrentVolume { get; set; }

        // Propiedades calculadas
        public decimal AvailableWeight => MaxWeightCapacity - CurrentWeight;
        public decimal AvailableVolume => MaxVolumeCapacity - CurrentVolume;

        public DateTime DeliveryDate { get; set; }
        public string? Status_Cargo { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? PickupDatetime { get; set; }
        public int? EstimatedDuration { get; set; }
        public string? CancellationReason { get; set; }
        public int? CancelledById { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public VehicleInformationDto? Vehicle { get; set; }
        public DriverInfoDto? Driver { get; set; }
        public UserInformationDto? CancelledBy { get; set; }
    }

    // DTO detallado con todas las relaciones 
    public class CargoLoadDetailResponseDto : CargoLoadResponseDto
    {
        public CargoSharingGroupDto? SharingGroup { get; set; }
        public ConversationDto? Conversation { get; set; }
        public ICollection<PackageLoadDto>? PackageLoads { get; set; }
        public ICollection<GpsTrackingDto>? GpsTrackings { get; set; }
        public ICollection<RouteOptimizationDto>? RouteOptimizations { get; set; }
    }

    // DTO para listados (solo información esencial)
    public class CargoLoadListItemDto
    {
        public int Id { get; set; }
        public string? LoadCode { get; set; }
        public string? CargoType { get; set; }
        public string? Status_Cargo { get; set; }
        public DateTime DeliveryDate { get; set; }
        public DateTime? PickupDatetime { get; set; }
        public decimal? TotalPrice { get; set; }
        public string? VehicleLicensePlate { get; set; }
        public string? DriverName { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO para estadisticas de cargas
    public class CargoLoadStatsDto
    {
        public int TotalLoads { get; set; }
        public int ActiveLoads { get; set; }
        public int CompletedLoads { get; set; }
        public int CancelledLoads { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AveragePricePerLoad { get; set; }
    }
    
    // DTO para filtro y paginacion
    public class CargoLoadFilterDto
    {
        public int? DriverId { get; set; }
        public int? VehicleId { get; set; }
        public StatusCargo? Status { get; set; }
        public ServiceType? ServiceType { get; set; }
        public string? CargoType { get; set; }
        public DateTime? DeliveryDateFrom { get; set; }
        public DateTime? DeliveryDateTo { get; set; }
        public DateTime? PickupDateFrom { get; set; }
        public DateTime? PickupDateTo { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsShared { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "DeliveryDate";
        public bool SortDescending { get; set; } = false;
    }

    // =============================
    // VEHICLE DTOs
    // =============================
    // DTO para vehicle
    public class VehicleInformationDto
    {
        public int Id { get; set; }
        public string? LicensePlate { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? VehicleType { get; set; }
        public decimal? CargoCapacity { get; set; }
        public decimal? CargoVolume { get; set; }
    }
    // =============================
    // DRIVER DTOs
    // =============================
    // DTO para driver
    public class DriverInformationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? LicenseNumber { get; set; }
        public string? LicenseCategory { get; set; }
        public bool IsActive { get; set; }
    }
    // =============================
    // USER DTOs
    // =============================
    // DTO para user
    public class UserInformationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
    // =============================
    // RELATIONAL DTOs
    // =============================

    // DTOs para relaciones
    public class CargoSharingGroupDto
    {
        public int Id { get; set; }
        public string? GroupCode { get; set; }
        public string? Description { get; set; }
        // Otras propiedades relevantes
    }

    // DTO para conversaciones vinculadas a la carga
    public class ConversationDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        // Otras propiedades relevantes
    }

    // DTO para paquetes vinculados a la carga
    public class PackageLoadDto
    {
        public int Id { get; set; }
        public string? PackageCode { get; set; }
        public string? Description { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        // Otras propiedades relevantes
    }

    // DTO para seguimiento GPS
    public class GpsTrackingDto
    {
        public int Id { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime Timestamp { get; set; }
        // Otras propiedades relevantes
    }

    // DTO para optimizacion de rutas
    public class RouteOptimizationDto
    {
        public int Id { get; set; }
        public string? RouteDescription { get; set; }
        public decimal EstimatedDistance { get; set; }
        public int EstimatedTime { get; set; }
    }
}