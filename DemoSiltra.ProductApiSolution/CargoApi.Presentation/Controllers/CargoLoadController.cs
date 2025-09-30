using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar las cargas de transporte de carga.
    /// </summary>
    /// <remarks>
    /// Incluye operaciones de creación, actualización, cancelación, finalización y consulta de cargas,
    /// así como filtros por conductor y vehículo asociados.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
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
        /// <response code="200">Carga encontrada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<CargoLoadResponseDto>> GetById(int id)
        {
            try
            {
                var entity = await _service.GetByIdAsync(id);
                return Ok(entity);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Carga con ID {Id} no encontrada", id);
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Obtiene todas las cargas registradas en el sistema.
        /// </summary>
        /// <response code="200">Lista de cargas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }

        /// <summary>
        /// Obtiene todas las cargas asociadas a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <response code="200">Lista de cargas del conductor</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetByDriverId(int driverId)
        {
            var list = await _service.GetByDriverIdAsync(driverId);
            return Ok(list);
        }

        /// <summary>
        /// Obtiene todas las cargas asociadas a un vehículo específico.
        /// </summary>
        /// <param name="vehicleId">ID del vehículo</param>
        /// <response code="200">Lista de cargas del vehículo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("vehicle/{vehicleId}")]
        public async Task<ActionResult<IEnumerable<CargoLoadResponseDto>>> GetByVehicleId(int vehicleId)
        {
            var list = await _service.GetByVehicleIdAsync(vehicleId);
            return Ok(list);
        }

        /// <summary>
        /// Crea una nueva carga de transporte.
        /// </summary>
        /// <param name="dto">Datos de la carga a crear</param>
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
        ///    "cargoType": "Merca de la buena",
        ///    "loadCode": "ThisIsNotCocaine003",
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
        /// </remarks>
        /// <response code="201">Carga creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        public async Task<ActionResult<CargoLoadResponseDto>> Create([FromQuery] CreateCargoLoadRequestDto dto)
        {
            var entity = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        /// <summary>
        /// Actualiza una carga existente.
        /// </summary>
        /// <param name="id">ID de la carga a actualizar</param>
        /// <param name="dto">Datos actualizados de la carga</param>
        /// <response code="200">Carga actualizada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateCargoLoadRequestDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Cancela una carga existente.
        /// </summary>
        /// <param name="id">ID de la carga a cancelar</param>
        /// <param name="dto">Datos de cancelación</param>
        /// <response code="200">Carga cancelada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/cancel")]
        public async Task<ActionResult> Cancel(int id, [FromBody] CancelCargoLoadRequestDto dto)
        {
            await _service.CancelAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Marca una carga como completada.
        /// </summary>
        /// <param name="id">ID de la carga a completar</param>
        /// <param name="dto">Datos de finalización</param>
        /// <response code="200">Carga completada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/complete")]
        public async Task<ActionResult> Complete(int id, [FromBody] CompleteCargoLoadRequestDto dto)
        {
            await _service.CompleteAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Elimina permanentemente una carga del sistema.
        /// </summary>
        /// <param name="id">ID de la carga a eliminar</param>
        /// <response code="204">Carga eliminada exitosamente</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Elimina lógicamente una carga (soft delete).
        /// </summary>
        /// <remarks>
        /// La carga no se elimina físicamente de la base de datos, solo se marca como eliminada.
        /// </remarks>
        /// <param name="id">ID de la carga a eliminar lógicamente</param>
        /// <response code="200">Carga marcada como eliminada</response>
        /// <response code="404">Carga no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            await _service.SoftDeleteAsync(id);
            return Ok();
        }
    }
}