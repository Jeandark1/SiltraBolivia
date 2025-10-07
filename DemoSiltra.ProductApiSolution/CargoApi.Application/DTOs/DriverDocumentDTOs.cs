using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    // DTO para la creacion de un documento de conductor
    public class CreateDriverDocumentRequestDto
    {
        [Required] public required int DriverId { get; set; }

        [Required] public DocumentTypeDriver DocumentType { get; set; }

        [Required] public required string DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        [Required] public required string FilePath { get; set; }

        [Required] public required string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }

    }
    // DTO para la actualizacion de un documento de conductor
    public class UpdateDriverDocumentRequestDto
    {
        public string? DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        public string? MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string? RejectionReason { get; set; }
        public bool IsVerified { get; set; }

    }
    // DTO para mostrar la informacion general del documento del conductor
    public class DriverDocumentResponseDto
    {
        public int Id { get; set; }

        public int DriverId { get; set; }

        public string? DocumentName { get; set; }

        public DocumentTypeDriver DocumentType { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        public string? MimeType { get; set; }

        public DateTime UploadDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public int? VerifieldById { get; set; }

        public VerificationStatus VerificationStatus { get; set; }

        public string? RejectionReason { get; set; }

    }
    // DTO para actualizar el estado de verificación del documento
    public class UpdateDriverDocumentVerificationStatusRequestDto
    {
        [Required] public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
        public int? VerifiedById { get; set; }
    }

    // DTO para la actualizacion de estado del documento de un conductor
    public class UpdateDriverDocumentStatusRequestDto
    {
        [Required] public DocumentStatus DocumentStatus { get; set; }
    }

    // DTO para la actualizacion de la ruta del archivo del documento de un conductor
    public class UpdateDriverDocumentFilePathRequestDto
    {
        [Required] public required string FilePath { get; set; }
        [Required] public required string MimeType { get; set; }
    }
}

