using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IUserRepository : IRepository<DataUser>
    {
        Task<DataUser> GetByExternalIdAsync(int externalId);
        Task<DataUser> GetByEmailAsync(string email);
        Task<IEnumerable<DataUser>> GetUsersByStatusAsync(UserStatus status);
        Task<DataUser> GetUserWithDetailsAsync(int id);
        Task<bool> SoftDeleteAsync(int id, string userDeletion);

        // Nuevos métodos para obtener usuarios con relaciones
        Task<IEnumerable<DataUser>> GetAllUsersWithDetailsAsync();
        Task<IEnumerable<DataUser>> GetUsersByStatusWithDetailsAsync(UserStatus status);
        Task<DataUser> GetByExternalIdWithDetailsAsync(int externalId);

    }
}
