using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador para la agestion de representantes legales de empresas del sistema Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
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
        /// <remarks>
        /// Este endpoint devuelve la informacion completa de un representane legal especifico
        /// incluyendo datos personales, informacion de contacto y relacion con la empresa.
        /// </remarks>
        /// <response code="200">Retorna el representante legal solicitado.</response>
        /// <response code="404">Si no se encuentra el representante.</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyLegalRepresentativeResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> GetById(int id)
        {
            try
            {
                var representative = await _service.GetByIdAsync(id);
                return Ok(ApiResponse<CompanyLegalRepresentativeResponseDto>.SuccessResponse("Representante legal obtenido correctamente", representative));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {RepresentativeId} no encontrado", id);
                return NotFound(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante legal con ID {RepresentativeId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Obtiene todos los representantes legales.
        /// </summary>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los representantes legales registrados.
        /// Incluye representantes activos e inactivos de todas las empresas.
        /// Si no hay representantes registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Representantes legales obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetAll()
        {
            try
            {
                var representatives = await _service.GetAllAsync();

                if (representatives == null || !representatives.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                        "No se encontraron representantes legales",
                        Enumerable.Empty<CompanyLegalRepresentativeResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                    "Representantes legales obtenidos correctamente", representatives));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los representantes legales");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Obtiene representantes legales por ID de empresa.
        /// </summary>
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Lista de representantes legales asociados a la empresa.</returns>
        /// <remarks>
        /// Este endpoint devuelve todos los representantes legales asociados a una empresa específica.
        /// Útil para gestionar el equipo directivo completo de una empresa.
        /// </remarks>
        /// <response code="200">Representantes legales de la empresa obtenidos exitosamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("company/{companyId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetByCompanyId(int companyId)
        {
            try
            {
                var representatives = await _service.GetByCompanyIdAsync(companyId);

                if (representatives == null || !representatives.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                        "No se encontraron representantes legales para la empresa especificada",
                        Enumerable.Empty<CompanyLegalRepresentativeResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                    "Representantes legales de la empresa obtenidos correctamente", representatives));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada", companyId);
                return NotFound(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales para empresa con ID {CompanyId}", companyId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.ErrorResponse("Error interno del servidor"));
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
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CompanyLegalRepresentativeResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Create([FromQuery] CreateCompanyLegalRepresentativeRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Validación fallida al crear representante legal: {Errors}",
                        string.Join(", ", errors));

                    return BadRequest(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(
                        "Datos de entrada inválidos", errors));
                }

                var representative = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = representative.Id },
                    ApiResponse<CompanyLegalRepresentativeResponseDto>.SuccessResponse("Representante legal creado correctamente", representative));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa no encontrada al crear representante legal");
                return NotFound(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear representante legal");
                return BadRequest(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear representante legal: {Message}", ex.Message);
                return Conflict(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear representante legal");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Actualiza un representante legal existente.
        /// </summary>
        /// <param name="id">ID del representante legal a actualizar.</param>
        /// <param name="dto">Datos actualizados del representante.</param>
        /// <remarks>
        /// Este endpoint actualiza los datos de un representante legal existente.
        /// 
        /// **Restricciones:**
        /// - No se puede cambiar la empresa asociada al representante
        /// - Si se marca como principal, automáticamente otros representantes dejan de ser principales
        /// - No se pueden desactivar representantes principales sin asignar uno nuevo
        /// </remarks>
        /// <response code="200">Representante legal actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Representante legal no encontrado</response>
        /// <response code="409">Conflicto en la actualización</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyLegalRepresentativeResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> Update(int id, [FromQuery] UpdateCompanyLegalRepresentativeRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return BadRequest(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse("Datos de entrada inválidos", errors));
                }

                var representative = await _service.UpdateAsync(id, dto);
                return Ok(ApiResponse<CompanyLegalRepresentativeResponseDto>.SuccessResponse("Representante legal actualizado correctamente", representative));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {RepresentativeId} no encontrado para actualizar", id);
                return NotFound(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar representante legal con ID {RepresentativeId}", id);
                return BadRequest(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "Operación inválida al actualizar representante legal con ID {RepresentativeId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar representante legal con ID {RepresentativeId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }
        /// <summary>
        /// Elimina un representante legal por su ID.
        /// </summary>
        /// <param name="id">ID del representante legal a eliminar.</param>
        /// <returns>Confirmación de eliminación.</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un representante legal del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// 
        /// **Restricciones:**
        /// - No se puede eliminar el representante legal principal de una empresa
        /// - No se pueden eliminar representantes asociados a documentos legales activos
        /// - Solo usuarios administrativos pueden realizar esta operación
        /// </remarks>
        /// <response code="200">Representante legal eliminado exitosamente</response>
        /// <response code="404">Representante legal no encontrado</response>
        /// <response code="409">No se puede eliminar el representante legal</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Representante legal eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {RepresentativeId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar el representante legal con ID {RepresentativeId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar representante legal con ID {RepresentativeId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene representantes legales activos por ID de empresa.
        /// </summary>
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Lista de representantes legales activos de la empresa.</returns>
        /// <remarks>
        /// Este endpoint devuelve solo los representantes legales activos de una empresa específica.
        /// Útil para operaciones que requieren solo representantes vigentes.
        /// </remarks>
        /// <response code="200">Representantes legales activos obtenidos exitosamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("company/{companyId}/active")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<CompanyLegalRepresentativeResponseDto>>> GetActiveByCompanyId(int companyId)
        {
            try
            {
                var representatives = await _service.GetActiveByCompanyIdAsync(companyId);

                if (representatives == null || !representatives.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                        "No se encontraron representantes legales activos para la empresa especificada",
                        Enumerable.Empty<CompanyLegalRepresentativeResponseDto>()));
                }

                return Ok(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.SuccessResponse(
                    "Representantes legales activos obtenidos correctamente", representatives));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada", companyId);
                return NotFound(ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales activos para empresa con ID {CompanyId}", companyId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<IEnumerable<CompanyLegalRepresentativeResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene el representante legal principal por ID de empresa.
        /// </summary>
        /// <param name="companyId">ID de la empresa.</param>
        /// <returns>Representante legal principal de la empresa.</returns>
        /// <remarks>
        /// Este endpoint devuelve el representante legal principal (isPrimary = true) de una empresa.
        /// Cada empresa debe tener exactamente un representante legal principal.
        /// </remarks>
        /// <response code="200">Representante legal principal obtenido exitosamente</response>
        /// <response code="404">Representante principal no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("company/{companyId:int}/primary")]
        [ProducesResponseType(typeof(ApiResponse<CompanyLegalRepresentativeResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CompanyLegalRepresentativeResponseDto>> GetPrimaryByCompanyId(int companyId)
        {
            try
            {
                var primary = await _service.GetPrimaryByCompanyIdAsync(companyId);
                return Ok(ApiResponse<CompanyLegalRepresentativeResponseDto>.SuccessResponse("Representante legal principal obtenido correctamente", primary));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante principal no encontrado para la empresa con ID {CompanyId}", companyId);
                return NotFound(ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante principal para empresa con ID {CompanyId}", companyId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<CompanyLegalRepresentativeResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente un representante legal de una empresa (soft delete).
        /// </summary>
        /// <remarks>
        /// Este endpoint marca un representante legal como eliminado sin borrar sus datos de la base de datos.
        /// El representante queda oculto en el sistema pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y cumplimiento legal.
        /// 
        /// **Restricciones:**
        /// - No se puede eliminar lógicamente el representante legal principal
        /// - Representantes asociados a procesos legales activos no pueden eliminarse
        /// </remarks>
        /// <response code="200">Representante legal eliminado lógicamente</response>
        /// <response code="404">Representante legal no encontrado</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> SoftDelete(int id)
        {
            try
            {
                await _service.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Representante legal eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Representante legal con ID {RepresentativeId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex,
                    "No se puede eliminar lógicamente el representante legal con ID {RepresentativeId}: {Message}",
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente el representante legal con ID {RepresentativeId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}