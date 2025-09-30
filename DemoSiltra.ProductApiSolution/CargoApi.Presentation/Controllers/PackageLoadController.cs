using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar la carga de paquetes en el sistema de transporte.
    /// </summary>
    /// <remarks>
    /// Incluye operaciones de creación, actualización, asignación de vehículos, actualización de estado,
    /// seguimiento de ubicación y gestión de pagos para cargas de paquetes.
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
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
        /// <response code="200">Carga de paquetes encontrada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<PackageLoadResponseDto>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene todas las cargas de paquetes.
        /// </summary>
        /// <param name="filter">Criterios de filtrado para la búsqueda</param>
        /// <response code="200">Lista de cargas de paquetes obtenida exitosamente</response>
        /// <response code="400">Parámetros de filtrado inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageLoadListItemDto>>> GetAll([FromQuery] PackageLoadFilterDto filter)
        {
            var result = await _service.GetAllAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva carga de paquetes.
        /// </summary>
        /// <param name="dto">Datos de la carga de paquetes a crear</param>
        /// <response code="201">Carga de paquetes creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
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
        /// <response code="200">Carga de paquetes actualizada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdatePackageLoadRequestDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Elimina permanentemente una carga de paquetes del sistema.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes a eliminar</param>
        /// <response code="204">Carga de paquetes eliminada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Asigna un vehículo a una carga de paquetes específica.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de asignación del vehículo</param>
        /// <response code="200">Vehículo asignado exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de asignación inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/assign-vehicle")]
        public async Task<ActionResult> AssignVehicle(int id, [FromBody] AssignVehicleToPackageRequestDto dto)
        {
            await _service.AssignVehicleAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Actualiza el estado de una carga de paquetes.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de actualización del estado</param>
        /// <response code="200">Estado actualizado exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de estado inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/update-status")]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] UpdatePackageStatusRequestDto dto)
        {
            await _service.UpdateStatusAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Marca una carga de paquetes como pagada.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos del pago</param>
        /// <response code="200">Carga de paquetes marcada como pagada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de pago inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/mark-paid")]
        public async Task<ActionResult> MarkAsPaid(int id, [FromBody] MarkPackageAsPaidRequestDto dto)
        {
            await _service.MarkAsPaidAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Actualiza la ubicación de una carga de paquetes.
        /// </summary>
        /// <param name="id">ID de la carga de paquetes</param>
        /// <param name="dto">Datos de la nueva ubicación</param>
        /// <response code="200">Ubicación actualizada exitosamente</response>
        /// <response code="404">Carga de paquetes no encontrada</response>
        /// <response code="400">Datos de ubicación inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/update-location")]
        public async Task<ActionResult> UpdateLocation(int id, [FromBody] UpdatePackageLocationRequestDto dto)
        {
            await _service.UpdateLocationAsync(id, dto);
            return Ok();
        }

        /// <summary>
        /// Elimina lógicamente un paquete (soft delete).
        /// </summary>
        /// <remarks>
        /// El paquete no se elimina físicamente de la base de datos, solo se marca como eliminada.
        /// </remarks>
        /// <param name="id">ID del paquete a eliminar lógicamente</param>
        /// <response code="200">Paquete legal marcado como eliminada</response>
        /// <response code="404">Paquete legal no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            await _service.SoftDeleteAsync(id);
            return Ok();
        }
    }
}