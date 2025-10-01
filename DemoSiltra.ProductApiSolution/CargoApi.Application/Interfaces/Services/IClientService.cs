
using CargoApi.Application.DTOs;

namespace CargoApi.Application.Interfaces.Services
{
    public interface IClientService
    {

        Task<ClientResponseDto> GetClientByIdAsync(int id);
        Task<ClientResponseDto> GetClientByUserIdAsync(int userId);
        Task<IEnumerable<ClientResponseDto>> GetAllClientsAsync();
        Task<IEnumerable<ClientResponseDto>> GetActiveClientsAsync();
        Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto clientDto);
        Task UpdateClientAsync(int id, UpdateClientRequestDto clientDto);
        Task DeleteClientAsync(int id);
        Task ToggleClientStatusAsync(int id, bool isActive);

        // Eliminacion logica de un cliente
        Task SoftDeleteClientAsync(int id);
        
    }
}

