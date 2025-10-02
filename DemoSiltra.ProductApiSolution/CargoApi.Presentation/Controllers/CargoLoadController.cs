using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar las cargas de transporte de carga.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CargoLoadController : ControllerBase
    {
        private readonly ICargoLoadService _service;
        private readonly ILogger<CargoLoadController> _logger;

        public CargoLoadController(ICargoLoadService service, ILogger<CargoLoadController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene una carga específica por su ID.
        /// </summary>
        /// <param name="id">ID único de la carga</param>
        /// <returns>Información completa de la carga</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa de una carga específica,
        /// incluyendo detalles del vehículo, conductor, fechas y estado actual.
        /// </remarks>
        /// <response code="200">Carga encontrada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CargoLoadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CargoLoadResponseDto>> GetById(int id)
        {
            try
            {
                var entity = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<CargoLoadResponseDto>.SuccessResponse("Carga obtenida correctamente", entity));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada", id);
                return NotFound(ApiResponse<CargoLoadResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CargoLoadResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todas las cargas registradas en el sistema.
        /// </summary>
        /// <returns>Lista de todas las cargas</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todas las cargas registradas en el sistema.
        /// Incluye cargas en todos los estados (Iniciado, Reservado, EnProceso, Terminado, Cancelado).
        /// Si no hay cargas registradas, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Lista de cargas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CargoLoadResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetAll()
        {
            try
            {
                var list = await _service.GetAllAsync();

                if (list == null || !list.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                        "No se encontraron cargas",
                        Enumerable.Empty<CargoLoadResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                    "Cargas obtenidas correctamente", list));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las cargas");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CargoLoadResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todas las cargas asociadas a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <returns>Lista de cargas del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de todas las cargas asignadas a un conductor específico.
        /// Incluye cargas en todos los estados y periodos de tiempo.
        /// Útil para que los conductores vean su historial de cargas asignadas.
        /// </remarks>
        /// <response code="200">Lista de cargas del conductor</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("driver/{driverId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CargoLoadResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetByDriverId(int driverId)
        {
            try
            {
                var list = await _service.GetByDriverIdAsync(driverId);

                if (list == null || !list.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                        "No se encontraron cargas para el conductor especificado",
                        Enumerable.Empty<CargoLoadResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                    "Cargas del conductor obtenidas correctamente", list));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", driverId);
                return NotFound(ApiResponse<IEnumerable<CargoLoadResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cargas para conductor con ID {DriverId}", driverId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CargoLoadResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todas las cargas asociadas a un vehículo específico.
        /// </summary>
        /// <param name="vehicleId">ID del vehículo</param>
        /// <returns>Lista de cargas del vehículo</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de todas las cargas asignadas a un vehículo específico.
        /// Incluye el historial completo de cargas transportadas por el vehículo.
        /// Útil para mantenimiento y seguimiento de utilización de vehículos.
        /// </remarks>
        /// <response code="200">Lista de cargas del vehículo</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("vehicle/{vehicleId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CargoLoadResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetByVehicleId(int vehicleId)
        {
            try
            {
                var list = await _service.GetByVehicleIdAsync(vehicleId);

                if (list == null || !list.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                        "No se encontraron cargas para el vehículo especificado",
                        Enumerable.Empty<CargoLoadResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CargoLoadResponseDto>>.SuccessResponse(
                    "Cargas del vehículo obtenidas correctamente", list));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado", vehicleId);
                return NotFound(ApiResponse<IEnumerable<CargoLoadResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cargas para vehículo con ID {VehicleId}", vehicleId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CargoLoadResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea una nueva carga de transporte.
        /// </summary>
        /// <param name="dto">Datos de la carga a crear</param>
        /// <returns>Carga creada</returns>
        /// <remarks>
        /// Establecer el estado de la carga segun su indice (Iniciado, Reservado, EnProceso, Terminado, Cancelado)
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro de Carga:</h3>
        /// <code>
        /// POST 
        /// {
        ///    "vehicleId": 1,
        ///    "driverId": 1,
        ///    "sharingGroupId": null,
        ///    "isShared": false,
        ///    "cargoType": "Mercancia general",
        ///    "loadCode": "CARGO-001",
        ///    "totalPrice": 500,
        ///    "pricePerKm": 100,
        ///    "serviceType": 2,
        ///    "maxSharingVehicles": 0,
        ///    "deliveryDate": "2025-09-25T13:44:03.533Z",
        ///    "status_Cargo": 0,
        ///    "reservationDate": "2025-09-25T13:44:03.533Z",
        ///    "pickupDatetime": "2025-09-25T13:44:03.533Z",
        ///    "estimatedDuration": 5,
        ///    "isActive": true
        /// }
        /// </code>
        /// 
        /// <h3>Estados de carga disponibles:</h3>
        /// <table border="1">
        /// <tr><th>Valor</th><th>Estado</th><th>Descripción</th></tr>
        /// <tr><td>0</td><td>Iniciado</td><td>Carga creada pero no asignada</td></tr>
        /// <tr><td>1</td><td>Reservado</td><td>Carga reservada para un vehículo</td></tr>
        /// <tr><td>2</td><td>EnProceso</td><td>Carga en proceso de transporte</td></tr>
        /// <tr><td>3</td><td>Terminado</td><td>Carga entregada exitosamente</td></tr>
        /// <tr><td>4</td><td>Cancelado</td><td>Carga cancelada</td></tr>
        /// </table>
        /// 
        /// <h3>Validaciones:</h3>
        /// - El vehículo debe existir y estar activo
        /// - El conductor debe existir y estar activo
        /// - Las fechas deben ser coherentes (reserva ≤ pickup ≤ entrega)
        /// - El código de carga debe ser único
        /// </remarks>
        /// <response code="201">Carga creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Vehículo o conductor no encontrado</response>
        /// <response code="409">El código de carga ya existe</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CargoLoadResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CargoLoadResponseDto>> Create([FromQuery] CreateCargoLoadRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Validación fallida al crear carga: {Errors}",
                        string.Join(", ", errors));

                    return BadRequest(ApiResponse<CargoLoadResponseDto>.ErrorResponse(
                        "Datos de entrada inválidos", errors));
                }

                var entity = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = entity.Id },
                    ApiResponse<CargoLoadResponseDto>.SuccessResponse("Carga creada correctamente", entity));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo o conductor no encontrado al crear carga");
                return NotFound(ApiResponse<CargoLoadResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear carga");
                return BadRequest(ApiResponse<CargoLoadResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear carga: {Message}", ex.Message);
                return Conflict(ApiResponse<CargoLoadResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear carga");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CargoLoadResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza una carga existente.
        /// </summary>
        /// <param name="id">ID de la carga a actualizar</param>
        /// <param name="dto">Datos actualizados de la carga</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de una carga existente.
        /// Solo se actualizan los campos que se envían en el request.
        /// 
        /// **Restricciones:**
        /// - No se puede actualizar una carga que ya está en estado "Terminado"
        /// - No se puede cambiar el vehículo si la carga ya está "EnProceso"
        /// - El código de carga debe mantenerse único
        /// </remarks>
        /// <response code="200">Carga actualizada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="409">No se puede actualizar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateCargoLoadRequestDto dto)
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

                await _service.UpdateAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Carga actualizada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar carga con ID {CargoLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Operación inválida al actualizar carga con ID {CargoLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Cancela una carga existente.
        /// </summary>
        /// <param name="id">ID de la carga a cancelar</param>
        /// <param name="dto">Datos de cancelación</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint cancela una carga existente y registra el motivo de cancelación.
        /// 
        /// **Restricciones:**
        /// - Solo se pueden cancelar cargas en estado "Iniciado" o "Reservado"
        /// - Las cargas "EnProceso" requieren autorización especial
        /// - Las cargas "Terminado" no se pueden cancelar
        /// 
        /// **Campos requeridos en cancelación:**
        /// - Motivo de cancelación
        /// - Observaciones (opcional)
        /// - Usuario que realiza la cancelación
        /// </remarks>
        /// <response code="200">Carga cancelada exitosamente</response>
        /// <response code="400">Datos de cancelación inválidos</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="409">No se puede cancelar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/cancel")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Cancel(int id, [FromBody] CancelCargoLoadRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponse.ErrorResponse("Datos de cancelación inválidos", errors));
                }

                await _service.CancelAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Carga cancelada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada para cancelar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al cancelar carga con ID {CargoLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede cancelar la carga con ID {CargoLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Marca una carga como completada.
        /// </summary>
        /// <param name="id">ID de la carga a completar</param>
        /// <param name="dto">Datos de finalización</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint marca una carga como completada y registra la información de finalización.
        /// 
        /// **Información requerida para completar:**
        /// - Fecha y hora real de entrega
        /// - Observaciones de la entrega
        /// - Estado final del paquete
        /// - Firma del receptor (opcional)
        /// - Evidencia fotográfica (opcional)
        /// </remarks>
        /// <response code="200">Carga completada exitosamente</response>
        /// <response code="400">Datos de finalización inválidos</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="409">No se puede completar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/complete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Complete(int id, [FromBody] CompleteCargoLoadRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponse.ErrorResponse("Datos de finalización inválidos", errors));
                }

                await _service.CompleteAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Carga completada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada para completar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al completar carga con ID {CargoLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede completar la carga con ID {CargoLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al completar carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina permanentemente una carga del sistema (operación administrativa).
        /// </summary>
        /// <param name="id">ID de la carga a eliminar</param>
        /// /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente una carga del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados a la carga.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// 
        /// **Restricciones:**
        /// - Solo cargas en estado "Cancelado" pueden ser eliminadas permanentemente
        /// - Cargas con historial de pagos no pueden eliminarse
        /// - Solo usuarios administrativos pueden realizar esta operación
        /// </remarks>
        /// <response code="200">Carga eliminada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Carga eliminada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar la carga con ID {CargoLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente una carga (soft delete).
        /// </summary>
        /// <param name="id">ID de la carga a eliminar lógicamente</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint marca una carga como eliminada sin borrar sus datos de la base de datos.
        /// La carga queda oculta en el sistema pero puede ser reactivada posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y reportes.
        /// 
        /// **Restricciones:**
        /// - Solo cargas en estado "Cancelado" o "Terminado" pueden ser eliminadas lógicamente
        /// - Cargas con pagos pendientes no pueden eliminarse
        /// </remarks>
        /// <response code="200">Carga eliminada lógicamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Carga eliminada lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {CargoLoadId} no encontrada para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar lógicamente la carga con ID {CargoLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente la carga con ID {CargoLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}