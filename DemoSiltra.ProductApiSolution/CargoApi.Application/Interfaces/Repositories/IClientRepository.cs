using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IClientRepository : IRepository<DataClient>
    {
        // obtener usuario cliente por userId
        Task<DataClient> GetByUserIdAsync(int userId);



        // obtener todos los clientes activos
        Task<IEnumerable<DataClient>> GetActiveClientsAsync();

        // obtener todos los clientes con detalles
        Task<IEnumerable<DataClient>> GetAllWithUserDetailsAsync();

        // obtener cliente por id con detalles
        Task<DataClient> GetWithUserDetailsAsync(int id);
         Task<bool> SoftDeleteClientAsync(int id);

         // verificar si existe un cliente por userId
         Task<bool> ExistsByUserIdAsync(int userId);
    }
}
