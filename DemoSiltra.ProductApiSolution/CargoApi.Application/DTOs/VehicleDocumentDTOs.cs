
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    public class CreateVehicleDocumentRequestDto
    {
        [Required]
        public int VehicleId { get; set; }

        [Required]
        public string DocumentType { get; set; }

        [Required]
        public string DocumentName { get; set; }

        public string DocumentDescription { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public string MimeType { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public bool IsActive { get; set; }
    }

    public class UpdateVehicleDocumentRequestDto
    {
        public string DocumentName { get; set; }

        public string DocumentDescription { get; set; }

        public string FilePath { get; set; }

        public string MimeType { get; set; }
        public bool IsVerified { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public string RejectionReason { get; set; }
    }

    public class VehicleDocumentResponseDto
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentName { get; set; }
        public string DocumentDescription { get; set; }
        public string FilePath { get; set; }
        public string MimeType { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public int? VerifiedById { get; set; }
        public string VerificationStatus { get; set; }
        public string RejectionReason { get; set; }
        public bool IsActive { get; set; }
    }
}