using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IBankAccountRepository : IRepository<BankAccount>
    {
        Task<IEnumerable<BankAccount>> GetByUserIdAsync(int userId);
        Task<IEnumerable<BankAccount>> GetActiveAccountsByUserIdAsync(int userId);
        Task<BankAccount> GetByAccountNumberAsync(string accountNumber);
        Task<bool> DeactivateAccountAsync(int id);
        Task<bool> ReactivateAccountAsync(int id);
    }
}