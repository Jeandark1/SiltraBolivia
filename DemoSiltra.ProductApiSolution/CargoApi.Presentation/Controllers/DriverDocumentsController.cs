using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar el catálogo de documentos de conductores.
    /// </summary>
    /// <remarks>
    /// Incluye operaciones de creación, actualización, eliminación y filtrado por distintos criterios.
    /// (CI, LicenciaConducir, CurriculumVitae, Formulario, FotografiaPerfil, Otro.).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]

    public class DriverDocumentsController : ControllerBase
    {
        private readonly IDriverDocumentService _service;
        private readonly ILogger<DriverDocumentsController> _logger;
        public DriverDocumentsController(IDriverDocumentService service, ILogger<DriverDocumentsController> logger)
        {
            _service = service;
            _logger = logger;
        }
        /// <summary>
        /// Obtiene un documento de conductor por su ID.
        /// </summary>
        /// <param name="id">ID único del documento</param>
        /// <response code="200">Documento encontrado</response>
        /// <response code="404">Documento no existe</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DriverDocumentResponseDto>>> GetById(int id)
        {
            try
            {
                var doc = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<DriverDocumentResponseDto>.SuccessResponse("Documento obtenido correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento con ID {Id}", id);
                return StatusCode(500, ApiResponse<DriverDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los documentos de conductores registrados.
        /// </summary>
        /// <remarks>
        /// Retorna la lista completa de documentos de todos los conductores registrados en el sistema.
        /// </remarks>
        /// <response code="200">Listado de documentos</response>
        /// <response code="404">No se encontraron documentos registrados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetAll()
        {
            try
            {
                var docs = await _service.GetAllAsync();

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse("Documentos obtenidos correctamente", docs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos");
                return StatusCode(500, "Error interno del servidor");
            }

        }
        /// <summary>
        /// Obtiene todos los documentos asociados a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <response code="200">Documentos encontrados</response>
        /// <response code="404">No se encontraron documentos para el conductor</response>
        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByDriverId(int driverId)
        {
            var docs = await _service.GetByDriverIdAsync(driverId);
            return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse("Documentos del conductor obtenidos correctamente", docs));
        }

        /// <summary>
        /// Crea un nuevo documento de conductor.
        /// </summary>
        /// <param name="dto">Datos del documento a registrar</param>
        /// <remarks>
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro de Documento de Vehiculo:</h3>
        /// <code>
        /// POST 
        /// {
        ///     "driverId": 1,
        ///     "documentType": "1",
        ///     "documentName": "Licencia de Conducir",
        ///     "documentDescription": "Licencia tipo A",
        ///     "filePath": "/documents/driver1/licencia.pdf",
        ///     "mimeType": "application/pdf",
        ///      "expiryDate": "2025-12-31"
        /// }
        /// </code>
        /// </remarks>
        /// <response code="201">Documento creado correctamente</response>
        /// <response code="400">Error de validación en los datos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DriverDocumentResponseDto>>> Create([FromQuery] CreateDriverDocumentRequestDto dto)
        {
            var doc = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = doc.Id }, ApiResponse<DriverDocumentResponseDto>.SuccessResponse("Documento creado correctamente", doc));
        }

        /// <summary>
        /// Actualiza un documento de conductor existente.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos actualizados del documento</param>
        /// <response code="200">Documento actualizado correctamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> Update(int id, [FromQuery] UpdateDriverDocumentRequestDto dto)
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
        /// Elimina un documento de conductor por su ID.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <response code="200">Documento eliminado correctamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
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
        /// Elimina lógicamente un documento de conductor por su ID.
        /// </summary>
        /// <remarks>
        /// El documento no se borra físicamente de la base de datos, solo se marca como eliminado.
        /// </remarks>
        /// <param name="id">ID del documento</param>
        /// <response code="200">Documento marcado como eliminado</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult<ApiResponse>> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento eliminado lógicamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con ID {Id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente documento con ID {Id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
        
        /// <summary>
        /// Actualiza el estado de verificación de un documento
        /// </summary>
        [HttpPut("{id}/verification-status")]
        public async Task<ActionResult<ApiResponse>> UpdateVerificationStatus(int id, [FromQuery] UpdateDriverDocumentVerificationStatusRequestDto dto)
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
        public async Task<ActionResult<ApiResponse>> UpdateDocumentStatus(int id, [FromQuery] UpdateDriverDocumentStatusRequestDto dto)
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
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetExpiredDocuments()
        {
            try
            {
                var expiredDocuments = await _service.GetExpiredDocumentsAsync();
                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse("Documentos expirados obtenidos correctamente", expiredDocuments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos expirados");
                return StatusCode(500, ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado de verificación
        /// </summary>
        [HttpGet("verification-status/{status}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByVerificationStatus(VerificationStatus status)
        {
            try
            {
                var documents = await _service.GetByVerificationStatusAsync(status);
                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse($"Documentos con estado de verificación {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado de verificación {Status}", status);
                return StatusCode(500, ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado del documento
        /// </summary>
        [HttpGet("document-status/{status}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByDocumentStatus(DocumentStatus status)
        {
            try
            {
                var documents = await _service.GetByDocumentStatusAsync(status);
                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse($"Documentos con estado {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado {Status}", status);
                return StatusCode(500, ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

    }
}