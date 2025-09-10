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
        /// Obtiene todos los documentos de vehiculos registrados
        /// </summary>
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
        /// Obtiene un documento de vehiculo por su ID
        /// </summary>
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
        /// Crea un nuevo documento de vehiculo
        /// </summary>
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
        /// Actualiza un documento de vehiculo existente
        /// </summary>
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
        /// Elimina un documento de vehiculo existente
        /// </summary>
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
        /// Elimina logicamente un documento de vehiculo existente
        /// </summary>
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