using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.GeneralEnums;
using static CargoApi.Domain.Enums.CargoEnums;

namespace CargoApi.Application.DTOs
{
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
        [Required] public required DateTime DeliveryDate { get; set; }
        public StatusCargo StatusCargo { get; set; }
        public DateTime? ReservationDate { get; set; }
        public DateTime? PickupDateTime { get; set; }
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
        public string CargoType { get; set; }
    }
}