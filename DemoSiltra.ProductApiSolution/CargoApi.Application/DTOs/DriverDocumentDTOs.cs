

using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    public class CreateDriverDocumentRequestDto
    {
        [Required]
        public int DriverId { get; set; }

        [Required]
        public string DocumentType { get; set; }

        [Required]
        public string DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

    }

    public class UpdateDriverDocumentRequestDto
    {
        public string DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string FilePath { get; set; }

        public string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string RejectionReason { get; set; }
        public bool IsVerified { get; set; }

    }

    public class DriverDocumentResponseDto
    {
        public int Id { get; set; }

        public int DriverId { get; set; }

        public string DocumentName { get; set; }

        public string DocumentType { get; set; }

        public string? DocumentDescription { get; set; }

        public string FilePath { get; set; }

        public string MimeType { get; set; }

        public DateTime UploadDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public int? VerifieldById { get; set; }

        public string VerificationStatus { get; set; }

        public string? RejectionReason { get; set; }

    }
}

