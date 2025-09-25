using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.DocumentEnums;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar el catálogo de Documentos de Vehículos.
    /// </summary>
    /// <remarks>
    /// Incluye operaciones de creación, actualización, eliminación, filtros de tipo de documentos.
    /// (RUAT, TituloPropiedad, CartaAlguiler, SOAT, ITV, PolizaSeguro, Fotografias, Otro).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleDocumentController : ControllerBase
    {
        private readonly IVehicleDocumentService _service;
        private readonly ILogger<VehicleDocumentController> _logger;

        public VehicleDocumentController(IVehicleDocumentService service, ILogger<VehicleDocumentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene un documento de vehiculo por su ID
        /// </summary>
        /// <remarks>
        /// Retorna la informacion detallada de un documento especifico asociado a un vehiculo 
        /// </remarks>
        /// <param name="id">ID unico del documento</param>
        /// <response code="200">Documento encontrado</response>
        /// <response code="404">Documento no existente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleDocumentResponseDto>> GetById(int id)
        {
            try
            {
                var doc = await _service.GetByIdAsync(id);
                return Ok(doc);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento de vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene todos los documentos de vehículos registrados.
        /// </summary>
        /// <remarks>
        /// Retorna la lista completa de documentos de todos los vehículos.
        /// </remarks>
        /// <response code="200">Listado de documentos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleDocumentResponseDto>>> GetAll()
        {
            try
            {
                var docs = await _service.GetAllAsync();
                return Ok(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos de vehículos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene todos los documentos asociados a un vehículo específico.
        /// </summary>
        /// <param name="vehicleId">ID del vehículo</param>
        /// <response code="200">Documentos encontrados</response>
        /// <response code="404">No se encontraron documentos para ese vehículo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("vehicle/{vehicleId}")]
        public async Task<ActionResult<IEnumerable<VehicleDocumentResponseDto>>> GetByVehicleId(int vehicleId)
        {
            try
            {
                var docs = await _service.GetByVehicleIdAsync(vehicleId);
                return Ok(docs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos del vehículo con ID {VehicleId}", vehicleId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Crea un nuevo documento para un vehículo.
        /// </summary>
        /// <param name="dto">Datos del documento a registrar</param>
        /// <response code="201">Documento creado correctamente</response>
        /// <response code="400">Error de validación en los datos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        public async Task<ActionResult<VehicleDocumentResponseDto>> Create([FromBody] CreateVehicleDocumentRequestDto dto)
        {
            try
            {
                var doc = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = doc.Id }, doc);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear documento de vehículo");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento de vehículo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza un documento de vehículo existente.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos actualizados del documento</param>
        /// 
        /// <response code="200">Documento actualizado correctamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateVehicleDocumentRequestDto dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documento de vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina un documento de vehículo de forma permanente.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <response code="204">Documento eliminado correctamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento de vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina lógicamente un documento de vehículo.
        /// </summary>
        /// <remarks>
        /// El documento no se borra físicamente de la base de datos, solo cambia su estado a eliminado.
        /// </remarks>
        /// <param name="id">ID del documento</param>
        /// <response code="200">Documento marcado como eliminado</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente documento de vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}