// CargoApi.Infrastructure/Repositories/BankAccountRepository.cs
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CargoApi.Infrastructure.Repositories
{
    public class BankAccountRepository : Repository<BankAccount>, IBankAccountRepository
    {
        public BankAccountRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BankAccount>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(ba => ba.UserId == userId)
                .Include(ba => ba.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<BankAccount>> GetActiveAccountsByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(ba => ba.UserId == userId && ba.IsActive)
                .Include(ba => ba.User)
                .ToListAsync();
        }

        public async Task<BankAccount> GetByAccountNumberAsync(string accountNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ba => ba.BankAccountNumber == accountNumber);
        }

        public async Task<bool> DeactivateAccountAsync(int id)
        {
            var account = await _dbSet.FindAsync(id);
            if (account == null) return false;

            account.IsActive = false;
            _dbSet.Update(account);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReactivateAccountAsync(int id)
        {
            var account = await _dbSet.FindAsync(id);
            if (account == null) return false;

            account.IsActive = true;
            _dbSet.Update(account);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}