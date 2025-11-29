using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;


namespace CargoApi.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public ClientService(IClientRepository clientRepository, IUserRepository userRepository, IMapper mapper, ICurrentUserService currentUserService)
        {
            _clientRepository = clientRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<ClientResponseDto> GetClientByIdAsync(int id)
        {
            var client = await _clientRepository.GetWithUserDetailsAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task<ClientResponseDto> GetClientByUserIdAsync(int userId)
        {
            var client = await _clientRepository.GetByUserIdAsync(userId);
            if (client == null)
                throw new KeyNotFoundException($"Cliente con UserId {userId} no encontrado");

            // Cargar detalles del usuario
            client = await _clientRepository.GetWithUserDetailsAsync(client.Id);
            return _mapper.Map<ClientResponseDto>(client);
        }

        public async Task<IEnumerable<ClientResponseDto>> GetAllClientsAsync()
        {
            var clients = await _clientRepository.GetAllWithUserDetailsAsync();
            return _mapper.Map<IEnumerable<ClientResponseDto>>(clients);
        }

        public async Task<IEnumerable<ClientResponseDto>> GetActiveClientsAsync()
        {
            var clients = await _clientRepository.GetActiveClientsAsync();
            
            // Cargar detalles de usuario para cada cliente
            var clientsWithDetails = new List<DataClient>();
            foreach (var client in clients)
            {
                var clientWithDetails = await _clientRepository.GetWithUserDetailsAsync(client.Id);
                clientsWithDetails.Add(clientWithDetails);
            }

            return _mapper.Map<IEnumerable<ClientResponseDto>>(clientsWithDetails);
        }

        public async Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto clientDto)
        {
            // Validar datos de entrada
            if (clientDto == null)
                    throw new ArgumentNullException(nameof(clientDto)); 

            if (!clientDto.TermsAccepted && !clientDto.PoliticsAccepted)
                    throw new ValidationException("Debe aceptar los términos y condiciones y politicas de privacidad");


            // Verificar si el usuario existe usando el repositorio general
            var user = await _userRepository.GetByIdAsync(clientDto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {clientDto.UserId} no encontrado");

            // Verificar si ya existe un cliente para este usuario
            var existingClient = await _clientRepository.FirstOrDefaultAsync(
                c => c.UserId == clientDto.UserId
             ); 
           // var existingClient = await _clientRepository.GetByUserIdAsync(clientDto.UserId);
            
            if (existingClient != null)
                throw new InvalidOperationException("Ya existe un cliente registrado para este usuario");

            var currentUserId = _currentUserService.GetCurrentUserId(); // usuario que realiza la acción
            
            var client = _mapper.Map<DataClient>(clientDto);
            client.TermsAcceptedDate = DateTime.UtcNow;
            client.IsActive = true;
            client.Status = "CREADO Y ACTIVO";
            client.UserRegistry = currentUserId ?? "system";
            client.CreatedAt = DateTime.UtcNow;  

            // usar  addasync del repositorio
            var createdClient = await _clientRepository.AddAsync(client);
            
            // Cargar detalles del usuario para la respuesta
            createdClient = await _clientRepository.GetWithUserDetailsAsync(createdClient.Id);
            return _mapper.Map<ClientResponseDto>(createdClient);
        }

        public async Task UpdateClientAsync(int id, UpdateClientRequestDto clientDto)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            client.UserModification = currentUserId ?? "system";
            client.UpdatedAt = DateTime.UtcNow;
            client.Status = "ACTUALIZADO";

            _mapper.Map(clientDto, client);
            await _clientRepository.UpdateAsync(client);
        }

        public async Task DeleteClientAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

            var result = await _clientRepository.DeleteAsync(client);
            if (!result)
                throw new InvalidOperationException("No se pudo eliminar el cliente");
        }

        // Eliminar cliente de forma lógica (soft delete)
        public async Task SoftDeleteClientAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"cliente con ID {id} no encontrado");

            var currentUserId = _currentUserService.GetCurrentUserId();// usuario que realiza la acción

            client.DateDeletionAt = DateTime.UtcNow;
            client.UserDeletion = currentUserId ?? "system";
            client.IsActive = false;
            client.Status = "ELIMINADO LOGICAMENTE";

            var success = await _clientRepository.SoftDeleteClientAsync(id);

            if (!success)
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
        }



        // Nuevo método para activar/desactivar un cliente
        public async Task ToggleClientStatusAsync(int id, bool isActive)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

            client.IsActive = isActive;
            await _clientRepository.UpdateAsync(client);
        }
    }
}