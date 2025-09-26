using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Domain.Entities
{
    [Table("VehicleDocuments")]
    public class VehicleDocument : BaseEntity
    {
        [Required]
        public int VehicleId { get; set; }
        public DocumentTypeVehicle DocumentType { get; set; }

        [Required]
        [MaxLength(200)]
        public required string DocumentName { get; set; }

        [MaxLength(500)]
        public string? DocumentDescription { get; set; }

        [Required]
        [MaxLength(500)]
        public required string FilePath { get; set; }

        [Required]
        [MaxLength(100)]
        public required string MimeType { get; set; }

        // Fecha de subida
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        public DateTime? ExpiryDate { get; set; }

        // Verificado por
        public DateTime? VerifiedAt { get; set; }

        public int? VerifiedById { get; set; }

        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pendiente;
        public DocumentStatus DocumentStatus { get; set; } = DocumentStatus.Inactivo;

        // Razón de rechazo
        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        public bool IsActive { get; set; }
        public bool IsVerified { get; set; } = false;
        // Navegación
        [ForeignKey("VehicleId")]
        public virtual Vehicle? Vehicle { get; set; }

        [ForeignKey("VerifiedById")]
        public virtual DataUser? VerifiedBy { get; set; }
    }
}
