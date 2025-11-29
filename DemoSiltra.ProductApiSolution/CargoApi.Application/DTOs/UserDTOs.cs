

using System.ComponentModel.DataAnnotations;
using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.GeneralEnums;
using CargoApi.Application.DTOs.Templates;

namespace CargoApi.Application.DTOs
{
    public class CreateUserRequestDto
    {
        required
        public int ExternalUserId { get; set; }

        required
        public string Name { get; set; }

        required
        public string? FSurname { get; set; }

        public string? MSurname { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        required
        public string? Phone { get; set; }

        public string? Address { get; set; }

        required
        public string IdentityNumber { get; set; }
        
        public DateTime? DateBirth { get; set; }

         public string? Nationality { get; set; }

         public string? Position { get; set; }  
        
    }

    public class PaginationQueryDto  : GenericPaginationQueryDto
    {
        // Puedes agregar propiedades adicionales específicas para esta consulta si es necesario
        
    }


    public class UpdateUserRequestDto
    {
        public string? Name { get; set; }
        public string? FSurname { get; set; }
        public string? MSurname { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        required
        public string IdentityNumber { get; set; }
        public DateTime? DateBirth { get; set; }
        public string? Nationality { get; set; }
        public string? Position { get; set; }
    }

    public class UserResponseDto
    {
        public int Id { get; set; }
        public int ExternalUserId { get; set; }
        public string? Name { get; set; }
        public string? FSurname { get; set; }
        public string? MSurname { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        required
        public string IdentityNumber { get; set; }
        public DateTime? DateBirth { get; set; }
        public string? Nationality { get; set; }
        public string? Position { get; set; }
        public UserStatus GeneralStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Información adicional según el tipo de usuario
        public ClientInfoDto? ClientInfo { get; set; }
        public CompanyInfoDto? CompanyInfo { get; set; }
        public DriverInfoDto? DriverInfo { get; set; }
    }

    public class CompleteRegistrationRequestDto
    {
        required
        public string UserType { get; set; } // "Cliente", "Empresa", "Chofer"
        public string? DriverType { get; set; } //  0 "Independiente",  1 "EmpleadoSiltra", 2 "Otro"

        // Campos comunes
        public bool TermsAccepted { get; set; }
        public bool PoliticsAccepted { get; set; }

        // Campos específicos para empresas
        public string? CompanyName { get; set; }
        public string? ComercialName { get; set; }
        public string? NitId { get; set; }
        public string? SeprecRegistration { get; set; }
        public string? CompanyType { get; set; }
        public string? MainActivity { get; set; }
        public string? LegalAddress { get; set; }
        public string? OperatingCities { get; set; }
        public string? OfficePhone { get; set; }
        public string? CorporateEmail { get; set; }
        public string? Website { get; set; }


        // Campos específicos para conductores
        public string? LicenseNumber { get; set; }
        public string? LicenseCategory { get; set; }
        public DateTime? LicenseExpiry { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
    }

    public class ClientInfoDto
    {
            public bool TermsAccepted { get; set; }
            public bool PoliticsAccepted { get; set; }
            public DateTime TermsAcceptedDate { get; set; }
            public bool IsActive { get; set; } = true;
    }

    public class CompanyInfoDto
    {
        public string? CompanyName { get; set; }

        public string? ComercialName { get; set; }
        public string? NitId { get; set; }

        public string? SeprecRegistration { get; set; }
        public string? CompanyType { get; set; }
        public string? MainActivity { get; set; }
        public string? LegalAddress { get; set; }
        public string? OperatingCities { get; set; }
        public string? OfficePhone { get; set; }
        public string? CorporateEmail { get; set; }
        public string? Website { get; set; }
        public VerificationStatus VerificationStatus { get; set; }

        public bool TermsAccepted { get; set; }
        public bool PoliticsAccepted { get; set; }
        public bool IsActive { get; set; } = false;
        
     }

    public class DriverInfoDto
    {
        public string? LicenseNumber { get; set; }
        public string? LicenseCategory { get; set; }
        public Drivertype DriverType { get; set; }
        public DateTime? LicenseExpiry { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }

        public bool TermsAccepted { get; set; }
        public bool PoliticsAccepted { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool IsActive { get; set; } = false;
            
      }
}   

