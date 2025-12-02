

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.CargoEnums;
using static CargoApi.Domain.Enums.GeneralEnums;

namespace CargoApi.Domain.Entities
{
    [Table("CargoLoads")]
    [Index(nameof(LoadCode), IsUnique = true)]
    public class CargoLoad : BaseEntity
    {
        [Required]
        public int VehicleId { get; set; } // Relacion con entidad vehiculo

        [Required]
        public int DriverId { get; set; } // Relacion con entidad driver

        public int? SharingGroupId { get; set; } // Grupo de comparticion

        public bool IsShared { get; set; } // Indica si la carga es compartida

        // Consolidación y desconsolidación, carga fraccionada
        [Required, MaxLength(50)]
        public required string CargoType { get; set; } // Tipo de carga (controlar desde enums)

        [Required, MaxLength(50)]
        public required string LoadCode { get; set; } // Codigo unico de la carga

        public decimal? TotalPrice { get; set; } // Precio total de la carga supongo

        public decimal? PricePerKm { get; set; } // Precio por km de la carga supongo

        public ServiceType ServiceType { get; set; }

        public int? MaxSharingVehicles { get; set; } // No se si es necesario ya que se puede controlar desde el grupo de comparticion
        public decimal MaxWeightCapacity { get; set; } // Capacidad maxima en peso
        public decimal MaxVolumeCapacity { get; set; } // Capacidad maxima en volumen
        public decimal MaxHeightCapacity { get; set; } // Capacidad maxima en altura
        public decimal MaxWidthCapacity { get; set; } // Capacidad maxima en ancho
        public decimal MaxLengthCapacity { get; set; } // Capacidad maxia en longitud
        public decimal CurrentWeight { get; set; } // Peso actual cargado (suma de los paquetes)
        public decimal CurrentVolume { get; set; } // Voumen actual cargad (suma de los paquetes)

        [NotMapped] // No se mapea a la base de datos
        public decimal AvaliableWeight => MaxWeightCapacity - CurrentWeight; // Peso disponible, calculado
        [NotMapped] // No se mapean a la base de datos
        public decimal AvaliableVolume => MaxVolumeCapacity - CurrentVolume; // Volumen disponible, calculado
        public DateTime DeliveryDate { get; set; } // Fecha de entrega estimada
        public StatusCargo Status_Cargo { get; set; } // Estado de la carga

        public DateTime? ReservationDate { get; set; } // Fecha de reserva

        public DateTime? PickupDatetime { get; set; } // Fecha y hora de recogida

        public int? EstimatedDuration { get; set; } // Duracion estimada en minutos del viaje

        [MaxLength(500)]
        public string? CancellationReason { get; set; } // Razon de cancelacion

        public int? CancelledById { get; set; } // Usuario que cancelo

        public bool IsActive { get; set; } 

        public DateTime? CancelledAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime? ConfirmedAt { get; set; }

        // Relaciones
        [ForeignKey("VehicleId")]
        public virtual Vehicle? Vehicle { get; set; }

        [ForeignKey("DriverId")]
        public virtual Driver? Driver { get; set; }

        [ForeignKey("CancelledById")]
        public virtual DataUser? CancelledBy { get; set; }

        public virtual Conversation? Conversations { get; set; }

        [ForeignKey("SharingGroupId")]
        public virtual CargoSharingGroup? SharingGroup { get; set; }

        public virtual ICollection<PackageLoad>? PackageLoads { get; set; }
        public virtual ICollection<GpsTracking>? GpsTrackings { get; set; }
        public virtual ICollection<RouteOptimization>? RouteOptimizations { get; set; }
    }
}
