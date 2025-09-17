using CargoApi.Domain.Entities;
using CargoApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using static CargoApi.Domain.Enums.UserEnums;
using CargoApi.Application.Interfaces.Repositories;

namespace CargoApi.Infrastructure.Repositories
{
    public class UserRepository : Repository<DataUser>, IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<DataUser> GetByExternalIdAsync(int externalId)
        {
            var user = await _context.DataUsers
                .FirstOrDefaultAsync(u => u.ExternalUserId == externalId);

            if (user == null)
                throw new KeyNotFoundException($"No se encontró un conductor con el ID {externalId}");

            return user;
        }

        public async Task<DataUser> GetByEmailAsync(string email)
        {
            var user = await _context.DataUsers
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                throw new KeyNotFoundException($"No se encontró un usuario con el email {email}");

            return user;
        }

        public async Task<IEnumerable<DataUser>> GetUsersByStatusAsync(UserStatus status)
        {
            var users = await _context.DataUsers
                .Where(u => u.GeneralStatus == status)
                .ToListAsync();

            if (users == null || users.Count == 0)
            {
                return null;
            }

            return users;
        }

        public async Task<DataUser> GetUserWithDetailsAsync(int id)
        {

            var user = await _context.DataUsers
                .Include(u => u.BankAccount)
                .Include(u => u.DataClient)
                .Include(u => u.DataCompany)
                .Include(u => u.Driver)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                throw new KeyNotFoundException($"No se encontró un usuario con el ID {id}");

            return user;
        }

        public async Task<bool> SoftDeleteAsync(int id, string userDeletion)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return false;

            user.DateDeletionAt = DateTime.UtcNow;
            user.UserDeletion = userDeletion;
            user.GeneralStatus = UserStatus.Inactivo;

            await UpdateAsync(user);
            return true;
        }

        // Nuevos métodos implementados        
        public async Task<IEnumerable<DataUser>> GetAllUsersWithDetailsAsync()
        {
            var users = await _context.DataUsers
                .Include(u => u.DataClient)
                .Include(u => u.DataCompany)
                .Include(u => u.Driver)
                .ToListAsync();

            if (users == null || users.Count == 0)
            {
                return null;
            }

            return users;
        }

        public async Task<IEnumerable<DataUser>> GetUsersByStatusWithDetailsAsync(UserStatus status)
        {
            var users = await _context.DataUsers
                .Include(u => u.DataClient)
                .Include(u => u.DataCompany)
                .Include(u => u.Driver)
                .Where(u => u.GeneralStatus == status)
                .ToListAsync();

            if (users == null || users.Count == 0)
            {
                return null;
            }
            return users;
        }

        public async Task<DataUser> GetByExternalIdWithDetailsAsync(int externalId)
        {
            var user = await _context.DataUsers
                .Include(u => u.DataClient)
                .Include(u => u.DataCompany)
                .Include(u => u.Driver)
                .FirstOrDefaultAsync(u => u.ExternalUserId == externalId);

            if (user == null)
                throw new KeyNotFoundException($"No se encontró un conductor con el ID {externalId}");

            return user;
        }
        
         public async Task<bool> UpdateUserType(int id, UserType userType)
        {
            var user = await GetByIdAsync(id);
            if (user == null) return false;

            user.UserType = userType;
            
            await UpdateAsync(user);
            return true;
        }

    }
}
