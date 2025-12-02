using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    // DTO para la creacion de un documento de vehiculo
    public class CreateVehicleDocumentRequestDto
    {
        [Required] public required int VehicleId { get; set; }

        [Required] public required DocumentTypeVehicle DocumentType { get; set; }

        [Required] public required string DocumentName { get; set; }

        public required string DocumentDescription { get; set; }

        [Required] public required string FilePath { get; set; }

        [Required] public required string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; }
    }

    // DTO para la actualizacion de un documento de vehiculo
    public class UpdateVehicleDocumentRequestDto
    {
        public string? DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        public string? MimeType { get; set; }
        public bool IsVerified { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string? RejectionReason { get; set; }
    }

    // DTO para mostrar la informacion general del documento de vehiculo
    public class VehicleDocumentResponseDto
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DocumentTypeVehicle DocumentType { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentDescription { get; set; }
        public string? FilePath { get; set; }
        public string? MimeType { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public int? VerifiedById { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
        public bool IsActive { get; set; }
    }
    // DTO para actualizar el estado de verificación del documento
    public class UpdateVehicleDocumentVerificationStatusRequestDto
    {
        [Required] public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
        public int? VerifiedById { get; set; }
    }

    // DTO para actualizar el estado de documento de un vehiculo
    public class UpdateVehicleDocumentStatusRequestDto
    {
        [Required] public DocumentStatus DocumentStatus { get; set; }
    }

    // DTO para actualizar la ruta del documento de un vehiculo
    public class UpdateVehicleDocumentFilePathRequestDto
    {
        [Required] public required string FilePath { get; set; }
        [Required] public required string MimeType { get; set; }
    }
}