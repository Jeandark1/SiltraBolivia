using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using Microsoft.IdentityModel.Tokens;

namespace CargoApi.Presentation.Controllers
{

    /// <summary>
    /// Controlador para la gestión de usuarios del sistema
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene un usuario por su ID
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <returns>Información completa del usuario</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa del usuario, incluyendo detalles adicionales. 
        /// </remarks>
        /// <response code="200">Usuario encontrado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// 
        /// <example>
        /// GET /api/Users/1
        /// </example>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUserById(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                return Ok(ApiResponse<UserResponseDto>.SuccessResponse("Usuario obtenido correctamente", user));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado", id);
                return NotFound(ApiResponse<UserResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse<UserResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un usuario por su email
        /// </summary>
        /// <param name="email">Email del usuario</param>
        /// <returns>Información del usuario</returns>
        /// <remarks> Este endpoint devuelve la información del usuario basado en su email.</remarks>
        /// <response code="200">Usuario encontrado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// GET /api/Users/email/juan.perez@email.com
        /// </example>

        [HttpGet("email/{email}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUserByEmail(string email)
        {
            try
            {
                var user = await _userService.GetUserByEmailAsync(email);
                return Ok(ApiResponse<UserResponseDto>.SuccessResponse("Usuario obtenido correctamente", user));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con email {Email} no encontrado", email);
                return NotFound(ApiResponse<UserResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario con email {Email}", email);
                return StatusCode(500, ApiResponse<UserResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios con detalles completos
        /// </summary>
        /// <returns>Lista de todos los usuarios</returns>
        /// <remarks> Este endpoint devuelve una lista de todos los usuarios con su información completa.</remarks>
        /// <response code="200">Usuarios obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// GET /api/Users
        /// </example>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponseDto>>>> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersWithDetailsAsync();
                if (users == null || !users.Any())
                {
                    return Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse("No se encontraron usuarios", users));
                }
                return Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse("Usuarios obtenidos correctamente", users));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los usuarios");
                return StatusCode(500, ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }



        /// <summary>
        /// Obtiene un usuario por su External ID con todos los detalles
        /// </summary>
        /// <param name="externalId">External ID del usuario</param>
        /// <returns>Usuario con información completa</returns>
        /// <remarks> Este endpoint devuelve la información completa del usuario basado en su External ID.</remarks>
        /// <response code="200">Usuario encontrado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// GET /api/Users/external/12345
        /// </example>
        /// 
        [HttpGet("external/{externalId}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUserByExternalWithDetailsIdAsync(int externalId)
        {
            try
            {
                var user = await _userService.GetUserByExternalWithDetailsIdAsync(externalId);
                return Ok(ApiResponse<UserResponseDto>.SuccessResponse("Usuario obtenido correctamente", user));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con External ID {ExternalId} no encontrado", externalId);
                return NotFound(ApiResponse<UserResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuario con External ID {ExternalId}", externalId);
                return StatusCode(500, ApiResponse<UserResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }


        /// <summary>
        /// Obtiene usuarios por estado general
        /// </summary>
        /// <param name="status">Estado del usuario (0 = Pendiente, 1 = Activo, 2 = Inactivo, 3 = Eliminado)</param>
        /// <returns>Lista de usuarios filtrados por estado</returns>
        /// <remarks> Este endpoint devuelve una lista de usuarios filtrados por su estado general.</remarks>
        /// <response code="200">Usuarios obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// GET /api/Users/status/1
        /// </example>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponseDto>>>> GetUsersByStatus(UserStatus status)
        {
            try
            {
                var users = await _userService.GetUsersByStatusWithDetailsAsync(status);
                return Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse("Usuarios obtenidos correctamente", users));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios por estado {Status}", status);
                return StatusCode(500, ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea un nuevo usuario (Fase 1 - Registro básico)
        /// </summary>
        /// <param name="userDto">Datos del usuario a crear</param>
        /// <returns>Usuario creado</returns>
        /// <remarks> Este endpoint crea un nuevo usuario con los datos proporcionados. 
        ///  
        /// </remarks>
        /// <response code="201">Usuario creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="409">El usuario ya existe</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// POST /api/Users
        /// {
        ///   "externalUserId": 12345,
        ///   "name": "Juan",
        ///   "fSurname": "Pérez",
        ///   "mSurname": "Gómez",
        ///   "email": "juan.perez@email.com",
        ///   "phone": "+59171234567",
        ///   "address": "Calle Falsa 123",
        ///   "identityNumber": "1234567ABC",
        ///   "birthDate": "1990-01-01",
        ///  "nationality": "Boliviana",
        ///  "position": "Gerente" 
        /// }   el campo "position": "Gerente" (solo si es empresa) or null (si es chofer o cliente)
        /// </example>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> CreateUser([FromBody] CreateUserRequestDto userDto)
        {
            try
            {
                var createdUser = await _userService.CreateUserAsync(userDto);
                return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id },
                    ApiResponse<UserResponseDto>.SuccessResponse("Usuario creado correctamente", createdUser));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error al crear usuario: {Message}", ex.Message);
                return Conflict(ApiResponse<UserResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear usuario");
                return StatusCode(500, ApiResponse<UserResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza un usuario existente
        /// </summary>
        /// <param name="id">ID del usuario a actualizar</param>
        /// <param name="userDto">Datos actualizados del usuario</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint actualiza los datos de un usuario existente con la información proporcionada. </remarks>
        /// <response code="200">Usuario actualizado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PUT /api/Users/1
        /// {
        ///   "name": "Juan",
        ///   "fSurname": "Pérez",
        ///   "mSurname": "Gómez",
        ///   "email": "juan.perez@email.com",
        ///   "phone": "+59171234567",
        ///   "address": "Calle Falsa 123",
        ///   "birthDate": "1990-01-01",
        ///   "nationality": "Boliviana",
        ///   "position": "Gerente" (solo si es empresa) or null (si es chofer o cliente)
        /// }
        /// </example>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateUser(int id, [FromBody] UpdateUserRequestDto userDto)
        {
            try
            {
                await _userService.UpdateUserAsync(id, userDto);
                return Ok(ApiResponse.SuccessResponse("Usuario actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un usuario permanentemente (administrativo)
        /// </summary>
        /// <param name="id">ID del usuario a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint elimina permanentemente un usuario del sistema. (administrador) </remarks>
        /// <response code="200">Usuario eliminado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// DELETE /api/Users/1
        /// </example>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUserAsync(id);
                return Ok(ApiResponse.SuccessResponse("Usuario eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un usuario de forma lógica (soft delete)
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint marca un usuario como eliminado sin borrar sus datos de la base de datos. </remarks>
        /// <response code="200">Usuario eliminado lógicamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PATCH /api/Users/1/soft-delete
        /// </example>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult<ApiResponse>> SoftDeleteUser(int id)
        {
            try
            {
                await _userService.SoftDeleteUserAsync(id);
                return Ok(ApiResponse.SuccessResponse("Usuario eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Cambia el estado de un usuario
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="status">Nuevo estado (0 = Pendiente, 1 = Activo, 2 = Inactivo, 3 = Eliminado)</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint cambia el estado general de un usuario. </remarks>
        /// <response code="200">Estado cambiado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PATCH /api/Users/1/status
        /// 1
        /// </example>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<ApiResponse>> ChangeUserStatus(int id, [FromBody] UserStatus status)
        {
            try
            {
                await _userService.ChangeUserStatusAsync(id, status);
                return Ok(ApiResponse.SuccessResponse("Estado de usuario cambiado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para cambiar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

       /// <summary>
        /// Completa el registro de un usuario fase2 de acuerdo su tipo ( Cliente, Chofer, Empresa) 
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="registrationDto">Datos para completar el registro</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint completa el registro de un usuario existente con información adicional según su tipo (Cliente, Chofer, Empresa). </remarks>
        /// <response code="200">Registro completado exitosamente</response>
        /// <response code="400">Tipo de usuario inválido</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// POST /api/Users/1/complete-registration  (chofer)
        /// {
        ///   "userType": "Chofer",
        ///   "driverType": "Independiente",
        ///   "termsAccepted": true,
        ///   "politicsAccepted": true,
        ///   "licenseNumber": "LIC123456",
        ///   "licenseCategory": "C",
        ///   "licenseExpiry": "2025-09-12T00:20:05.231Z",
        ///   "emergencyContactName": "María Pérez",
        ///   "emergencyContactPhone": "+59176543210"
        /// }
        /// POST /api/Users/1/complete-registration  (cliente)
        /// {
        ///   "userType": "Cliente",   
        ///  "termsAccepted": true,
        ///   "politicsAccepted": true,
        ///  }
        /// POST /api/Users/1/complete-registration  (empresa)
        /// {
        ///  "userType": "Empresa",
        ///  "termsAccepted": true,
        ///  "politicsAccepted": true,
        ///  "companyName": "pepsi",
        ///  "comercialName": "pepsi",
        ///  "nitId": "3215645465",
        ///  "seprecRegistration": "dolaricjnses",
        ///  "companyType": "entregas",
        ///  "mainActivity": "refrescos",
        ///  "legalAddress": "av siempre viva",
        ///  "operatingCities": "la paz, cochabamba, santa cruz",
        ///  "officePhone": "879651",
        ///  "corporateEmail": "pepsi@gmail.com",
        ///  "website": "pepsi.com"
        /// }
        /// </example>
        [HttpPost("{id}/complete-registration")]
        
        public async Task<ActionResult<ApiResponse>> CompleteRegistration(int id, [FromBody] CompleteRegistrationRequestDto registrationDto)
        {
            try
            {
                await _userService.CompleteRegistrationAsync(id, registrationDto.UserType, registrationDto);
                return Ok(ApiResponse.SuccessResponse("Registro completado correctamente"));
                
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para completar registro", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Tipo de usuario inválido para completar registro");
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al completar registro de usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }


        /// <summary>
        /// Cambia el tipo de usuario
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="userType">Nuevo tipo de usuario (0 = Indefinido, 1 = Cliente, 2 = Chofer, 3 = Empresa)</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint cambia el tipo de un usuario existente. </remarks>
        /// <response code="200">Tipo de usuario cambiado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PATCH /api/Users/1/usertype
        /// 2
        /// </example>
        [HttpPatch("{id}/usertype")]  
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> updateUserType(int id, [FromBody] UserType userType)
        {
            try
            {
                await _userService.UpdateUserType(id, userType);
                return Ok(ApiResponse.SuccessResponse("Estado de usuario cambiado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario con ID {UserId} no encontrado para cambiar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de usuario con ID {UserId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}