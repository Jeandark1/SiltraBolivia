

using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    // DTO para la creacion de un representante legal de una compañia
    public class CreateCompanyLegalRepresentativeRequestDto
    {
        [Required] public required int CompanyId { get; set; }

        [Required] public required string FullName { get; set; }

        [Required] public required string IdentityNumber { get; set; }

        [Required] public required string Position { get; set; }

        public string? ContactPhone { get; set; }

        [EmailAddress] public string? ContactEmail { get; set; }

        public bool IsPrimary { get; set; }

        public bool IsActive { get; set; }
    }
    
    // DTO para la actualizacion de un representante legal de un compañia
    public class UpdateCompanyLegalRepresentativeRequestDto
    {
        public string? FullName { get; set; }

        public string? IdentityNumber { get; set; }

        public string? Position { get; set; }

        public string? ContactPhone { get; set; }

        public string? ContactEmail { get; set; }

        public bool? IsPrimary { get; set; }

        public bool? IsActive { get; set; }
    }

    // DTO para mostra la informacion general de un representante legal de una compañia
    public class CompanyLegalRepresentativeResponseDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? FullName { get; set; }
        public string? IdentityNumber { get; set; }
        public string? Position { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }

        // Información de la compañía (opcional)
        public string? CompanyName { get; set; }
    }
}