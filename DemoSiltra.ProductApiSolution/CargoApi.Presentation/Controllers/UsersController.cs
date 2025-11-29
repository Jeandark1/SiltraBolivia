using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using Microsoft.IdentityModel.Tokens;
using CargoApi.Application.DTOs.Templates;

namespace CargoApi.Presentation.Controllers
{

    /// <summary>
    /// Controlador para la gestión de usuarios del sistema de transporte Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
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
        /// Este endpoint devuelve la información completa del usuario, incluyendo detalles adicionales 
        /// según su tipo (Cliente, Chofer, Empresa) con toda la información extendida.
        /// </remarks>
        /// <response code="200">Usuario encontrado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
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
        /// <remarks> 
        /// Este endpoint devuelve la información del usuario basado en su email.
        /// El email debe estar en formato válido y el usuario debe existir en el sistema.
        /// </remarks>
        /// <response code="200">Usuario encontrado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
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
        /// Obtiene todos los usuarios con detalles completos (con paginacion)
        /// </summary>
        /// <returns>Lista de todos los usuarios</returns>
        /// <remarks> 
        /// Este endpoint devuelve una lista de todos los usuarios con su información completa.
        /// Incluye datos extendidos según el tipo de usuario (Cliente, Chofer, Empresa).
        /// Si no hay usuarios registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Usuarios obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResultDto<UserResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<PagedResultDto<UserResponseDto>>>> GetAllUsers( [FromQuery] PaginationQueryDto query )
        //public async Task<ActionResult<ApiResponse<IEnumerable<UserResponseDto>>>> GetAllUsers()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<PagedResultDto<UserResponseDto>>.ErrorResponse("Parámetros de consulta inválidos", errors));
                }
                
            // Validar parámetros de paginación
            if (query.Page < 1)
                return BadRequest(ApiResponse<PagedResultDto<UserResponseDto>>.ErrorResponse("El número de página debe ser mayor a 0"));

            if (query.PageSize < 1 || query.PageSize > 100)
                return BadRequest(ApiResponse<PagedResultDto<UserResponseDto>>.ErrorResponse("El tamaño de página debe estar entre 1 y 100"));

            var pagedUsers = await _userService.GetAllUsersWithDetailsAsync(query);
            
            if (pagedUsers == null || !pagedUsers.Items.Any())
            {
                return Ok(ApiResponse<PagedResultDto<UserResponseDto>>.SuccessResponse(
                    "No se encontraron usuarios", 
                    new PagedResultDto<UserResponseDto> 
                    { 
                        Items = Enumerable.Empty<UserResponseDto>(),
                        TotalCount = 0,
                        Page = query.Page.GetValueOrDefault(1),
                        PageSize = query.PageSize.GetValueOrDefault(10)
                    })
                );
            }

        return Ok(ApiResponse<PagedResultDto<UserResponseDto>>.SuccessResponse(
            "Usuarios obtenidos correctamente", 
            pagedUsers)
        );}
        catch (Exception ex)
        {
        _logger.LogError(ex, "Error al obtener todos los usuarios");
        return StatusCode(StatusCodes.Status500InternalServerError, 
            ApiResponse<PagedResultDto<UserResponseDto>>.ErrorResponse("Error interno del servidor"));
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
        /// Obtiene lista de usuarios por estado general
        /// </summary>
        /// <param name="status">Estado del usuario (0 = Pendiente, 1 = Activo, 2 = Inactivo, 3 = Suspendido, 4 = Rechazado, 5 = Eliminado )</param>
        /// <returns>Lista de usuarios filtrados por estado</returns>
        /// <remarks> 
        /// Este endpoint devuelve una lista de usuarios filtrados por su estado general.
        /// 
        /// **Estados disponibles:**
        /// - **0 - Pendiente**: Usuario registrado pero sin completar información
        /// - **1 - Activo**: Usuario activo y operativo
        /// - **2 - Inactivo**: Usuario temporalmente desactivado
        /// - **3 - Suspendido**: Usuario suspendido por incumplimiento de normas
        /// - **4 - Rechazado**: Usuario rechazado por el administrador
        /// - **5 - Eliminado**: Usuario marcado como eliminado (soft delete)
        /// </remarks>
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
        /// <remarks> Este endpoint crea un nuevo usuario con los datos proporcionados (Fase 1 del registro).
        /// Después de crear el usuario básico, se debe completar el registro según el tipo de usuario.
        /// **Notas importantes:**
        /// - El campo `position` es obligatorio solo para usuarios de tipo Empresa
        /// - El `externalUserId` debe ser único en el sistema
        /// - El email debe tener formato válido
        /// </remarks>
        /// <response code="201">Usuario creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="409">El usuario ya existe</response>
        /// <response code="500">Error interno del servidor</response>
        /// <remarks>
        /// <h2>POST /api/Users</h2>
        /// 
        /// <h3>1. Cuerpo:</h3>
        /// 
        /// <code>
        ///  {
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
        ///
        /// </code>
        /// </remarks>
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
        /// <remarks> Este endpoint actualiza los datos de un usuario existente con la información proporcionada. 
        /// Solo se actualizan los campos que se envían en el request.
        /// **Nota sobre el campo position:**
        /// - Para usuarios Empresa: campo obligatorio
        /// - Para usuarios Cliente/Chofer: puede ser null
        /// </remarks>
        /// <remarks>
        /// <h2>PUT /api/Users/1</h2>
        /// 
        /// <code>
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
        /// </code>
        /// </remarks>
        /// <response code="200">Usuario actualizado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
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
        /// Elimina un usuario permanentemente (operación administrativo)
        /// </summary>
        /// <param name="id">ID del usuario a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> Este endpoint elimina permanentemente un usuario del sistema. (administrador) 
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un usuario del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados al usuario.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// </remarks>
        /// <response code="200">Usuario eliminado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// DELETE /api/Users/1
        /// </example>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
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
        /// <remarks> 
        /// Este endpoint marca un usuario como eliminado sin borrar sus datos de la base de datos.
        /// El usuario queda en estado "Eliminado" pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría.
        /// </remarks>
        /// <response code="200">Usuario eliminado lógicamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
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
        /// <param name="status">Nuevo estado (0 = Pendiente, 1 = Activo, 2 = Inactivo, 3 = Suspendido, 4 = Rechazado, 5 = Eliminado )</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks> 
        /// Este endpoint cambia el estado general de un usuario.
        /// **Transiciones de estado permitidas:**
        /// - Pendiente  (solo administradores)
        /// - Activo  (solo administradores)
        /// - Inactivo  (solo administradores)
        /// - Suspendido  (solo administradores)
        /// - Rechazado  (solo administradores)
        /// - Eliminado  (solo administradores)
        /// </remarks>
        /// <response code="200">Estado cambiado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PATCH /api/Users/1/status
        /// 1
        /// </example>
        [HttpPatch("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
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
        /// Completa el registro de un usuario fase2 de acuerdo su tipo (Cliente, Chofer, Empresa)
        /// </summary>
        /// <param name="id">ID del usuario</param>
        /// <param name="registrationDto">Datos para completar el registro</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro de Cliente: </h3>
        /// <code>
        /// POST /api/Users/1/complete-registration  
        /// {
        ///   "userType": "Cliente",
        ///   "termsAccepted": true,
        ///   "politicsAccepted": true
        /// }
        /// </code>
        /// 
        /// <h1> : </h1>
        /// <h2> : </h2>
        /// <h3> : </h3>
        /// 
        /// <h3>2. Registro de Chofer:</h3>
        /// 
        /// <code>
        /// POST /api/Users/1/complete-registration
        /// {
        ///   "userType": "Chofer",
        ///   "driverType": "Independiente",
        ///   "termsAccepted": true,
        ///   "politicsAccepted": true,
        ///   "licenseNumber": "LIC123456",
        ///   "licenseCategory": "C",
        ///   "licenseExpiry": "2025-12-31T23:59:59.999Z",
        ///   "emergencyContactName": "María Pérez",
        ///   "emergencyContactPhone": "+59176543210"
        /// }
        /// </code>
        ///
        /// <h3>3. Registro de Empresa:</h3>
        /// <code>
        /// POST /api/Users/1/complete-registration
        /// {
        ///   "userType": "Empresa",
        ///   "termsAccepted": true,
        ///   "politicsAccepted": true,
        ///   "companyName": "Pepsi Bolivia S.A.",
        ///   "comercialName": "Pepsi",
        ///   "nitId": "1234567890123",
        ///   "seprecRegistration": "SR-2024-001",
        ///   "companyType": "Sociedad Anónima",
        ///   "mainActivity": "Producción y distribución de bebidas",
        ///   "legalAddress": "Av. Siempre Viva 123, La Paz",
        ///   "operatingCities": "La Paz, Cochabamba, Santa Cruz",
        ///   "officePhone": "+59122784561",
        ///   "corporateEmail": "contacto@pepsi.bo",
        ///   "website": "https://www.pepsi.bo"
        /// }
        /// </code>
        /// 
        /// <h3>Parámetros requeridos por tipo:</h3>
        /// <table border="1">
        /// <tr><th>Tipo</th><th>Campos requeridos</th><th>Campos opcionales</th></tr>
        /// <tr><td>Cliente</td><td>userType, termsAccepted</td><td>politicsAccepted</td></tr>
        /// <tr><td>Chofer</td><td>userType, termsAccepted, licenseNumber, licenseCategory, driverType, politicsAccepted, licenseExpiry, emergencyContactPhone</td><td> emergencyContactName </td></tr>
        /// <tr><td>Empresa</td><td>userType, termsAccepted, companyName, nitId, legalAddres, politicsAccepted, comercialName, seprecRegistration, companyType, mainActivity, officePhone, corporateEmail</td><td> operatingCities, , website</td></tr>
        /// </table>
        /// </remarks>
        /// <response code="200">Registro completado exitosamente</response>
        /// <response code="400">Tipo de usuario inválido o datos incorrectos</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("{id}/complete-registration")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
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
        /// <remarks> 
        /// Este endpoint cambia el tipo de un usuario existente.
        /// 
        /// **Tipos de usuario disponibles:**
        /// - **0 - Indefinido**: Usuario sin tipo asignado (estado inicial)
        /// - **1 - Cliente**: Usuario que utiliza los servicios de transporte
        /// - **2 - Chofer**: Conductor que presta servicios de transporte
        /// - **3 - Empresa**: Empresa transportista que gestiona conductores y vehículos
        /// 
        /// ⚠️ **Nota**: Cambiar el tipo de usuario puede requerir información adicional específica. (administrador de sistemas)
        /// </remarks>
        /// <response code="200">Tipo de usuario cambiado exitosamente</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// PATCH /api/Users/1/usertype
        /// 2
        /// </example>
        [HttpPatch("{id}/usertype")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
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