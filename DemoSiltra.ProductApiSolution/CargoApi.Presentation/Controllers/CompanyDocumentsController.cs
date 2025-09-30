using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Common;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;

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
        /// <param name="id">ID del documento de empresa.</param>
        /// <returns>Documento de empresa encontrado.</returns>
        /// <response code="200">Retorna el documento solicitado.</response>
        /// <response code="404">Si no se encuentra el documento.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <returns>Lista de documentos de empresas.</returns>
        /// <response code="200">Retorna todos los documentos registrados.</response>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetAll()
        {
            var docs = await _service.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse("Documentos obtenidos correctamente", docs));
        }
        /// <summary>
        /// Obtiene documentos de una empresa por su ID de empresa.
        /// </summary>
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Lista de documentos asociados a la empresa.</returns>
        /// <response code="200">Retorna los documentos de la empresa.</response>
        [HttpGet("company/{companyId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetByCompanyId(int companyId)
        {
            var docs = await _service.GetByCompanyIdAsync(companyId);
            return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse("Documentos de la empresa obtenidos correctamente", docs));
        }
        /// <summary>
        /// Crea un nuevo documento de empresa.
        /// </summary>
        /// <param name="dto">Datos del nuevo documento.</param>
        /// <remarks>
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro del Documento de una Compañia:</h3>
        /// <code>
        /// POST 
        /// {
        ///     "companyId": 1,
        ///     "documentType": "[CertificadoOperadorTransportePublico, PoderLegal]",
        ///     "documentName": "Nombre del documento",
        ///     "documentDescription": "Descripcion general del documento de la empresa",
        ///     "filePath": "/documents/Compani1/PoderLegal.pdf",
        ///     "mimeType": "application/pdf",
        ///     "expiryDate": "2025-09-24T15:06:43.560Z"
        /// }
        /// </code>
        /// </remarks>
        /// <returns>Documento creado.</returns>
        /// <response code="201">Documento creado exitosamente.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CompanyDocumentResponseDto>>> Create([FromQuery] CreateCompanyDocumentRequestDto dto)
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
        /// <param name="id">ID del documento a actualizar.</param>
        /// <param name="dto">Nuevos datos del documento.</param>
        /// <returns>Confirmación de actualización.</returns>
        /// <response code="200">Documento actualizado correctamente.</response>
        /// <response code="404">Si el documento no existe.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <param name="id">ID del documento a eliminar.</param>
        /// <returns>Confirmación de eliminación.</returns>
        /// <response code="200">Documento eliminado correctamente.</response>
        /// <response code="404">Si el documento no existe.</response>
        /// <response code="500">Error interno del servidor.</response>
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
        /// <summary>
        /// Actualiza el estado de verificación de un documento
        /// </summary>
        [HttpPut("{id}/verification-status")]
        public async Task<ActionResult<ApiResponse>> UpdateVerificationStatus(int id, [FromBody] UpdateCompanyDocumentVerificationStatusRequestDto dto)
        {
            try
            {
                await _service.UpdateVerificationStatusAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Estado de verificación actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de verificación del documento con ID {Id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza el estado del documento
        /// </summary>
        [HttpPut("{id}/document-status")]
        public async Task<ActionResult<ApiResponse>> UpdateDocumentStatus(int id, [FromBody] UpdateCompanyDocumentStatusRequestDto dto)
        {
            try
            {
                await _service.UpdateDocumentStatusAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Estado del documento actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del documento con ID {Id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza automáticamente los documentos expirados
        /// </summary>
        [HttpPut("update-expired")]
        public async Task<ActionResult<ApiResponse>> UpdateExpiredDocuments()
        {
            try
            {
                await _service.UpdateExpiredDocumentsAsync();
                return Ok(ApiResponse.SuccessResponse("Documentos expirados actualizados correctamente"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documentos expirados");
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos expirados
        /// </summary>
        [HttpGet("expired")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetExpiredDocuments()
        {
            try
            {
                var expiredDocuments = await _service.GetExpiredDocumentsAsync();
                return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse("Documentos expirados obtenidos correctamente", expiredDocuments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos expirados");
                return StatusCode(500, ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado de verificación
        /// </summary>
        [HttpGet("verification-status/{status}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetByVerificationStatus(VerificationStatus status)
        {
            try
            {
                var documents = await _service.GetByVerificationStatusAsync(status);
                return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse($"Documentos con estado de verificación {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado de verificación {Status}", status);
                return StatusCode(500, ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado del documento
        /// </summary>
        [HttpGet("document-status/{status}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyDocumentResponseDto>>>> GetByDocumentStatus(DocumentStatus status)
        {
            try
            {
                var documents = await _service.GetByDocumentStatusAsync(status);
                return Ok(ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.SuccessResponse($"Documentos con estado {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado {Status}", status);
                return StatusCode(500, ApiResponse<IEnumerable<CompanyDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }
        
        /// <summary>
        /// Elimina lógicamente un documento de una empresa (soft delete).
        /// </summary>
        /// <remarks>
        /// El documento no se elimina físicamente de la base de datos, solo se marca como eliminada.
        /// </remarks>
        /// <param name="id">ID del documento a eliminar lógicamente</param>
        /// <response code="200">Documento marcada como eliminada</response>
        /// <response code="404">Documento no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            await _service.SoftDeleteAsync(id);
            return Ok();
        }
    }
}