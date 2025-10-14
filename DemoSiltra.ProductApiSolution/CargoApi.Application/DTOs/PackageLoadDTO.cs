using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.GeneralEnums;
using static CargoApi.Domain.Enums.PackageEnums;

namespace CargoApi.Application.DTOs
{
    // =============================
    // PACKAGE LOAD DTOs
    // =============================

    // DTO para la creación de un paquete vinculado a una carga
    public class CreatePackageLoadRequestDto
    {
        [Required] public required int CargoLoadId { get; set; }
        [Required] public required int ClientId { get; set; }

        // VehicleId fue eliminado de la entidad
        //public int? VehicleId { get; set; }
        [Required] public required string PackageCode { get; set; }
        [Required] public required string OriginAddress { get; set; }
        [Required] public required decimal OriginLatitude { get; set; }
        [Required] public required decimal OriginLongitude { get; set; }
        public decimal? DestinationLatitudeSuggested { get; set; }
        public decimal? DestinationLongitudeSuggested { get; set; }
        public string? DestinationAddressSuggested { get; set; }
        public decimal? Distance { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }
        public int? SharingGroupId { get; set; }

        // Propiedades requeridas 
        [Required] public required string Title { get; set; }
        [Required] public required string ContentType { get; set; }
        [Required] public required string Pieces { get; set; }

        // Propiedades de caracteristicas del paquete 
        [Required] public required bool IsFragile { get; set; }
        [Required] public required bool IsPerishable { get; set; }
        [Required] public required bool IsDangerous { get; set; }
        [Required] public required bool RequiresCooling { get; set; }
        [Required] public required bool IshighValue { get; set; }

        // Propiedad Photo requerida
        [Required] public required string Photo { get; set; }
        [Required] public required string CargoDescription { get; set; }

        // Propiedades de dimensiones
        [Required] public required decimal CargoWeight { get; set; }
        [Required] public required decimal CargoVolume { get; set; }
        public decimal? CargoHeight { get; set; }
        public decimal? CargoWidth { get; set; }
        public decimal? CargoLength { get; set; }
        public decimal? CargoValue { get; set; }
        
        // Fechas adicionales
        public DateTime? PickupDate { get; set; }
        public DateTime? DateInit { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DateFinal { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }
        public string? SpecialInstructions { get; set; }
        public PriorityType Priority { get; set; } = PriorityType.Media;
        public PackStatusProcess PackStatusProcess { get; set; } = PackStatusProcess.Pendiente;
        public bool IsPaid { get; set; } = false;
    }

    // DTO para actualizar un paquete existente
    public class UpdatePackageLoadRequestDto
    {
        // VehicleId fue eliminado de la entidad
        //public int? VehicleId { get; set; }
        public decimal? DestinationLatitudeFinal { get; set; }
        public decimal? DestinationLongitudeFinal { get; set; }
        public string? DestinationAddress { get; set; }
        public decimal? DistanceFinal { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }

        // Propiedades que pueden ser actualizadas
        public string? Title { get; set; }
        public string? ContentType { get; set; }
        public string? Pieces { get; set; }
        public bool? IsFragile { get; set; }
        public bool? IsPerishable { get; set; }
        public bool? IsDangerous { get; set; }
        public bool? RequiresCooling { get; set; }
        public bool? IshighValue { get; set; }
        public string? Photo { get; set; }
        public string? CargoDescription { get; set; }
        public decimal? CargoWeight { get; set; }
        public decimal? CargoVolume { get; set; }
        public decimal? CargoHeight { get; set; }
        public decimal? CargoWidth { get; set; }
        public decimal? CargoLength { get; set; }
        public decimal? CargoValue { get; set; }


        public DateTime? PickupDate { get; set; }
        public DateTime? DateInit { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DateFinal { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }
        public string? SpecialInstructions { get; set; }
        public PackStatusProcess? PackStatusProcess { get; set; }
        public bool? IsPaid { get; set; }
        public PriorityType? Priority { get; set; }
    }

    // Vehicle fue eliminado de la entidad PackageLoad
    // DTO para asignar un vehículo a un paquete
    // public class AssignVehicleToPackageRequestDto
    // {
    //     [Required] public required int VehicleId { get; set; }
    //     [Required] public required int AssignedById { get; set; }
    // }

    // DTO para actualizar el estado del proceso del paquete
    public class UpdatePackageStatusRequestDto
    {
        [Required] public required PackStatusProcess PackStatusProcess { get; set; }
        [Required] public required int UpdatedById { get; set; }
        public string? StatusNotes { get; set; }
    }

    // DTO para marcar paquete como pagado
    public class MarkPackageAsPaidRequestDto
    {
        [Required] public required int MarkedById { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? ActualPaymentAmount { get; set; }
    }

    // DTO básico de respuesta
    public class PackageLoadResponseDto
    {
        public int Id { get; set; }
        public int CargoLoadId { get; set; }
        public int ClientId { get; set; }
        //public int? VehicleId { get; set; }
        public required string PackageCode { get; set; }
        public required string OriginAddress { get; set; }
        public decimal OriginLatitude { get; set; }
        public decimal OriginLongitude { get; set; }
        public decimal? DestinationLatitudeSuggested { get; set; }
        public decimal? DestinationLongitudeSuggested { get; set; }
        public string? DestinationAddressSuggested { get; set; }
        public decimal? DestinationLatitudeFinal { get; set; }
        public decimal? DestinationLongitudeFinal { get; set; }
        public string? DestinationAddress { get; set; }
        public decimal? Distance { get; set; }
        public decimal? DistanceFinal { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? PricePerKm { get; set; }
        public int? SharingGroupId { get; set; }
        // Nuevas propiedades añadidas
        public required string Title { get; set; }
        public required string ContentType { get; set; }
        public required string Pieces { get; set; }
        public bool IsFragile { get; set; }
        public bool IsPerishable { get; set; }
        public bool IsDangerous { get; set; }
        public bool RequiresCooling { get; set; }
        public bool IshighValue { get; set; }
        public required string Photo { get; set; }
        public required string CargoDescription { get; set; }
        public decimal? CargoWeight { get; set; }
        public decimal? CargoVolume { get; set; }
        public decimal? CargoHeight { get; set; }
        public decimal? CargoWidth { get; set; }
        public decimal? CargoLength { get; set; }
        public decimal? CargoValue { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? DateInit { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? DateFinal { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }
        public string? SpecialInstructions { get; set; }
        public string? Priority { get; set; }
        public string? PackStatusProcess { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public CargoLoadBasicDto? CargoLoad { get; set; }
        public ClientInformationDto? Client { get; set; }
        //public VehicleInformationDto? Vehicle { get; set; }
    }

    // DTO detallado con todas las relaciones
    public class PackageLoadDetailResponseDto : PackageLoadResponseDto
    {
        public CargoSharingGroupDto? SharingGroup { get; set; }
        public ICollection<TransactionBasicDto>? Transactions { get; set; }
        public ICollection<InvoiceBasicDto>? Invoices { get; set; }
    }

    // DTO para listados (solo información esencial)
    public class PackageLoadListItemDto
    {
        public int Id { get; set; }
        public string? PackageCode { get; set; }
        public string? CargoDescription { get; set; }
        public string? OriginAddress { get; set; }
        public string? DestinationAddress { get; set; }
        public string? PackStatusProcess { get; set; }
        public string? Priority { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public decimal? TotalPrice { get; set; }
        public bool IsPaid { get; set; }
        // Nuevas propiedades para listado
        public bool IsFragile { get; set; }
        public bool IsPerishable { get; set; }
        public bool IsDangerous { get; set; }
        public bool IshighValue { get; set; }
        public decimal? CargoWeight { get; set; }
        public decimal? CargoVolume { get; set; }
        //public string? VehicleLicensePlate { get; set; }
        public string? ClientName { get; set; }
        public string? CargoLoadCode { get; set; }
    }

    // DTO para tracking de paquetes
    public class PackageLoadTrackingDto
    {
        public int Id { get; set; }
        public string? PackageCode { get; set; }
        public string? PackStatusProcess { get; set; }
        public DateTime? PickupDate { get; set; }
        public DateTime? DateInit { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? EstimatedDeliveryTime { get; set; }
        public string? OriginAddress { get; set; }
        public string? DestinationAddress { get; set; }
        public decimal? DistanceFinal { get; set; }
        public decimal? DistanceTraveled { get; set; }
        public string? CurrentLocation { get; set; }
        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        // Nuevas propiedades para tracking
        public string? Title { get; set; }
        public bool IsFragile { get; set; }
        public bool IsDangerous { get; set; }
        public string? SpecialInstructions { get; set; }
        public string? CargoLoadCode { get; set; }
    }

    // DTO para estadísticas de paquetes
    public class PackageLoadStatsDto
    {
        public int TotalPackages { get; set; }
        public int DeliveredPackages { get; set; }
        public int InTransitPackages { get; set; }
        public int PendingPackages { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AveragePackageValue { get; set; }
        public int HighPriorityPackages { get; set; }
        public int PaidPackages { get; set; }

        // Nuevas estadísticas
        public int FragilePackages { get; set; }
        public int DangerousPackages { get; set; }
        public int PerishablePackages { get; set; }
        public int HighValuePackages { get; set; }
        public decimal TotalWeightCarried { get; set; }
        public decimal TotalVolumeCarried { get; set; }
    }

    // DTO para filtros de búsqueda
    public class PackageLoadFilterDto
    {
        public int? CargoLoadId { get; set; }
        public int? ClientId { get; set; }
        //public int? VehicleId { get; set; }
        public PackStatusProcess? PackStatusProcess { get; set; }
        public PriorityType? Priority { get; set; }
        public string? PackageCode { get; set; }
        public DateTime? CreatedAtFrom { get; set; }
        public DateTime? CreatedAtTo { get; set; }
        public DateTime? DeliveryDateFrom { get; set; }
        public DateTime? DeliveryDateTo { get; set; }
        public bool? IsPaid { get; set; }
        public int? SharingGroupId { get; set; }
        // Nuevos filtros
        public bool? IsFragile { get; set; }
        public bool? IsPerishable { get; set; }
        public bool? IsDangerous { get; set; }
        public bool? RequiresCooling { get; set; }
        public bool? IshighValue { get; set; }
        public decimal? MinWeight { get; set; }
        public decimal? MaxWeight { get; set; }
        public decimal? MinVolume { get; set; }
        public decimal? MaxVolume { get; set; }
        public string? ContentType { get; set; }
        public string? Title { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "CreatedAt";
        public bool SortDescending { get; set; } = true;
    }

    // =============================
    // RELATIONAL DTOs
    // =============================

    // DTO básico para CargoLoad
    public class CargoLoadBasicDto
    {
        public int Id { get; set; }
        public string? LoadCode { get; set; }
        public string? CargoType { get; set; }
        public string? Status_Cargo { get; set; }
        public DateTime DeliveryDate { get; set; }
        public DriverInformationDto? Driver { get; set; }
    }

    // DTO para información del cliente
    public class ClientInformationDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }

    // DTO básico para Transaction
    public class TransactionBasicDto
    {
        public int Id { get; set; }
        public string? TransactionCode { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionType { get; set; }
        public DateTime TransactionDate { get; set; }
    }

    // DTO básico para Invoice
    public class InvoiceBasicDto
    {
        public int Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Status { get; set; }
    }

    // =============================
    // SPECIALIZED DTOs
    // =============================

    // DTO para reporte de paquetes por cliente
    public class PackageLoadClientReportDto
    {
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public int TotalPackages { get; set; }
        public int DeliveredPackages { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AveragePackageValue { get; set; }
        public DateTime LastPackageDate { get; set; }
        // Nuevas métricas
        public int FragilePackages { get; set; }
        public int DangerousPackages { get; set; }
        public int HighValuePackages { get; set; }
        public decimal TotalWeight { get; set; }
    }

    // DTO para actualización de ubicación
    public class UpdatePackageLocationRequestDto
    {
        [Required] public required decimal Latitude { get; set; }
        [Required] public required decimal Longitude { get; set; }
        public string? Address { get; set; }
        [Required] public required int UpdatedById { get; set; }
        public bool IsFinalDestination { get; set; } = false;
    }

    // DTO para cálculo de precio
    public class PackagePriceCalculationDto
    {
        public decimal Distance { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public decimal Value { get; set; }
        public PriorityType Priority { get; set; }
        public decimal? PricePerKm { get; set; }
        public decimal CalculatedPrice { get; set; }

        // Nuevos factores de cálculo
        public decimal FragileSurcharge { get; set; }
        public decimal DangerousSurcharge { get; set; }
        public decimal PerishableSurcharge { get; set; }
        public decimal HighValueSurcharge { get; set; }
        public decimal CoolingSurcharge { get; set; }
        public decimal TotalSurcharges { get; set; }
        public decimal BasePrice { get; set; }
    }
    // DTO para actualizar dimensiones del paquete
    public class UpdatePackageDimensionsRequestDto
    {
        public decimal? CargoWeight { get; set; }
        public decimal? CargoVolume { get; set; }
        public decimal? CargoHeight { get; set; }
        public decimal? CargoWidth { get; set; }
        public decimal? CargoLength { get; set; }
        public decimal? CargoValue { get; set; }
    }

    // DTO para actualizar características del paquete
    public class UpdatePackageCharacteristicsRequestDto
    {
        public bool? IsFragile { get; set; }
        public bool? IsPerishable { get; set; }
        public bool? IsDangerous { get; set; }
        public bool? RequiresCooling { get; set; }
        public bool? IshighValue { get; set; }
        public string? SpecialInstructions { get; set; }
    }
}