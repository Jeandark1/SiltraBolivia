using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.DocumentEnums;
using static CargoApi.Domain.Enums.UserEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador para la gestion de documentos de vehiculos del sistema de transporte Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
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
        /// <param name="id">ID unico del documento</param>
        /// <remarks>
        /// Este Endpoint devuelve la informacion completa de un documento especifico de un vehiculo,
        /// incluyendo metadatos, estados de verificacion y fechas relevantes.
        /// </remarks>
        /// <response code="200">Documento encontrado</response>
        /// <response code="404">Documento no existente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleDocumentResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleDocumentResponseDto>>> GetById(int id)
        {
            try
            {
                var doc = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<VehicleDocumentResponseDto>.SuccessResponse("Documento de vehículo obtenido correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado", id);
                return NotFound(ApiResponse<VehicleDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documento de vehículo con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<VehicleDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los documentos de vehículos registrados.
        /// </summary>
        /// <returns>Lista de todos los documentos de vehículos</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los documentos de vehículos registrados.
        /// Incluye documentos en todos los estados (Activo, Pendiente, Expirado, Rechazado).
        /// Si no hay documentos registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Documentos obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VehicleDocumentResponseDto>>> GetAll()
        {
            try
            {
                var docs = await _service.GetAllAsync();

                if (docs == null || !docs.Any())
                {
                    return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                        "No se encontraron documentos de vehículos",
                        Enumerable.Empty<VehicleDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                    "Documentos de vehículos obtenidos correctamente", docs));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los documentos de vehículos");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los documentos asociados a un vehículo específico.
        /// </summary>
        /// <param name="vehicleId">ID del vehículo</param>
        /// <returns>Lista de documentos del vehículo</returns>
        /// <remarks>
        /// Este endpoint devuelve todos los documentos asociados a un vehículo específico.
        /// Útil para gestionar el portafolio completo de documentos de un vehículo.
        /// </remarks>
        /// <response code="200">Documentos del vehículo obtenidos exitosamente</response>
        /// <response code="404">Vehículo no encontrado o sin documentos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("vehicle/{vehicleId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehicleDocumentResponseDto>>>> GetByVehicleId(int vehicleId)
        {
            try
            {
                var docs = await _service.GetByVehicleIdAsync(vehicleId);

                if (docs == null || !docs.Any())
                {
                    return NotFound(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse(
                        "No se encontraron documentos para el vehículo especificado"));
                }

                return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                    "Documentos del vehículo obtenidos correctamente", docs));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado", vehicleId);
                return NotFound(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos para vehículo con ID {VehicleId}", vehicleId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea un nuevo documento para un vehículo.
        /// </summary>
        /// <param name="dto">Datos del documento a registrar</param>
        /// <returns>Documento creado</returns>
        /// <remarks>
        /// <h2>Ejemplo de creación de documento:</h2>
        /// 
        /// <code>
        /// {
        ///   "vehicleId": 1,
        ///   "documentType": "SOAT",
        ///   "documentName": "SOAT 2024-2025",
        ///   "documentDescription": "Seguro Obligatorio de Accidentes de Tránsito",
        ///   "filePath": "/documents/vehicle1/soat.pdf",
        ///   "mimeType": "application/pdf",
        ///   "expiryDate": "2025-12-31T23:59:59.999Z"
        /// }
        /// </code>
        /// 
        /// <h3>Tipos de documento disponibles:</h3>
        /// <table border="1">
        /// <tr><th>Tipo</th><th>Descripción</th></tr>
        /// <tr><td>RUAT</td><td>Registro Único de Administración Tributaria</td></tr>
        /// <tr><td>TituloPropiedad</td><td>Título de propiedad del vehículo</td></tr>
        /// <tr><td>CartaAlquiler</td><td>Contrato de alquiler del vehículo</td></tr>
        /// <tr><td>SOAT</td><td>Seguro Obligatorio de Accidentes de Tránsito</td></tr>
        /// <tr><td>ITV</td><td>Inspección Técnica de Vehículos</td></tr>
        /// <tr><td>PolizaSeguro</td><td>Póliza de seguro adicional</td></tr>
        /// <tr><td>Fotografias</td><td>Fotografías del vehículo</td></tr>
        /// <tr><td>Otro</td><td>Otro tipo de documento</td></tr>
        /// </table>
        /// 
        /// <h3>Validaciones:</h3>
        /// - El vehículo debe existir y estar activo
        /// - El tipo de documento debe ser válido
        /// - La fecha de expiración debe ser futura (para documentos con expiración)
        /// - El nombre del documento debe ser único para el vehículo
        /// </remarks>
        /// <response code="201">Documento creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="409">El documento ya existe para este vehículo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VehicleDocumentResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleDocumentResponseDto>>> Create([FromQuery] CreateVehicleDocumentRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Validación fallida al crear documento de vehículo: {Errors}",
                        string.Join(", ", errors));

                    return BadRequest(ApiResponse<VehicleDocumentResponseDto>.ErrorResponse(
                        "Datos de entrada inválidos", errors));
                }

                var doc = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = doc.Id },
                    ApiResponse<VehicleDocumentResponseDto>.SuccessResponse("Documento de vehículo creado correctamente", doc));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo no encontrado al crear documento");
                return NotFound(ApiResponse<VehicleDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear documento de vehículo");
                return BadRequest(ApiResponse<VehicleDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear documento de vehículo: {Message}", ex.Message);
                return Conflict(ApiResponse<VehicleDocumentResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear documento de vehículo");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<VehicleDocumentResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza un documento de vehículo existente.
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
        /// - El vehículo asociado no puede ser modificado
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
        public async Task<ActionResult<ApiResponse>> Update(int id, [FromBody] UpdateVehicleDocumentRequestDto dto)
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
                return Ok(ApiResponse.SuccessResponse("Documento de vehículo actualizado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar documento de vehículo con ID {DocumentId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Operación inválida al actualizar documento de vehículo con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar documento de vehículo con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un documento de vehículo de forma permanente.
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
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento de vehículo eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar el documento de vehículo con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar documento de vehículo con ID {DocumentId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente un documento de vehículo.
        /// </summary>
        /// <param name="id">ID del documento</param>
        /// <returns>Resultado de la operación</returns>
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
        [HttpPatch("{id}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Documento de vehículo eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar lógicamente el documento de vehículo con ID {DocumentId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente el documento de vehículo con ID {DocumentId}", id);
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
        /// - **Pendiente (0)**: Documento pendiente de revisión
        /// - **Aprobado (1)**: Documento verificado y aprobado
        /// - **Rechazado (2)**: Documento rechazado por incumplimiento
        /// - **Requiere Informacion (3)**: Documento en proceso de revisión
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
        [HttpPut("{id}/verification-status")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateVerificationStatus(int id, [FromQuery] UpdateVehicleDocumentVerificationStatusRequestDto dto)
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
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado para actualizar estado de verificación", id);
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
        public async Task<ActionResult<ApiResponse>> UpdateDocumentStatus(int id, [FromQuery] UpdateVehicleDocumentStatusRequestDto dto)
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
                _logger.LogWarning(ex, "Documento de vehículo con ID {DocumentId} no encontrado para actualizar estado", id);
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
                _logger.LogError(ex, "Error al actualizar documentos expirados de vehículos");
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
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehicleDocumentResponseDto>>>> GetExpiredDocuments()
        {
            try
            {
                var expiredDocuments = await _service.GetExpiredDocumentsAsync();

                if (expiredDocuments == null || !expiredDocuments.Any())
                {
                    return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                        "No se encontraron documentos expirados",
                        Enumerable.Empty<VehicleDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                    "Documentos expirados obtenidos correctamente", expiredDocuments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos expirados de vehículos");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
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
        /// - **Pendiente (0)**: Documentos pendientes de revisión
        /// - **Aprobado (1)**: Documentos verificados y aprobados
        /// - **Rechazado (2)**: Documentos rechazados
        /// - **Falta Informacion (3)**: Documentos en proceso de revisión
        /// </remarks>
        /// <response code="200">Documentos obtenidos correctamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("verification-status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehicleDocumentResponseDto>>>> GetByVerificationStatus(VerificationStatus status)
        {
            try
            {
                var documents = await _service.GetByVerificationStatusAsync(status);

                if (documents == null || !documents.Any())
                {
                    return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                        $"No se encontraron documentos con estado de verificación {status}",
                        Enumerable.Empty<VehicleDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                    $"Documentos con estado de verificación {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado de verificación {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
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
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehicleDocumentResponseDto>>>> GetByDocumentStatus(DocumentStatus status)
        {
            try
            {
                var documents = await _service.GetByDocumentStatusAsync(status);

                if (documents == null || !documents.Any())
                {
                    return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                        $"No se encontraron documentos con estado {status}",
                        Enumerable.Empty<VehicleDocumentResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.SuccessResponse(
                    $"Documentos con estado {status} obtenidos correctamente", documents));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener documentos con estado {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<VehicleDocumentResponseDto>>.ErrorResponse("Error interno del servidor"));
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
        public async Task<ActionResult<ApiResponse>> UpdateFilePath(int id, [FromQuery] UpdateVehicleDocumentFilePathRequestDto dto)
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
        /// Verifica todos los documentos de un vehículo y actualiza su estado de verificación
        /// </summary>
        [HttpPut("vehicle/{vehicleId}/verify-documents")]
        public async Task<ActionResult<ApiResponse>> VerifyVehicleDocuments(int vehicleId, [FromBody] VerifyVehicleDocumentsRequestDto request)
        {
            try
            {
                var isVerified = await _service.VerifyVehicleDocumentsAndUpdateStatusAsync(vehicleId);
                
                if (isVerified)
                {
                    return Ok(ApiResponse.SuccessResponse(
                        "Todos los documentos han sido verificados y el vehículo ha sido aprobado"));
                }
                else
                {
                    return Ok(ApiResponse.SuccessResponse(
                        "Verificación completada. El vehículo requiere documentos adicionales o tiene documentos pendientes"));
                }
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado", vehicleId);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando documentos de vehículo {VehicleId}", vehicleId);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene el estado de verificación de un vehículo
        /// </summary>
        [HttpGet("vehicle/{vehicleId}/verification-status")]
        public async Task<ActionResult<ApiResponse<VehicleVerificationStatusDto>>> GetVehicleVerificationStatus(int vehicleId)
        {
            try
            {
                var status = await _service.GetVehicleVerificationStatusAsync(vehicleId);
                return Ok(ApiResponse<VehicleVerificationStatusDto>.SuccessResponse(
                    "Estado de verificación obtenido correctamente", status));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado", vehicleId);
                return NotFound(ApiResponse<VehicleVerificationStatusDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo estado de verificación de vehículo {VehicleId}", vehicleId);
                return StatusCode(500, ApiResponse<VehicleVerificationStatusDto>.ErrorResponse(
                    "Error interno del servidor"));
            }
        }
    }
}