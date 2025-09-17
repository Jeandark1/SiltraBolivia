using CargoApi.Application.DTOs;
using static CargoApi.Domain.Enums.UserEnums;


namespace CargoApi.Application.Interfaces.Services
{
    public interface IUserService
    {

        Task<UserResponseDto> GetUserByIdAsync(int id);
        Task<UserResponseDto> GetUserByExternalIdAsync(int externalId);
        Task<UserResponseDto> GetUserByEmailAsync(string email);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
        Task<IEnumerable<UserResponseDto>> GetUsersByStatusAsync(UserStatus status);
        Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto userDto);
        Task UpdateUserAsync(int id, UpdateUserRequestDto userDto);
        Task DeleteUserAsync(int id);
        Task SoftDeleteUserAsync(int id);
        Task ChangeUserStatusAsync(int id, UserStatus status);
        Task CompleteRegistrationAsync(int userId, string userType, CompleteRegistrationRequestDto registrationDto);

        // Nuevos métodos para obtener usuarios con relaciones
        Task<UserResponseDto> GetUserByExternalWithDetailsIdAsync(int id);
        Task<IEnumerable<UserResponseDto>> GetAllUsersWithDetailsAsync();
        Task<IEnumerable<UserResponseDto>> GetUsersByStatusWithDetailsAsync(UserStatus status);

       // Nuevos métodos para actualizar el tipo de usuario
        Task<bool> UpdateUserType(int id, UserType userType);
    }
}
