

using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.GeneralEnums;

namespace CargoApi.Application.DTOs
{
    public class CreateDriverRequestDto
    {
        required
        public int UserId { get; set; }

        required
        public string IdentityNumber { get; set; }

        required
        public string LicenseNumber { get; set; }

        public Drivertype DriverType { get; set; } 

        required
        public string LicenseCategory { get; set; }

        public DateTime? LicenseExpiry { get; set; }
        public bool TermsAccepted { get; set; }
        public bool PoliticsAccepted { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public decimal? SalaryPerKm { get; set; }
        public bool IsAvailableForSharing { get; set; }
    }

    public class UpdateDriverRequestDto
    {
        
        public string? IdentityNumber { get; set; }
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
    }  

    
}
