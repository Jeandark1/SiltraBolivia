
using static CargoApi.Domain.Enums.GeneralEnums;
using static CargoApi.Domain.Enums.PackageEnums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Domain.Entities
{
    [Table("PackageLoads")] 
    [Index(nameof(PackageCode), IsUnique = true)]
    public class PackageLoad : BaseEntity
    {
        [Required]
        public int CargoLoadId { get; set; } // Relacion con entidad CargoLoad

        [Required]
        public int ClientId { get; set; } // Relacion con entidad Client

        [Required, MaxLength(50)]
        public required string PackageCode { get; set; } // Codigo unico del paquete

        [Required, MaxLength(500)]
        public required string OriginAddress { get; set; } // Direccion de origen

        public decimal OriginLatitude { get; set; } // Latitud de origen

        public decimal OriginLongitude { get; set; } // Longitud de origen

        // Datos de destino establecido por el cliente, es necesario establecerlas como sugeridas?
        // Si ya que ese sera el posible final, pero el vehiculo puede cambiar la ruta o ir mas 
        // lejos considerando otros paquetes y a la vez un costo extra si va mas alla de lo sugerido

        public decimal? DestinationLatitudeSuggested { get; set; } // Latitud destino sugerida?

        public decimal? DestinationLongitudeSuggested { get; set; } // Longitud destino sugerida?

        [MaxLength(500)]
        public string? DestinationAddressSuggested { get; set; } // Direccion de destino segurida?

        public decimal? DestinationLatitudeFinal { get; set; } // Latitud destino final 

        public decimal? DestinationLongitudeFinal { get; set; } // Longitud destino final
        
        [MaxLength(500)]
        public string? DestinationAddressFinal { get; set; } // Direccion de destino final

        public decimal? Distance { get; set; } // Distancia en km

        public decimal? DistanceFinal { get; set; } // Distancia final en km

        public decimal? TotalPrice { get; set; } // Precio total del paquete sin tomar en cuenta la renta del vehiculo

        public decimal? PricePerKm { get; set; } // Precio por km del paquete sin tomar en cuenta la renta del vehiculo

        // Carga compartida entre otros vehículos
        public int? SharingGroupId { get; set; } // Grupo de comparticion (si requiere)

        // Detalles del paquete
        [Required,MaxLength(500)]
        public required string Title { get; set; } // Titulo del paquete
        public required string ContentType { get; set; }
        public required string Pieces { get; set; }

        // Caracteristicas de la carga
        public bool IsFragile { get; set; } // Indica si la carga es fragil
        public bool IsPerishable { get; set; } // Indica si la carga es perecedera
        public bool IsDangerous { get; set; } // Indica si la carga es peligrosa
        public bool RequiresCooling { get; set; } // Indica si la carga requiere refrigeracion
        public bool IshighValue { get; set; } // Indica si la carga es de alto valor
        public required string Photo { get; set; } // Foto del paquete
        public required string CargoDescription { get; set; } // Descripcion del paquete
        
        // Dimensiones y peso del paquete
        public decimal? CargoWeight { get; set; } // Peso del paquete en kg
        public decimal? CargoVolume { get; set; } // Volumen del paquete en m3
        public decimal? CargoHeight { get; set; } // Altura del paquete en metros
        public decimal? CargoWidth { get; set; } // Ancho del paquete en metros
        public decimal? CargoLength { get; set; } // Longitud del paquete en metros
        public decimal? CargoValue { get; set; } // Valor declarado del paquete

        // Fechas importante del proceso
        public DateTime? PickupDate { get; set; } // Fecha de recogida solicitada
        public DateTime? DateInit { get; set; } // Fecha de inicio de proceso
        public DateTime? DeliveryDate { get; set; } // Fecha estimada de entrega
        public DateTime? DateFinal { get; set; } // Fecha final de entrega
        public DateTime? EstimatedDeliveryTime { get; set; } // Hora estimada de entrega
        [MaxLength(1000)]
        public string? SpecialInstructions { get; set; } // Instrucciones especiales
        public PriorityType Priority { get; set; } // Prioridad del paquete
        public PackStatusProcess PackStatusProcess { get; set; } // Estado del proceso del paquete
        public bool IsPaid { get; set; } // Indica si el paquete ha sido pagado
        
        // Relaciones
        [ForeignKey("CargoLoadId")]
        public virtual CargoLoad? CargoLoad { get; set; }

        [ForeignKey("ClientId")]
        public virtual DataUser? Client { get; set; }

        [ForeignKey("VehicleId")]
        public virtual Vehicle? Vehicle { get; set; }

        [ForeignKey("SharingGroupId")]
        public virtual CargoSharingGroup? SharingGroup { get; set; }

        public virtual ICollection<Transaction>? Transactions { get; set; }
        public virtual ICollection<Invoice>? Invoices { get; set; }
    }
}
