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
    [ApiController]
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
        /// <param name="id">ID del representante legal.</param>
        /// <returns>El representante legal encontrado.</returns>
        /// <response code="200">Retorna el representante legal solicitado.</response>
        /// <response code="404">Si no se encuentra el representante.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <returns>Lista de representantes legales registrados.</returns>
        /// <response code="200">Retorna todos los representantes legales.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Lista de representantes legales asociados a la empresa.</returns>
        /// <response code="200">Retorna los representantes de la empresa.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <param name="dto">Datos del representante legal a crear.</param>
        /// <remarks>
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro del representante legal:</h3>
        /// <code>
        /// POST 
        /// {
        ///    "companyId": 1,
        ///    "fullName": "Juan Perez Mamani",
        ///    "identityNumber": "1234567",
        ///    "position": "CEO/CTO/ODO",
        ///    "contactPhone": "987654321",
        ///    "contactEmail": "user@example.com",
        ///    "isPrimary": true,
        ///    "isActive": true
        /// }
        /// </code>
        /// </remarks>
        /// <returns>El representante legal creado.</returns>
        /// <response code="201">Representante legal creado correctamente.</response>
        /// <response code="400">Error de validación en los datos enviados.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Create([FromQuery] CreateCompanyLegalRepresentativeRequestDto dto)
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
        /// <param name="id">ID del representante legal a actualizar.</param>
        /// <param name="dto">Datos actualizados del representante.</param>
        /// <returns>El representante legal actualizado.</returns>
        /// <response code="200">Representante actualizado correctamente.</response>
        /// <response code="400">Error de validación en los datos enviados.</response>
        /// <response code="404">Si el representante no existe.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Update(int id, [FromQuery] UpdateCompanyLegalRepresentativeRequestDto dto)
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
        /// <param name="id">ID del representante legal a eliminar.</param>
        /// <returns>Confirmación de eliminación.</returns>
        /// <response code="204">Representante eliminado correctamente.</response>
        /// <response code="404">Si el representante no existe.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Lista de representantes legales activos de la empresa.</returns>
        /// <response code="200">Retorna los representantes activos de la empresa.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Representante legal principal de la empresa.</returns>
        /// <response code="200">Retorna el representante principal.</response>
        /// <response code="404">Si no existe representante principal para la empresa.</response>
        /// <response code="500">Error interno del servidor.</response>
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

        /// <summary>
        /// Elimina lógicamente un representante legal de una empresa (soft delete).
        /// </summary>
        /// <remarks>
        /// El representante legal no se elimina físicamente de la base de datos, solo se marca como eliminada.
        /// </remarks>
        /// <param name="id">ID del representante legal a eliminar lógicamente</param>
        /// <response code="200">Representante legal marcado como eliminada</response>
        /// <response code="404">Representante legal no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            await _service.SoftDeleteAsync(id);
            return Ok();
        }
    }
}