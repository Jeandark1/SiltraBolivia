using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    // =============================
    // DTO GENERICO
    // =============================
    // DTO para crear un nuevo documento de la empresa
    public class CreateCompanyDocumentRequestDto
    {
        [Required] public int CompanyId { get; set; }

        [Required] public DocumentTypeCompany DocumentType { get; set; }

        [Required] public required string DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        [Required] public required string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO para actualizar un documento de la empresa
    public class UpdateCompanyDocumentRequestDto
    {
        public string? DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        public string? MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; }

        public bool IsVerified { get; set; }
    }

    // DTO para la respuesta del documento de la empresa
    public class CompanyDocumentResponseDto
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }

        public string? CompanyName { get; set; }

        public string? DocumentType { get; set; }

        public string? DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? FilePath { get; set; }

        public string? MimeType { get; set; }

        public DateTime UploadDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public int? VerifiedById { get; set; }

        public string? VerifiedByName { get; set; }

        public VerificationStatus VerificationStatus { get; set; }
        public DocumentStatus DocumentStatus { get; set; }

        public string? RejectionReason { get; set; }
    }

    // DTO para actualizar el estado de verificación del documento
    public class UpdateCompanyDocumentVerificationStatusRequestDto
    {
        [Required] public VerificationStatus VerificationStatus { get; set; }
        public string? RejectionReason { get; set; }
        public int? VerifiedById { get; set; }
    }
    // DTO para actualizar el estado del documento
    public class UpdateCompanyDocumentStatusRequestDto
    {
        [Required] public DocumentStatus DocumentStatus { get; set; }
    }

    // DTO para actualizar solo la ruta del archivo del documento
    public class UpdateCompanyDocumentFilePathRequestDto
    {
        [Required] public required string FilePath { get; set; }
        [Required] public required string MimeType { get; set; }
    }
}