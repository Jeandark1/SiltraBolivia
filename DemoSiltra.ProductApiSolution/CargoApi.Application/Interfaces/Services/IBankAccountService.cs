using CargoApi.Application.DTOs;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IBankAccountService
    {
        Task<BankAccountResponseDto> GetBankAccountByIdAsync(int id);
        Task<IEnumerable<BankAccountResponseDto>> GetBankAccountsByUserIdAsync(int userId);
        Task<IEnumerable<BankAccountResponseDto>> GetActiveBankAccountsByUserIdAsync(int userId);
        Task<BankAccountResponseDto> CreateBankAccountAsync(CreateBankAccountRequestDto bankAccountDto);
        Task UpdateBankAccountAsync(int id, UpdateBankAccountRequestDto bankAccountDto);
        Task DeleteBankAccountAsync(int id);
        Task DeactivateBankAccountAsync(int id);
        Task ReactivateBankAccountAsync(int id);
    }
}