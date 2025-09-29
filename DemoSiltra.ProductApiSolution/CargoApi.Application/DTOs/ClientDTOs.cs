using System;

namespace CargoApi.Application.DTOs
{
     public class CreateClientRequestDto
    {
        required
        public int UserId { get; set; }
        public bool TermsAccepted { get; set; }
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
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Información del usuario asociado
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhone { get; set; }
    }
}

   
