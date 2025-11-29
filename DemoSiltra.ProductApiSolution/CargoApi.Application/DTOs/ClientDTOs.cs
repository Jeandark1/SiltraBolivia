using System;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
     public class CreateClientRequestDto
    {
        required
        public int UserId { get; set; }
        
        [Required(ErrorMessage = "Debe aceptar los términos y condiciones")]
        public bool TermsAccepted { get; set; }

        [Required(ErrorMessage = "Debe aceptar las políticas de privacidad")]
        public bool PoliticsAccepted { get; set; }
    }

    public class UpdateClientRequestDto
    {
        public bool? IsActive { get; set; }

    }

    public class ClientResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public bool TermsAccepted { get; set; }
        public DateTime TermsAcceptedDate { get; set; }
        public bool PoliticsAccepted { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Información del usuario asociado
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhone { get; set; }
    }
}

   
