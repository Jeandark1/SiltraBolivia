using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;


namespace CargoApi.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUserRepository _userRepository;

        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        private readonly ILogger<ClientService> _logger;

        public ClientService(IClientRepository clientRepository, IUserRepository userRepository,
         IMapper mapper, ICurrentUserService currentUserService,
          ILogger<ClientService> logger, IUserService userService)
        {
            _clientRepository = clientRepository;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
            _logger = logger;
            _userService = userService;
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
            /*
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
                */
            try
                {
                    _logger.LogInformation("Iniciando eliminación lógica en cascada del cliente {ClientId}", id);

                    // 1. Obtener y validar cliente
                    var client = await _clientRepository.GetByIdAsync(id);
                    if (client == null)
                    {
                        _logger.LogWarning("Cliente con ID {ClientId} no encontrado para eliminación lógica", id);
                        throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");
                    }

                    if (!client.IsActive)
                    {
                        _logger.LogWarning("Cliente con ID {ClientId} ya está eliminado lógicamente", id);
                        throw new InvalidOperationException($"El cliente con ID {id} ya está eliminado");
                    }

                    var currentUserId = _currentUserService.GetCurrentUserId();

                    // 2. Eliminar lógicamente el cliente
                    client.DateDeletionAt = DateTime.UtcNow;
                    client.UserDeletion = currentUserId ?? "system";
                    client.Status = "CLIENTE ELIMINADO LOGICAMENTE";
                    client.IsActive = false;

                    await _clientRepository.UpdateAsync(client);
                    _logger.LogInformation("Cliente {ClientId} marcado como eliminado lógicamente", id);

                    // 3. Eliminación en cascada de relaciones del cliente
                    
                    /*
                    // a) CargoLoads asociados al cliente
                    await SoftDeleteClientCargoLoadsAsync(id, currentUserId);
                    
                    // b) Invoices asociados al cliente  
                    await SoftDeleteClientInvoicesAsync(id, currentUserId);
                    
                    // c) PackageLoads asociados al cliente
                    await SoftDeleteClientPackageLoadsAsync(id, currentUserId);  */

                    // d) Actualizar estado del usuario asociado
                    await _userService.SoftDeleteUserAsync(client.UserId);

                    _logger.LogInformation("Eliminación en cascada completada para el cliente {ClientId}", id);

                }
                catch (KeyNotFoundException ex)
                {
                    _logger.LogWarning(ex, "Cliente no encontrado durante eliminación: {ClientId}", id);
                    throw;
                }
                catch (InvalidOperationException ex)
                {
                    _logger.LogWarning(ex, "Operación inválida durante eliminación del cliente {ClientId}", id);
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, 
                        "Error inesperado durante la eliminación en cascada del cliente {ClientId}", 
                        id);
                    throw new Exception($"Error durante la eliminación del cliente {id}: {ex.Message}", ex);
                }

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