

using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    public class CreateCompanyLegalRepresentativeRequestDto
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string IdentityNumber { get; set; }

        [Required]
        public string Position { get; set; }

        [MaxLength(20)]
        public string ContactPhone { get; set; }

        [EmailAddress]
        public string ContactEmail { get; set; }

        public bool IsPrimary { get; set; }

        public bool IsActive { get; set; }
    }
    
    public class UpdateCompanyLegalRepresentativeRequestDto
    {
        [MaxLength(200)]
        public string FullName { get; set; }

        public string IdentityNumber { get; set; }

        public string Position { get; set; }

        public string ContactPhone { get; set; }

        public string ContactEmail { get; set; }

        public bool? IsPrimary { get; set; }

        public bool? IsActive { get; set; }
    }

    public class CompanyLegalRepresentativeResponseDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string FullName { get; set; }
        public string IdentityNumber { get; set; }
        public string Position { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        
        // Información de la compañía (opcional)
        public string CompanyName { get; set; }
    }
}