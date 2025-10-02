using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador con endpoints para gestionar la carga de paquetes en el sistema de transporte Siltra Bolivia.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PackageLoadController : ControllerBase
    {
        private readonly IPackageLoadService _service;
        private readonly ILogger<PackageLoadController> _logger;

        public PackageLoadController(IPackageLoadService service, ILogger<PackageLoadController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene una carga de paquetes específica por su ID.
        /// </summary>
        /// <param name="id">ID único de la carga de paquetes</param>
        /// <returns> Información completa de la carga de paquetes</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa de una carga de paquetes específica,
        /// incluyendo detalles del paquete, estado actual, ubicación e información de pago.
        /// </remarks>
        /// <response code="200">Carga de paquetes encontrada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<PackageLoadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PackageLoadResponseDto>> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<PackageLoadResponseDto>.SuccessResponse("Carga de paquetes obtenida correctamente", result));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada", id);
                return NotFound(ApiResponse<PackageLoadResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<PackageLoadResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todas las cargas de paquetes.
        /// </summary>
        /// <param name="filter">Criterios de filtrado para la búsqueda</param>
        /// <returns>Lista de cargas de paquetes</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de cargas de paquetes con posibilidad de filtrar por:
        /// - Estado del paquete
        /// - Fechas de creación
        /// - Ubicación
        /// - Cliente específico
        /// - Vehículo asignado
        /// 
        /// Si no se especifican filtros, retorna todas las cargas de paquetes.
        /// </remarks>
        /// <response code="200">Lista de cargas de paquetes obtenida exitosamente</response>
        /// <response code="400">Parámetros de filtrado inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<PackageLoadListItemDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<PackageLoadListItemDto>>> GetAll([FromQuery] PackageLoadFilterDto filter)
        {
            try
            {
                var result = await _service.GetAllAsync(filter);

                if (result == null || !result.Any())
                {
                    return Ok(ApiResponse<IEnumerable<PackageLoadListItemDto>>.SuccessResponse(
                        "No se encontraron cargas de paquetes",
                        Enumerable.Empty<PackageLoadListItemDto>()));
                }

                return Ok(ApiResponse<IEnumerable<PackageLoadListItemDto>>.SuccessResponse(
                    "Cargas de paquetes obtenidas correctamente", result));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación en filtros de búsqueda: {Message}", ex.Message);
                return BadRequest(ApiResponse<IEnumerable<PackageLoadListItemDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las cargas de paquetes");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<PackageLoadListItemDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea una nueva carga de paquetes.
        /// </summary>
        /// <param name="dto">Datos de la carga de paquetes a crear</param>
        /// <response code="201">Carga de paquetes creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<PackageLoadDetailResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PackageLoadDetailResponseDto>> Create([FromQuery] CreatePackageLoadRequestDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Actualiza una carga de paquetes existente.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes a actualizar</param>
        /// <param name="dto">Datos actualizados de la carga de paquetes</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de una carga de paquetes existente.
        /// Solo se actualizan los campos que se envían en el request.
        /// 
        /// **No se puede actualizar si:**
        /// - La carga ya fue asignada a un vehículo
        /// - El paquete ya está en tránsito
        /// - El paquete ya fue entregado
        /// </remarks>
        /// <response code="200">Carga de paquetes actualizada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Update(int id, [FromBody] UpdatePackageLoadRequestDto dto)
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
                return Ok(ApiResponse.SuccessResponse("Carga de paquetes actualizada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar carga de paquetes con ID {PackageLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                   "Operación inválida al actualizar carga de paquetes con ID {PackageLoadId}: {Message}",
                   id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina permanentemente una carga de paquetes del sistema.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="204">Carga de paquetes eliminada exitosamente</response>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente una carga de paquetes del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// - Solo cargas en estado "Pendiente" pueden ser eliminadas permanentemente
        /// - Cargas con vehículo asignado no pueden eliminarse
        /// - Cargas en tránsito no pueden eliminarse
        /// </remarks>
        /// <response code="404">Carga de paquetes no encontrada</response>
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
                return Ok(ApiResponse.SuccessResponse("Carga de paquetes eliminada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar carga de paquetes con ID {PackageLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Asigna un vehículo a una carga de paquetes específica.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de asignación del vehículo</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint asigna un vehículo a una carga de paquetes para su transporte.
        /// - El vehículo debe existir y estar activo
        /// - El conductor debe estar asignado al vehículo
        /// - La carga debe estar en estado "Pendiente" o "Por asignar"
        /// - El vehículo debe tener capacidad para el paquete
        /// </remarks>
        /// <response code="200">Vehículo asignado exitosamente</response>
        /// <response code="400">Datos de asignación inválidos</response>
        /// <response code="404">Carga de paquetes o vehículo no encontrado</response>
        /// <response code="409">No se puede asignar vehículo en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/assign-vehicle")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> AssignVehicle(int id, [FromBody] AssignVehicleToPackageRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponse.ErrorResponse("Datos de asignación inválidos", errors));
                }

                await _service.AssignVehicleAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Vehículo asignado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Recurso no encontrado al asignar vehículo a carga {PackageLoadId}", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al asignar vehículo a carga {PackageLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Operación inválida al asignar vehículo a carga {PackageLoadId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar vehículo a carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza el estado de una carga de paquetes.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de actualización del estado</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza el estado de una carga de paquetes.
        /// **Estados posibles:**
        /// - Pendiente
        /// - Por asignar
        /// - Asignado
        /// - En tránsito
        /// - En reparto
        /// - Entregado
        /// - Cancelado
        /// - Devuelto
        /// **Transiciones válidas:**
        /// - Solo se permiten transiciones específicas entre estados
        /// - Algunos estados requieren información adicional (como motivo de cancelación)
        /// </remarks>
        /// <response code="200">Estado actualizado exitosamente</response>
        /// <response code="400">Datos de estado inválidos</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="409">Transición de estado no permitida</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/update-status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] UpdatePackageStatusRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse.ErrorResponse("Datos de estado inválidos", errors));
                }

                await _service.UpdateStatusAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Estado actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para actualizar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar estado de carga {PackageLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "Transición de estado no permitida para carga {PackageLoadId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Marca una carga de paquetes como pagada.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos del pago</param>
        /// <returns>Resultado de la operación</returns>
        /// /// <remarks>
        /// Este endpoint marca una carga de paquetes como pagada y registra la información del pago.
        /// **Información de pago requerida:**
        /// - Método de pago (Efectivo, Tarjeta, Transferencia)
        /// - Monto pagado
        /// - Fecha de pago
        /// - Referencia o comprobante (opcional)
        /// </remarks>
        /// <response code="200">Carga de paquetes marcada como pagada exitosamente</response>
        /// <response code="400">Datos de pago inválidos</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="409">La carga ya está pagada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/mark-paid")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> MarkAsPaid(int id, [FromBody] MarkPackageAsPaidRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse.ErrorResponse("Datos de pago inválidos", errors));
                }

                await _service.MarkAsPaidAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Carga de paquetes marcada como pagada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para marcar como pagada", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al marcar como pagada carga {PackageLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede marcar como pagada la carga {PackageLoadId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al marcar como pagada la carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza la ubicación de una carga de paquetes.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de la nueva ubicación</param>
        /// <returns>Resultado de la operación</returns>
        /// /// <remarks>
        /// Este endpoint actualiza la ubicación actual de una carga de paquetes en tránsito.
        /// **Requerimientos:**
        /// - La carga debe estar en estado "En tránsito" o "En reparto"
        /// - Se debe proporcionar coordenadas GPS válidas
        /// - Opcionalmente se puede incluir una dirección descriptiva
        /// - Se registra automáticamente la fecha/hora de la actualización
        /// </remarks>
        /// <response code="200">Ubicación actualizada exitosamente</response>
        /// <response code="400">Datos de ubicación inválidos</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="409">No se puede actualizar ubicación en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/update-location")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdateLocation(int id, [FromBody] UpdatePackageLocationRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse.ErrorResponse("Datos de ubicación inválidos", errors));
                }

                await _service.UpdateLocationAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Ubicación actualizada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para actualizar ubicación", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar ubicación de carga {PackageLoadId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede actualizar ubicación de carga {PackageLoadId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar ubicación de carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente un paquete (soft delete).
        /// </summary>
        /// <param name="id">ID del paquete a eliminar lógicamente</param>
        /// <remarks>
        /// Este endpoint marca una carga de paquetes como eliminada sin borrar sus datos de la base de datos.
        /// La carga queda en estado "Eliminada" pero puede ser reactivada posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría.
        /// **Restricciones:**
        /// - Solo cargas en estado "Pendiente" o "Cancelado" pueden ser eliminadas lógicamente
        /// - Cargas con vehículo asignado no pueden eliminarse
        /// </remarks>
        /// <response code="200">Carga de paquetes eliminada lógicamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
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
                return Ok(ApiResponse.SuccessResponse("Carga de paquetes eliminada lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga de paquetes con ID {PackageLoadId} no encontrada para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede eliminar lógicamente la carga {PackageLoadId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente la carga de paquetes con ID {PackageLoadId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}