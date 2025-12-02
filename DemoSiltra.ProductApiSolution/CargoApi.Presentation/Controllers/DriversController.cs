using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using CargoApi.Domain.Enums;
using static CargoApi.Domain.Enums.UserEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador para la gestión de conductores del sistema de transporte Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DriversController : ControllerBase
    {
        private readonly IDriverService _driverService;
        private readonly ILogger<DriversController> _logger;

        public DriversController(IDriverService driverService, ILogger<DriversController> logger)
        {
            _driverService = driverService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los conductores del sistema
        /// </summary>
        /// <returns>Lista de todos los conductores</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los conductores registrados en el sistema.
        /// Incluye información detallada de cada conductor, su usuario asociado y datos de licencia.
        /// Si no hay conductores registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Conductores obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverResponseDto>>>> GetAllDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAllDriversAsync();
                
                if (drivers == null || !drivers.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("No se encontraron conductores", Enumerable.Empty<DriverResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("Conductores obtenidos correctamente", drivers));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los conductores");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<DriverResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un conductor por su ID
        /// </summary>
        /// <param name="id">ID del conductor</param>
        /// <returns>Información completa del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa de un conductor específico,
        /// incluyendo todos los datos del usuario asociado, información de licencia y datos extendidos.
        /// </remarks>
        /// <response code="200">Conductor encontrado exitosamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<DriverResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverResponseDto>>> GetDriverById(int id)
        {
            try
            {
                var driver = await _driverService.GetDriverByIdAsync(id);
                return Ok(ApiResponse<DriverResponseDto>.SuccessResponse("Conductor obtenido correctamente", driver));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", id);
                return NotFound(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<DriverResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un conductor por el ID de usuario
        /// </summary>
        /// <param name="userId">ID del usuario asociado al conductor</param>
        /// <returns>Información del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve la información del conductor basado en el ID de usuario.
        /// Útil para obtener datos del conductor cuando solo se conoce el ID de usuario.
        /// </remarks>
        /// <response code="200">Conductor encontrado exitosamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(ApiResponse<DriverResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverResponseDto>>> GetDriverByUserId(int userId)
        {
            try
            {
                var driver = await _driverService.GetDriverByUserIdAsync(userId);
                return Ok(ApiResponse<DriverResponseDto>.SuccessResponse("Conductor obtenido correctamente", driver));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con UserId {UserId} no encontrado", userId);
                return NotFound(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conductor con UserId {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<DriverResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un conductor por número de licencia
        /// </summary>
        /// <param name="licenseNumber">Número de licencia del conductor</param>
        /// <returns>Información del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve la información de un conductor basado en su número de licencia.
        /// La licencia debe ser única en el sistema y válida según las normas bolivianas.
        /// </remarks>
        /// <response code="200">Conductor encontrado exitosamente</response>
        /// <response code="400">Número de licencia inválido o vacío</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("license/{licenseNumber}")]
        [ProducesResponseType(typeof(ApiResponse<DriverResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverResponseDto>>> GetDriverByLicense(string licenseNumber)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(licenseNumber))
                {
                    return BadRequest(ApiResponse<DriverResponseDto>.ErrorResponse("El número de licencia es requerido"));
                }

                var driver = await _driverService.GetDriverByLicenseAsync(licenseNumber);
                return Ok(ApiResponse<DriverResponseDto>.SuccessResponse("Conductor obtenido correctamente", driver));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con licencia {LicenseNumber} no encontrado", licenseNumber);
                return NotFound(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conductor con licencia {LicenseNumber}", licenseNumber);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<DriverResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene conductores por estado de verificación
        /// </summary>
        /// <param name="status">Estado de verificación del conductor</param>
        /// <returns>Lista de conductores filtrados por estado</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de conductores filtrados por su estado de verificación.
        /// 
        /// **Estados de verificación disponibles:**
        /// - **0 - Pendiente**: Conductor registrado pero sin verificar
        /// - **1 - Aprobado**: Conductor verificado y activo
        /// - **2 - Rechazado**: Conductor rechazado en verificación
        /// - **3 - RequiereCompletaroActulizar**: Conductor suspendido temporalmente
        /// - **4 - Suspendido**: Conductor suspendido temporalmente
        /// </remarks>
        /// <response code="200">Conductores obtenidos exitosamente</response>
        /// <response code="400">Estado de verificación inválido</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverResponseDto>>>> GetDriversByStatus(VerificationStatus status)
        {
            try
            {
                if (!Enum.IsDefined(typeof(VerificationStatus), status))
                {
                    return BadRequest(ApiResponse<IEnumerable<DriverResponseDto>>.ErrorResponse("Estado de verificación inválido"));
                }

                var drivers = await _driverService.GetDriversByStatusAsync(status);
                
                if (drivers == null || !drivers.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("No se encontraron conductores con el estado especificado", Enumerable.Empty<DriverResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("Conductores obtenidos correctamente", drivers));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conductores por estado {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<DriverResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene conductores disponibles para asignación
        /// </summary>
        /// <returns>Lista de conductores disponibles</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de conductores que están disponibles para ser asignados a viajes.
        /// Los conductores deben cumplir con los siguientes criterios:
        /// - Estado activo
        /// - Verificación aprobada
        /// - Sin viajes activos asignados
        /// - Licencia vigente
        /// </remarks>
        /// <response code="200">Conductores disponibles obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("available")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverResponseDto>>>> GetAvailableDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAvailableDriversAsync();
                
                if (drivers == null || !drivers.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("No se encontraron conductores disponibles", Enumerable.Empty<DriverResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<DriverResponseDto>>.SuccessResponse("Conductores disponibles obtenidos correctamente", drivers));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener conductores disponibles");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<DriverResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea un nuevo conductor (completar registro paso 2)
        /// </summary>
        /// <param name="driverDto">Datos del conductor a crear</param>
        /// <returns>Conductor creado</returns>
        /// <remarks>
        /// Este endpoint crea un nuevo conductor en el sistema.
        /// El usuario asociado debe existir previamente y ser de tipo Chofer.
        /// 
        /// **Validaciones:**
        /// - El usuario debe existir en el sistema
        /// - El usuario debe ser de tipo Chofer
        /// - El número de licencia debe ser único en el sistema
        /// - No debe existir otro conductor asociado al mismo usuario
        /// - La categoría de licencia debe ser válida
        /// - Driver type debe ser válido
        /// - Los términos y políticas deben ser aceptados
        /// **Nota**: El conductor se crea con estado "Pendiente" y debe ser verificado por un administrador antes de estar activo.
        /// 
        /// **Ejemplo de solicitud:**
        /// ```json
        /// {
        ///   "userId": 123,
        ///   "licenseNumber": "LIC123456",
        ///   "licenseCategory": "C",
        ///   "driverType": 0, (enum: 0 Independiente, 1 EmpleadoSiltra, 2 Otro)
        ///   "termsAccepted": true,
        ///   "politicsAccepted": true,
        ///   "licenseExpiry": "2025-12-31T23:59:59.999Z",
        ///   "emergencyContactName": "María Pérez",
        ///   "emergencyContactPhone": "+59176543210",
        ///   "salaryPerKm": 2.5,
        ///   "isAvailableForSharing": true
        /// }
        /// ```
        /// **Campos requeridos:**
        /// - UserId
        /// - LicenseNumber
        /// - LicenseCategory
        /// - DriverType (enum: 0 Independiente, 1 EmpleadoSiltra, 2 Otro)
        /// - TermsAccepted
        /// - PoliticsAccepted
        /// - IsAvailableForSharing
        /// **Campos opcionales:**
        /// - LicenseExpiry
        /// - EmergencyContactName
        /// - EmergencyContactPhone
        /// - SalaryPerKm
        /// **Campos con valores por defecto:**
        /// - VerificationStatus: Pendiente
        /// - IsActive: false
        /// - Rating: 0
        /// - TotalTrips: 0
        /// </remarks>
        /// <response code="201">Conductor creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="409">El conductor ya existe para este usuario o licencia duplicada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DriverResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverResponseDto>>> CreateDriver([FromBody] CreateDriverRequestDto driverDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<DriverResponseDto>.ErrorResponse("Datos de entrada inválidos", errors));
                }

                var createdDriver = await _driverService.CreateDriverAsync(driverDto);
                return CreatedAtAction(nameof(GetDriverById), new { id = createdDriver.Id },
                    ApiResponse<DriverResponseDto>.SuccessResponse("Conductor creado correctamente", createdDriver));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario no encontrado al crear conductor");
                return NotFound(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear conductor: {Message}", ex.Message);
                return Conflict(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear conductor");
                return BadRequest(ApiResponse<DriverResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear conductor");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<DriverResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza un conductor existente
        /// </summary>
        /// <param name="id">ID del conductor a actualizar</param>
        /// <param name="driverDto">Datos actualizados del conductor</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de un conductor existente.
        /// Solo se actualizan los campos que se envían en el request.
        /// Los datos del usuario asociado deben actualizarse por separado.
        /// 
        /// **Nota**: El número de licencia no puede ser modificado una vez creado el conductor.
        /// </remarks>
        /// <response code="200">Conductor actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateDriver(int id, [FromBody] UpdateDriverRequestDto driverDto)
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

                await _driverService.UpdateDriverAsync(id, driverDto);
                return Ok(ApiResponse.SuccessResponse("Conductor actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar conductor con ID {DriverId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un conductor permanentemente (operación administrativa)
        /// </summary>
        /// <param name="id">ID del conductor a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un conductor del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados al conductor.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// Solo usuarios administrativos pueden realizar esta operación.
        /// </remarks>
        /// <response code="200">Conductor eliminado exitosamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> DeleteDriver(int id)
        {
            try
            {
                await _driverService.DeleteDriverAsync(id);
                return Ok(ApiResponse.SuccessResponse("Conductor eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Activa o desactiva un conductor
        /// </summary>
        /// <param name="id">ID del conductor</param>
        /// <param name="isActive">Nuevo estado del conductor (true = activo, false = inactivo)</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint permite activar o desactivar un conductor en el sistema.
        /// - **Activo**: El conductor puede ser asignado a viajes
        /// - **Inactivo**: El conductor no puede ser asignado a viajes pero mantiene sus datos
        /// 
        /// Esta operación es reversible y no elimina los datos del conductor.
        /// </remarks>
        /// <response code="200">Estado del conductor cambiado exitosamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/activate")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> ActivateDriver(int id, [FromBody] bool isActive)
        {
            try
            {
                await _driverService.ChangeDriverStatusAsync(id, isActive);
                
                var statusMessage = isActive ? "activado" : "desactivado";
                return Ok(ApiResponse.SuccessResponse($"Conductor {statusMessage} correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado para cambiar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Cambia el estado de verificación de un conductor
        /// </summary>
        /// <param name="id">ID del conductor</param>
        /// <param name="status">Nuevo estado de verificación</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint cambia el estado de verificación de un conductor.
        /// 
        /// **Estados de verificación disponibles:**
        /// - **0 - Pendiente**: Conductor registrado pero sin verificar
        /// - **1 - Aprobado**: Conductor verificado y activo
        /// - **2 - Rechazado**: Conductor rechazado en verificación
        /// - **3 - Suspendido**: Conductor suspendido temporalmente
        /// 
        /// Solo usuarios administrativos pueden realizar esta operación.
        /// </remarks>
        /// <response code="200">Estado de verificación cambiado exitosamente</response>
        /// <response code="400">Estado de verificación inválido</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/verification-status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> ChangeVerificationStatus(int id, [FromBody] VerificationStatus status)
        {
            try
            {
                if (!Enum.IsDefined(typeof(VerificationStatus), status))
                {
                    return BadRequest(ApiResponse.ErrorResponse("Estado de verificación inválido"));
                }

                await _driverService.ChangeVerificationStatusAsync(id, status);
                
                var statusMessage = status switch
                {
                    VerificationStatus.Pendiente => "marcado como pendiente",
                    VerificationStatus.Aprobado => "aprobado",
                    VerificationStatus.Rechazado => "rechazado",
                    _ => "actualizado"
                };
                
                return Ok(ApiResponse.SuccessResponse($"Conductor {statusMessage} correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado para cambiar estado de verificación", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de verificación de conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un conductor de forma lógica (soft delete) con eliminación en cascada
        /// </summary>
        /// <param name="id">ID del conductor</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint marca un conductor como eliminado sin borrar sus datos de la base de datos.
        /// El conductor queda en estado "Eliminado" pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y cumplimiento legal.
        /// - Documentos del conductor (licencias, identificaciones, etc.)
        /// - Vehículos asociados
        /// - Actualiza el estado del usuario a Inactivo
        /// Este endpoint elimina lógicamente un conductor y todas sus relaciones:
        ///**Relaciones afectadas:**
        /// - DriverDocuments → Eliminados lógicamente
        /// - Vehicles → Eliminados lógicamente 
        /// - User → Estado actualizado a Inactivo
        /// </remarks>
        /// <response code="200">Conductor eliminado lógicamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SoftDeleteDriver(int id)
        {
            try
            {
                await _driverService.SoftDeleteDriverAsync(id);
                return Ok(ApiResponse.SuccessResponse("Conductor eliminado lógicamente correctamente en cascada vehiculos y documentos"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} ya está eliminado", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente conductor con ID {DriverId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor durante la eliminación en cascada"));
            }
        }
    }
}