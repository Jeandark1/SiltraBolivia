using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyDocumentsController : ControllerBase
    {
        private readonly ICompanyDocumentService _service;
        private readonly ILogger<CompanyDocumentsController> _logger;

        public CompanyDocumentsController(ICompanyDocumentService service, ILogger<CompanyDocumentsController> logger)
        {
            _service = service;
            _logger = logger;
        }
        /// <summary>
        /// Obtiene un documento de empresa por su ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CompanyDocumentResponseDto>>> GetById(int id)
        {
            try
            {
                var doc = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<CompanyDocumentResponseDto>.SuccessResponse("Documento obtenido correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse<CompanyDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento con ID {Id}", id);
                return StatusCode(500, ApiResponse<CompanyDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Obtiene todos los documentos de empresas.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetAll()
        {
            var docs = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse("Documentos obtenidos correctamente", docs));
        }
        /// <summary>
        /// Obtiene documentos de una empresa por su ID de empresa.
        /// </summary>
        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetByCompanyId(int companyId)
        {
            var docs = await _service.GetByCompanyIdAsync(companyId);
            return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse("Documentos de la empresa obtenidos correctamente", docs));
        }
        /// <summary>
        /// Crea un nuevo documento de empresa.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CompanyDocumentResponseDto>>> Create([FromBody] CreateCompanyDocumentRequestDto dto)
        {
            try
            {
                var doc = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = doc.Id }, ApiResponse<CompanyDocumentResponseDto>.SuccessResponse("Documento creado correctamente", doc));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento");
                return StatusCode(500, ApiResponse<CompanyDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Actualiza un documento de empresa existente.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> Update(int id, [FromBody] UpdateCompanyDocumentRequestDto dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Documento actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documento con ID {Id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Elimina un documento de empresa por su ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento con ID {Id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}