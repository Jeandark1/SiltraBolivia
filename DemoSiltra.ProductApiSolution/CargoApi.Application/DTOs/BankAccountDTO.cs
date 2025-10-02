using System.ComponentModel.DataAnnotations;

namespace CargoApi.Application.DTOs
{
    public class CreateBankAccountRequestDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string BankAccountType { get; set; }

        [Required]
        [MaxLength(100)]
        public string BankName { get; set; }

        [Required]
        [MaxLength(50)]
        public string BankAccountNumber { get; set; }
    }

    public class UpdateBankAccountRequestDto
    {
        [MaxLength(50)]
        public string BankAccountType { get; set; }

        [MaxLength(100)]
        public string BankName { get; set; }

        [MaxLength(50)]
        public string BankAccountNumber { get; set; }

        public bool? IsActive { get; set; }
    }

    public class BankAccountResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string BankAccountType { get; set; }
        public string BankName { get; set; }
        public string BankAccountNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Información del usuario relacionado
        public UserResponseDto User { get; set; }
    }
}