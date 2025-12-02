using CargoApi.Domain.Entities;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IDriverRepository : IRepository<Driver>
    {
        //Obtenemos un conductor por su ID de Driver
        Task<Driver> GetByIdAsync(int id);
        // Obtenemos un conductor por su ID de usuario
        Task<Driver> GetByUserIdAsync(int userId);

        // Obtenemos un conductor por su licencia
        Task<Driver> GetByLicenseNumberAsync(string licenseNumber);

        // Obtenemos los conductores por el estado de verificacion
        Task<IEnumerable<Driver>> GetByVerificationStatusAsync(VerificationStatus status);

        // Obtenemos los conductores disponibles
        Task<IEnumerable<Driver>> GetAvailableDriversAsync();

        // Obtenemos todos los conductores con detalles del usuario
        Task<IEnumerable<Driver>> GetAllWithUserDetailsAsync();

        // Obtenemos un conductor con detalles del usuario
        Task<Driver> GetWithUserDetailsAsync(int id);

        // Eliminacion logica de un conductor
        Task<bool> SoftDeleteDriverAsync(int id);
        
    }
}