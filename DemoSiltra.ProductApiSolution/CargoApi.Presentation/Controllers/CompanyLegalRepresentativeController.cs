using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Presentation.Controllers
{
    [Route("[controller]")]
    public class CompanyLegalRepresentativeController : Controller
    {
        private readonly ICompanyLegalRepresentativeService _service;
        private readonly ILogger<CompanyLegalRepresentativeController> _logger;

        public CompanyLegalRepresentativeController(ICompanyLegalRepresentativeService service, ILogger<CompanyLegalRepresentativeController> logger)
        {
            _service = service;
            _logger = logger;
        }
        /// <summary>
        /// Obtiene un representante legal por su ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> GetById(int id)
        {
            try
            {
                var representative = await _service.GetByIdAsync(id);
                return Ok(representative);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante legal con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Obtiene todos los representantes legales.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetAll()
        {
            try
            {
                var representatives = await _service.GetAllAsync();
                return Ok(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los representantes legales");
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Obtiene representantes legales por ID de empresa.
        /// </summary>
        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetByCompanyId(int companyId)
        {
            try
            {
                var representatives = await _service.GetByCompanyIdAsync(companyId);
                return Ok(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales de la compañía {CompanyId}", companyId);
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Crea un nuevo representante legal.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Create([FromBody] CreateCompanyLegalRepresentativeRequestDto dto)
        {
            try
            {
                var representative = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = representative.Id }, representative);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear representante legal");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear representante legal");
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Actualiza un representante legal existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Update(int id, [FromBody] UpdateCompanyLegalRepresentativeRequestDto dto)
        {
            try
            {
                var representative = await _service.UpdateAsync(id, dto);
                return Ok(representative);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar representante legal con ID {Id}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar representante legal con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Elimina un representante legal por su ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar representante legal con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Obtiene representantes legales activos por ID de empresa.
        /// </summary>
        [HttpGet("company/{companyId}/active")]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetActiveByCompanyId(int companyId)
        {
            try
            {
                var representatives = await _service.GetActiveByCompanyIdAsync(companyId);
                return Ok(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales activos de la compañía {CompanyId}", companyId);
                return StatusCode(500, "Error interno del servidor");
            }
        }
        /// <summary>
        /// Obtiene el representante legal principal por ID de empresa.
        /// </summary>
        [HttpGet("company/{companyId}/primary")]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> GetPrimaryByCompanyId(int companyId)
        {
            try
            {
                var primary = await _service.GetPrimaryByCompanyIdAsync(companyId);
                return Ok(primary);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante principal no encontrado para la compañía {CompanyId}", companyId);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante principal de la compañía {CompanyId}", companyId);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}