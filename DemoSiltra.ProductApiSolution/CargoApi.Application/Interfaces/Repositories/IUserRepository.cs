using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IUserRepository : IRepository<DataUser>
    {

        // obtener usuario por externalId, email, estado
        Task<DataUser> GetByExternalIdAsync(int externalId);
        Task<DataUser> GetByEmailAsync(string email);
        Task<IEnumerable<DataUser>> GetUsersByStatusAsync(UserStatus status);

        // obtener usuario por id con detalles
        Task<DataUser> GetUserWithDetailsAsync(int id);

        // eliminar usuario (soft delete)
        Task<bool> SoftDeleteAsync(int id, string userDeletion);

        // Nuevos métodos para obtener usuarios con relaciones
        Task<IEnumerable<DataUser>> GetAllUsersWithDetailsAsync();

        // obtener usuarios por estado de usuario con detalles
        Task<IEnumerable<DataUser>> GetUsersByStatusWithDetailsAsync(UserStatus status);

        // obtener usuario por externalId con detalles
        Task<DataUser> GetByExternalIdWithDetailsAsync(int externalId);

        // cambiar usertype de un usuario
        Task<bool> UpdateUserType(int userId, UserType newUserType);

    }
}
