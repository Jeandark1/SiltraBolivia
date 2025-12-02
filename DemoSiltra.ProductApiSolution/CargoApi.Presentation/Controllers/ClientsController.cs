using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Common;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoApi.Presentation.Controllers
{

    /// <summary>
    /// Controlador para la gestión de clientes del sistema de transporte Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly ILogger<UsersController> _logger;

        public ClientsController(IClientService clientService, ILogger<UsersController> logger = null)
        {
            _clientService = clientService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los clientes del sistema
        /// </summary>
        /// <returns>Lista de todos los clientes</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los clientes registrados en el sistema.
        /// Incluye información detallada de cada cliente y su usuario asociado.
        /// Si no hay clientes registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Clientes obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClientResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ClientResponseDto>>>> GetAllClients()
        {
            try
            {
                var clients = await _clientService.GetAllClientsAsync();
                
                if (clients == null || !clients.Any())
                {
                    return Ok(ApiResponse<IEnumerable<ClientResponseDto>>.SuccessResponse("No se encontraron clientes", Enumerable.Empty<ClientResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<ClientResponseDto>>.SuccessResponse("Clientes obtenidos correctamente", clients));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los clientes");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<ClientResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un cliente por su ID
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <returns>Información completa del cliente</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa de un cliente específico,
        /// incluyendo todos los datos del usuario asociado y información extendida del cliente.
        /// </remarks>
        /// <response code="200">Cliente encontrado exitosamente</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<ClientResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<ClientResponseDto>>> GetClientById(int id)
        {
            try
            {
                var client = await _clientService.GetClientByIdAsync(id);
                return Ok(ApiResponse<ClientResponseDto>.SuccessResponse("Cliente obtenido correctamente", client));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} no encontrado", id);
                return NotFound(ApiResponse<ClientResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cliente con ID {ClientId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<ClientResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }


        /// <summary>
        /// Obtiene un cliente por el ID de usuario
        /// </summary>
        /// <param name="userId">ID del usuario asociado al cliente</param>
        /// <returns>Información del cliente</returns>
        /// <remarks>
        /// Este endpoint devuelve la información del cliente basado en el ID de usuario.
        /// Útil para obtener datos del cliente cuando solo se conoce el ID de usuario.
        /// </remarks>
        /// <response code="200">Cliente encontrado exitosamente</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(ApiResponse<ClientResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<ClientResponseDto>>> GetClientByUserId(int userId)
        {
            try
            {
                var client = await _clientService.GetClientByUserIdAsync(userId);
                return Ok(ApiResponse<ClientResponseDto>.SuccessResponse("Cliente obtenido correctamente", client));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con UserId {UserId} no encontrado", userId);
                return NotFound(ApiResponse<ClientResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cliente con UserId {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<ClientResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        
        /// <summary>
        /// Obtiene todos los clientes activos
        /// </summary>
        /// <returns>Lista de clientes activos</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de clientes que están actualmente activos en el sistema.
        /// Solo incluye clientes con estado activo y que no han sido eliminados.
        /// </remarks>
        /// <response code="200">Clientes activos obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("active")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ClientResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<ClientResponseDto>>>> GetActiveClients()
        {
            try
            {
                var clients = await _clientService.GetActiveClientsAsync();
                
                if (clients == null || !clients.Any())
                {
                    return Ok(ApiResponse<IEnumerable<ClientResponseDto>>.SuccessResponse("No se encontraron clientes activos", Enumerable.Empty<ClientResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<ClientResponseDto>>.SuccessResponse("Clientes activos obtenidos correctamente", clients));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener clientes activos");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<ClientResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea un nuevo cliente completar registro paso 2
        /// </summary>
        /// <param name="clientDto">Datos del cliente a crear</param>
        /// <returns>Cliente creado</returns>
        /// <remarks>
        /// Este endpoint crea un nuevo cliente en el sistema.
        /// El usuario asociado debe existir previamente y ser de tipo Cliente.
        /// 
        /// **Validaciones:**
        /// - El usuario debe existir en el sistema
        /// - El usuario debe ser de tipo Cliente
        /// - No debe existir otro cliente asociado al mismo usuario
        /// </remarks>
        /// <response code="201">Cliente creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="409">El cliente ya existe para este usuario</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ClientResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<ClientResponseDto>>> CreateClient([FromBody] CreateClientRequestDto clientDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<ClientResponseDto>.ErrorResponse("Datos de entrada inválidos", errors));
                }

                var createdClient = await _clientService.CreateClientAsync(clientDto);
                return CreatedAtAction(nameof(GetClientById), new { id = createdClient.Id },
                    ApiResponse<ClientResponseDto>.SuccessResponse("Cliente creado correctamente", createdClient));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario no encontrado al crear cliente");
                return NotFound(ApiResponse<ClientResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear cliente: {Message}", ex.Message);
                return Conflict(ApiResponse<ClientResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear cliente");
                return BadRequest(ApiResponse<ClientResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear cliente");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<ClientResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }



        /// <summary>
        /// Actualiza un cliente existente
        /// </summary>
        /// <param name="id">ID del cliente a actualizar</param>
        /// <param name="clientDto">Datos actualizados del cliente</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de un cliente existente.
        /// Solo se actualizan los campos que se envían en el request.
        /// Los datos del usuario asociado deben actualizarse por separado.
        /// </remarks>
        /// <response code="200">Cliente actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateClient(int id, [FromBody] UpdateClientRequestDto clientDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse.ErrorResponse("Datos de entrada inválidos", errors));
                }

                await _clientService.UpdateClientAsync(id, clientDto);
                return Ok(ApiResponse.SuccessResponse("Cliente actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} no encontrado para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar cliente con ID {ClientId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar cliente con ID {ClientId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un cliente permanentemente (operación administrativa)
        /// </summary>
        /// <param name="id">ID del cliente a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un cliente del sistema. (ADMINISTRADOR)
        /// Esta operación no se puede deshacer y elimina todos los datos asociados al cliente.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// Solo usuarios administrativos pueden realizar esta operación.
        /// </remarks>
        /// <response code="200">Cliente eliminado exitosamente</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> DeleteClient(int id)
        {
            try
            {
                await _clientService.DeleteClientAsync(id);
                return Ok(ApiResponse.SuccessResponse("Cliente eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar cliente con ID {ClientId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

       /// <summary>
        /// Elimina un cliente de forma lógica (soft delete) y en cascada su usuario asociado
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <returns>Resultado de la operación</returns>
        /// 
        /// - Actualiza el estado del usuario a Inactivo
        /// <remarks>
        /// Este endpoint marca un cliente como eliminado sin borrar sus datos de la base de datos.
        /// El cliente queda en estado "Eliminado" pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría.
        /// La eliminación es reversible y mantiene los datos para auditoría.
        /// </remarks>
        /// <response code="200">Cliente eliminado lógicamente</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="400">El cliente ya esta eliminado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SoftDeleteClient(int id)
        {
            try
            {
                await _clientService.SoftDeleteClientAsync(id);
                return Ok(ApiResponse.SuccessResponse("Cliente eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} ya está eliminado", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente cliente con ID {ClientId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor durante la eliminación en cascada"));
            }
        }

        /// <summary>
        /// Cambia el estado activo/inactivo de un cliente
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <param name="isActive">Nuevo estado del cliente (true = activo, false = inactivo)</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint permite activar o desactivar un cliente en el sistema.
        /// - **Activo**: El cliente puede realizar operaciones en el sistema
        /// - **Inactivo**: El cliente no puede realizar operaciones pero mantiene sus datos
        /// 
        /// Esta operación es reversible y no elimina los datos del cliente.
        /// </remarks>
        /// <response code="200">Estado del cliente cambiado exitosamente</response>
        /// <response code="400">Estado inválido</response>
        /// <response code="404">Cliente no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> ToggleClientStatus(int id, [FromBody] bool isActive)
        {
            try
            {
                await _clientService.ToggleClientStatusAsync(id, isActive);
                
                var statusMessage = isActive ? "activado" : "desactivado";
                return Ok(ApiResponse.SuccessResponse($"Cliente {statusMessage} correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cliente con ID {ClientId} no encontrado para cambiar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de cliente con ID {ClientId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}