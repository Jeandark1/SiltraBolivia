
using System.ComponentModel.DataAnnotations;

using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.DTOs
{
    public class CreateCompanyRequestDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public string CompanyName { get; set; }

        public string ComercialName { get; set; }

        [Required]
        public string NitId { get; set; }

        public string SeprecRegistration { get; set; }
        public string CompanyType { get; set; }
        public string MainActivity { get; set; }

        [Required]
        public string LegalAddress { get; set; }

        public string OperatingCities { get; set; }
        public string OfficePhone { get; set; }
        public string CorporateEmail { get; set; }
        public string Website { get; set; }
    }

    public class UpdateCompanyRequestDto
    {
        public string CompanyName { get; set; }
        public string ComercialName { get; set; }
        public string NitId { get; set; }
        public string SeprecRegistration { get; set; }
        public string CompanyType { get; set; }
        public string MainActivity { get; set; }
        public string LegalAddress { get; set; }
        public string OperatingCities { get; set; }
        public string OfficePhone { get; set; }
        public string CorporateEmail { get; set; }
        public string Website { get; set; }
    }

    public class CompanyResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string CompanyName { get; set; }
        public string ComercialName { get; set; }
        public string NitId { get; set; }
        public string SeprecRegistration { get; set; }
        public string CompanyType { get; set; }
        public string MainActivity { get; set; }
        public string LegalAddress { get; set; }
        public string OperatingCities { get; set; }
        public string OfficePhone { get; set; }
        public string CorporateEmail { get; set; }
        public string Website { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Información del usuario asociado
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhone { get; set; }
    }

    // DTO para la verificacion de estado de la empresa
    public class CompanyVerificationStatusDto
    {
        public int CompanyId { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool isFullyVerified { get; set; }
        public int TotalRequiredDocuments { get; set; }
        public int AppovedDocuments { get; set; }
        public int TotalDocuments { get; set; }
        public int ExpiredDocuments { get; set; }
        public List<string> MissingDocuments { get; set; } = new();
        public string VerificacionMessage { get; set; } = string.Empty;
        public DateTime LasVerificationCheck { get; set; } = DateTime.UtcNow;
    }
    public class VerifyCompanyDocumentsRequestDto
    {
        public bool ForceVerification { get; set; }
    }
}
