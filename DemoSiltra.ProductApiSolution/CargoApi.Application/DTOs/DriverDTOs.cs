

using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.GeneralEnums;

namespace CargoApi.Application.DTOs
{
    public class CreateDriverRequestDto
    {

        public Drivertype DriverType { get; set; }

        required
        public int UserId
        { get; set; }

        required
        public string LicenseNumber
        { get; set; }

        required
        public string LicenseCategory
        { get; set; }

        required
        public DateTime? LicenseExpiry { get; set; }

        public bool TermsAccepted { get; set; }

        public bool PoliticsAccepted { get; set; }

        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactPhone { get; set; }
    }

    public class UpdateDriverRequestDto
    {
        public string? LicenseNumber { get; set; }
        public string? LicenseCategory { get; set; }
        public DateTime? LicenseExpiry { get; set; }

        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }

        public decimal? SalaryPerKm { get; set; }
        public bool IsAvailableForSharing { get; set; }
    }

    public class DriverResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public Drivertype DriverType { get; set; }
        public string? IdentityNumber { get; set; }
        public string? LicenseNumber { get; set; }
        public string? LicenseCategory { get; set; }
        public DateTime? LicenseExpiry { get; set; }
        public bool TermsAccepted { get; set; }
        public bool PoliticsAccepted { get; set; }
        public DateTime? TermsAcceptedDate { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public bool IsActive { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public decimal? SalaryPerKm { get; set; }
        public bool IsAvailableForSharing { get; set; }
        public decimal Rating { get; set; }
        public int TotalTrips { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Información del usuario asociado
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhone { get; set; }
        public string? UserType { get; set; }
    }

    // DTO para el estado de verificacion del conductor 
    public class DriverVerificationStatusDto
    {
        public int DriverId { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool IsFullyVerified { get; set; }
        public int TotalRequiredDocuments { get; set; }
        public int ApprovedDocuments { get; set; }
        public int ExpiredDocuments { get; set; }
        public int TotalDocuments { get; set; }
        public List<string> MissingDocuments { get; set; } = new();
        public string VerificationMessage { get; set; } = string.Empty;
        public DateTime LastVerificationCheck { get; set; } = DateTime.UtcNow;
    }

    public class VerifyDriverDocumentsRequestDto
    {
        public bool ForceVerification { get; set; }
    }
}
