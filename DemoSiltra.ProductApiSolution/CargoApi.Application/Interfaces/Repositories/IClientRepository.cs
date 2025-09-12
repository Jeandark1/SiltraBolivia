using CargoApi.Domain.Entities;

namespace CargoApi.Application.Interfaces.Repositories
{
    public interface IClientRepository : IRepository<DataClient>
    {
        // obtener usuario cliente por userId
        Task<DataClient> GetByUserIdAsync(int userId);
        Task<IEnumerable<DataClient>> GetActiveClientsAsync();
        Task<IEnumerable<DataClient>> GetAllWithUserDetailsAsync();
        Task<DataClient> GetWithUserDetailsAsync(int id);
    }
}
