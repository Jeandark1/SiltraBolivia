using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.DocumentEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador para la gestion de documentos de conductores del sistema de transporte Siltra Bolivia.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]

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
        /// <remarks>
        /// Este endpoint devuelve la informacion completa de un documento especifico de un conductor,
        /// incluyendo metadatos, estados de verificacion y fechas relevantes.
        /// </remarks>
        /// <response code="200">Documento encontrado</response>
        /// <response code="404">Documento no existe</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<DriverDocumentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverDocumentResponseDto>>> GetById(int id)
        {
            try
            {
                var doc = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<DriverDocumentResponseDto>.SuccessResponse("Documento obtenido correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado", id);
                return NotFound(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento de conductor con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<DriverDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los documentos de conductores registrados.
        /// </summary>
        /// <returns>Lista de todos los documentos de conductores</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los documentos de conductores registrados.
        /// Incluye documentos en todos los estados (Activo, Pendiente, Expirado, Rechazado).
        /// Si no hay documentos registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Documentos obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetAll()
        {
            try
            {
                var docs = await _service.GetAllAsync();

                if (docs == null || !docs.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                        "No se encontraron documentos de conductores",
                        Enumerable.Empty<DriverDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                    "Documentos de conductores obtenidos correctamente", docs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos de conductores");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los documentos asociados a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// /// <returns>Lista de documentos del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve todos los documentos asociados a un conductor específico.
        /// Útil para gestionar el portafolio completo de documentos de un conductor.
        /// </remarks>
        /// <response code="200">Documentos del conductor obtenidos exitosamente</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("driver/{driverId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByDriverId(int driverId)
        {
            try
            {
                var docs = await _service.GetByDriverIdAsync(driverId);

                if (docs == null || !docs.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                        "No se encontraron documentos para el conductor especificado",
                        Enumerable.Empty<DriverDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                    "Documentos del conductor obtenidos correctamente", docs));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", driverId);
                return NotFound(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos para conductor con ID {DriverId}", driverId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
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
        /// <response code="201">Documento creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="409">El documento ya existe para este conductor</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DriverDocumentResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DriverDocumentResponseDto>>> Create([FromQuery] CreateDriverDocumentRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Validación fallida al crear documento de conductor: {Errors}",
                        string.Join(", ", errors));

                    return BadRequest(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(
                        "Datos de entrada inválidos", errors));
                }

                var doc = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = doc.Id },
                    ApiResponse<DriverDocumentResponseDto>.SuccessResponse("Documento creado correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor no encontrado al crear documento");
                return NotFound(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear documento de conductor");
                return BadRequest(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear documento de conductor: {Message}", ex.Message);
                return Conflict(ApiResponse<DriverDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento de conductor");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<DriverDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza un documento de conductor existente.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos actualizados del documento</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los metadatos de un documento existente.
        /// No se puede utilizar para actualizar el archivo del documento.
        /// 
        /// **Restricciones:**
        /// - No se puede actualizar un documento que está en estado "Verificado"
        /// - No se puede cambiar el tipo de documento después de la creación
        /// - El conductor asociado no puede ser modificado
        /// </remarks>
        /// <response code="200">Documento actualizado correctamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="409">No se puede actualizar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> Update(int id, [FromBody] UpdateDriverDocumentRequestDto dto)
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
                return Ok(ApiResponse.SuccessResponse("Documento actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar documento de conductor con ID {DocumentId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Operación inválida al actualizar documento de conductor con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documento de conductor con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un documento de conductor por su ID.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un documento del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados al documento.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// 
        /// **Restricciones:**
        /// - Solo documentos en estado "Rechazado" o "Expirado" pueden ser eliminados permanentemente
        /// - Documentos verificados requieren autorización especial para eliminación
        /// - Solo usuarios administrativos pueden realizar esta operación
        /// </remarks>
        /// <response code="200">Documento eliminado correctamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar el documento de conductor con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento de conductor con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente un documento de conductor por su ID.
        /// </summary>
        /// <remarks>
        /// Este endpoint marca un documento como eliminado sin borrar sus datos de la base de datos.
        /// El documento queda oculto en el sistema pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y cumplimiento legal.
        /// 
        /// **Restricciones:**
        /// - Documentos verificados no pueden ser eliminados lógicamente
        /// - Documentos asociados a procesos activos no pueden eliminarse
        /// </remarks>
        /// <response code="200">Documento eliminado lógicamente</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar lógicamente el documento de conductor con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente el documento de conductor con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza el estado de verificación de un documento
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos de actualización del estado de verificación</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint permite actualizar el estado de verificación de un documento.
        /// Solo usuarios verificadores o administrativos pueden realizar esta operación.
        /// 
        /// **Estados de verificación disponibles:**
        /// - **Pendiente**: Documento pendiente de revisión
        /// - **Verificado**: Documento verificado y aprobado
        /// - **Rechazado**: Documento rechazado por incumplimiento
        /// - **EnRevision**: Documento en proceso de revisión
        /// 
        /// **Campos requeridos para rechazo:**
        /// - Motivo de rechazo (obligatorio cuando se rechaza)
        /// - Observaciones del verificador
        /// </remarks>
        /// <response code="200">Estado de verificación actualizado correctamente</response>
        /// <response code="400">Datos de verificación inválidos</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="409">No se puede actualizar el estado de verificación</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}/verification-status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateVerificationStatus(int id, [FromQuery] UpdateDriverDocumentVerificationStatusRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponse.ErrorResponse("Datos de verificación inválidos", errors));
                }

                await _service.UpdateVerificationStatusAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Estado de verificación actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado para actualizar estado de verificación", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar estado de verificación del documento con ID {DocumentId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede actualizar el estado de verificación del documento con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de verificación del documento con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza el estado del documento
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos de actualización del estado del documento</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint permite actualizar el estado general de un documento.
        /// 
        /// **Estados de documento disponibles:**
        /// - **Activo**: Documento activo y válido
        /// - **Pendiente**: Documento pendiente de procesamiento
        /// - **Expirado**: Documento ha expirado
        /// - **Rechazado**: Documento rechazado
        /// - **Eliminado**: Documento marcado como eliminado
        /// </remarks>
        /// <response code="200">Estado del documento actualizado correctamente</response>
        /// <response code="400">Datos de estado inválidos</response>
        /// <response code="404">Documento no encontrado</response>
        /// <response code="409">No se puede actualizar el estado del documento</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}/document-status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateDocumentStatus(int id, [FromQuery] UpdateDriverDocumentStatusRequestDto dto)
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

                await _service.UpdateDocumentStatusAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Estado del documento actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de conductor con ID {DocumentId} no encontrado para actualizar estado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar estado del documento con ID {DocumentId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede actualizar el estado del documento con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del documento con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza automáticamente los documentos expirados
        /// </summary>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint ejecuta un proceso automatizado para identificar y marcar como expirados
        /// todos los documentos que han superado su fecha de expiración.
        /// 
        /// **Proceso automático:**
        /// - Identifica documentos con fecha de expiración anterior a la fecha actual
        /// - Actualiza su estado a "Expirado"
        /// - Registra la fecha de expiración automática
        /// - Notifica al sistema sobre los documentos expirados
        /// 
        /// ⚠️ **Nota**: Este proceso normalmente se ejecuta automáticamente por el sistema,
        /// pero puede ser activado manualmente si es necesario.
        /// </remarks>
        /// <response code="200">Documentos expirados actualizados correctamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("update-expired")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateExpiredDocuments()
        {
            try
            {
                await _service.UpdateExpiredDocumentsAsync();
                return Ok(ApiResponse.SuccessResponse("Documentos expirados actualizados correctamente"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documentos expirados de conductores");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos expirados
        /// </summary>
        /// <returns>Lista de documentos expirados</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de todos los documentos que han expirado
        /// según su fecha de expiración configurada.
        /// 
        /// **Criterios de expiración:**
        /// - Fecha de expiración anterior a la fecha actual
        /// - Estado actual diferente a "Expirado" (para documentos recién expirados)
        /// - Documentos activos o pendientes que han expirado
        /// </remarks>
        /// <response code="200">Documentos expirados obtenidos correctamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("expired")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetExpiredDocuments()
        {
            try
            {
                var expiredDocuments = await _service.GetExpiredDocumentsAsync();

                if (expiredDocuments == null || !expiredDocuments.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                        "No se encontraron documentos expirados",
                        Enumerable.Empty<DriverDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                    "Documentos expirados obtenidos correctamente", expiredDocuments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos expirados de conductores");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado de verificación
        /// </summary>
        /// <param name="status">Estado de verificación</param>
        /// <returns>Lista de documentos filtrados por estado de verificación</returns>
        /// <remarks>
        /// Este endpoint devuelve documentos filtrados por su estado de verificación.
        /// 
        /// **Estados de verificación disponibles:**
        /// - **Pendiente**: Documentos pendientes de revisión
        /// - **Verificado**: Documentos verificados y aprobados
        /// - **Rechazado**: Documentos rechazados
        /// - **EnRevision**: Documentos en proceso de revisión
        /// </remarks>
        /// <response code="200">Documentos obtenidos correctamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("verification-status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByVerificationStatus(VerificationStatus status)
        {
            try
            {
                var documents = await _service.GetByVerificationStatusAsync(status);

                if (documents == null || !documents.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                        $"No se encontraron documentos con estado de verificación {status}",
                        Enumerable.Empty<DriverDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                    $"Documentos con estado de verificación {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado de verificación {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene documentos por estado del documento
        /// </summary>
        /// <param name="status">Estado del documento</param>
        /// <returns>Lista de documentos filtrados por estado</returns>
        /// <remarks>
        /// Este endpoint devuelve documentos filtrados por su estado general.
        /// 
        /// **Estados de documento disponibles:**
        /// - **Activo**: Documentos activos y válidos
        /// - **Pendiente**: Documentos pendientes de procesamiento
        /// - **Expirado**: Documentos que han expirado
        /// - **Rechazado**: Documentos rechazados
        /// - **Eliminado**: Documentos marcados como eliminados
        /// </remarks>
        /// <response code="200">Documentos obtenidos correctamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("document-status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DriverDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<DriverDocumentResponseDto>>>> GetByDocumentStatus(DocumentStatus status)
        {
            try
            {
                var documents = await _service.GetByDocumentStatusAsync(status);

                if (documents == null || !documents.Any())
                {
                    return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                        $"No se encontraron documentos con estado {status}",
                        Enumerable.Empty<DriverDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<DriverDocumentResponseDto>>.SuccessResponse(
                    $"Documentos con estado {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<DriverDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza la ruta del archivo del documento
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <param name="dto">Datos con la nueva ruta del archivo</param>
        /// <returns>Resultado de la opreacion</returns>
        /// <remarks>
        /// Ejemplo:
        /// {
        ///     "filePath": "/nueva/ruta/documento.pdf"
        ///     "mimeType": "application/pdf"
        /// }
        /// 
        /// Nota: Al actualizar la ruta del archivo, es estado de verificacion se reinicia en "Pendiente"
        /// </remarks>
        [HttpPatch("{id:int}/file-path")]
        public async Task<ActionResult<ApiResponse>> UpdateFilePath(int id, [FromQuery] UpdateDriverDocumentFilePathRequestDto dto)
        {
            try
            {
                await _service.UpdateFilePathAsync(id, dto);
                return Ok(ApiResponse.SuccessResponse("Ruta del documento actualizada correctamente. El estado de verificacion se ha reiniciado"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento con id: {id} no encontrado", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "No se puede modificar un documento ya aprobado {id}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la ruta del documento con ID {id}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
        
        /// <summary>
        /// Verifica todos los documentos de un conductor y actualiza su estado de verificación
        /// </summary>
        [HttpPut("driver/{driverId}/verify-documents")]
        public async Task<ActionResult<ApiResponse>> VerifyDriverDocuments(int driverId, [FromBody] VerifyDriverDocumentsRequestDto request)
        {
            try
            {
                var isVerified = await _service.VerifyDriverDocumentsAndUpdateStatusAsync(driverId);
                
                if (isVerified)
                {
                    return Ok(ApiResponse.SuccessResponse(
                        "Todos los documentos han sido verificados y el conductor ha sido aprobado"));
                }
                else
                {
                    return Ok(ApiResponse.SuccessResponse(
                        "Verificación completada. El conductor requiere documentos adicionales o tiene documentos pendientes"));
                }
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", driverId);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando documentos de conductor {DriverId}", driverId);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene el estado de verificación de un conductor
        /// </summary>
        [HttpGet("driver/{driverId}/verification-status")]
        public async Task<ActionResult<ApiResponse<DriverVerificationStatusDto>>> GetDriverVerificationStatus(int driverId)
        {
            try
            {
                var status = await _service.GetDriverVerificationStatusAsync(driverId);
                return Ok(ApiResponse<DriverVerificationStatusDto>.SuccessResponse(
                    "Estado de verificación obtenido correctamente", status));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", driverId);
                return NotFound(ApiResponse<DriverVerificationStatusDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo estado de verificación de conductor {DriverId}", driverId);
                return StatusCode(500, ApiResponse<DriverVerificationStatusDto>.ErrorResponse(
                    "Error interno del servidor"));
            }
        }

    }
}