using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using CargoApi.Domain.Enums;
using static CargoApi.Domain.Enums.UserEnums;
using System.ComponentModel.DataAnnotations;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Controlador para la gestión de empresas del sistema de transporte Siltra Bolivia
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ILogger<CompaniesController> _logger;

        public CompaniesController(ICompanyService companyService, ILogger<CompaniesController> logger)
        {
            _companyService = companyService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las empresas del sistema
        /// </summary>
        /// <returns>Lista de todas las empresas</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todas las empresas registradas en el sistema.
        /// Incluye información detallada de cada empresa y su usuario asociado.
        /// Si no hay empresas registradas, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Empresas obtenidas exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CompanyResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyResponseDto>>>> GetAllCompanies()
        {
            try
            {
                var companies = await _companyService.GetAllCompaniesAsync();
                
                if (companies == null || !companies.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CompanyResponseDto>>.SuccessResponse("No se encontraron empresas", Enumerable.Empty<CompanyResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<CompanyResponseDto>>.SuccessResponse("Empresas obtenidas correctamente", companies));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todas las empresas");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<CompanyResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene una empresa por su ID
        /// </summary>
        /// <param name="id">ID de la empresa</param>
        /// <returns>Información completa de la empresa</returns>
        /// <remarks>
        /// Este endpoint devuelve la información completa de una empresa específica,
        /// incluyendo todos los datos del usuario asociado e información empresarial extendida.
        /// </remarks>
        /// <response code="200">Empresa encontrada exitosamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetCompanyById(int id)
        {
            try
            {
                var company = await _companyService.GetCompanyByIdAsync(id);
                return Ok(ApiResponse<CompanyResponseDto>.SuccessResponse("Empresa obtenida correctamente", company));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada", id);
                return NotFound(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empresa con ID {CompanyId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<CompanyResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene una empresa por el ID de usuario
        /// </summary>
        /// <param name="userId">ID del usuario asociado a la empresa</param>
        /// <returns>Información de la empresa</returns>
        /// <remarks>
        /// Este endpoint devuelve la información de la empresa basado en el ID de usuario.
        /// Útil para obtener datos de la empresa cuando solo se conoce el ID de usuario.
        /// </remarks>
        /// <response code="200">Empresa encontrada exitosamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("user/{userId:int}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetCompanyByUserId(int userId)
        {
            try
            {
                var company = await _companyService.GetCompanyByUserIdAsync(userId);
                return Ok(ApiResponse<CompanyResponseDto>.SuccessResponse("Empresa obtenida correctamente", company));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con UserId {UserId} no encontrada", userId);
                return NotFound(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empresa con UserId {UserId}", userId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<CompanyResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene una empresa por su NIT
        /// </summary>
        /// <param name="nitId">Número de NIT de la empresa</param>
        /// <returns>Información de la empresa</returns>
        /// <remarks>
        /// Este endpoint devuelve la información de una empresa basado en su número de NIT.
        /// El NIT debe ser único en el sistema y válido según las normas bolivianas.
        /// </remarks>
        /// <response code="200">Empresa encontrada exitosamente</response>
        /// <response code="400">NIT inválido o vacío</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("nit/{nitId}")]
        [ProducesResponseType(typeof(ApiResponse<CompanyResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> GetCompanyByNitId(string nitId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nitId))
                {
                    return BadRequest(ApiResponse<CompanyResponseDto>.ErrorResponse("El NIT es requerido"));
                }

                var company = await _companyService.GetCompanyByNitIdAsync(nitId);
                return Ok(ApiResponse<CompanyResponseDto>.SuccessResponse("Empresa obtenida correctamente", company));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con NIT {NitId} no encontrada", nitId);
                return NotFound(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empresa con NIT {NitId}", nitId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<CompanyResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene empresas por estado de verificación
        /// </summary>
        /// <param name="status">Estado de verificación de la empresa</param>
        /// <returns>Lista de empresas filtradas por estado</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista de empresas filtradas por su estado de verificación.
        /// 
        /// **Estados de verificación disponibles:**
        /// - **0 - Pendiente**: Empresa registrada pero sin verificar
        /// - **1 - Aprobado**: Empresa verificada y activa
        /// - **2 - Rechazado**: Empresa rechazada en verificación
        /// - **3 - Suspendido**: Empresa suspendida temporalmente
        /// </remarks>
        /// <response code="200">Empresas obtenidas exitosamente</response>
        /// <response code="400">Estado de verificación inválido</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CompanyResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CompanyResponseDto>>>> GetCompaniesByStatus(VerificationStatus status)
        {
            try
            {
                if (!Enum.IsDefined(typeof(VerificationStatus), status))
                {
                    return BadRequest(ApiResponse<IEnumerable<CompanyResponseDto>>.ErrorResponse("Estado de verificación inválido"));
                }

                var companies = await _companyService.GetCompaniesByStatusAsync(status);
                
                if (companies == null || !companies.Any())
                {
                    return Ok(ApiResponse<IEnumerable<CompanyResponseDto>>.SuccessResponse("No se encontraron empresas con el estado especificado", Enumerable.Empty<CompanyResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<CompanyResponseDto>>.SuccessResponse("Empresas obtenidas correctamente", companies));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener empresas por estado {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<CompanyResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea una nueva empresa
        /// </summary>
        /// <param name="companyDto">Datos de la empresa a crear</param>
        /// <returns>Empresa creada</returns>
        /// <remarks>
        /// Este endpoint crea una nueva empresa en el sistema.
        /// El usuario asociado debe existir previamente y ser de tipo Empresa.
        /// 
        /// **Validaciones:**
        /// - El usuario debe existir en el sistema
        /// - El usuario debe ser de tipo Empresa
        /// - El NIT debe ser único en el sistema
        /// - No debe existir otra empresa asociada al mismo usuario
        /// </remarks>
        /// <response code="201">Empresa creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Usuario no encontrado</response>
        /// <response code="409">La empresa ya existe para este usuario o NIT duplicado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CompanyResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<CompanyResponseDto>>> CreateCompany([FromBody] CreateCompanyRequestDto companyDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<CompanyResponseDto>.ErrorResponse("Datos de entrada inválidos", errors));
                }

                var createdCompany = await _companyService.CreateCompanyAsync(companyDto);
                return CreatedAtAction(nameof(GetCompanyById), new { id = createdCompany.Id },
                    ApiResponse<CompanyResponseDto>.SuccessResponse("Empresa creada correctamente", createdCompany));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Usuario no encontrado al crear empresa");
                return NotFound(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear empresa: {Message}", ex.Message);
                return Conflict(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear empresa");
                return BadRequest(ApiResponse<CompanyResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear empresa");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<CompanyResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza una empresa existente
        /// </summary>
        /// <param name="id">ID de la empresa a actualizar</param>
        /// <param name="companyDto">Datos actualizados de la empresa</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de una empresa existente.
        /// Solo se actualizan los campos que se envían en el request.
        /// Los datos del usuario asociado deben actualizarse por separado.
        /// 
        /// **Nota**: El NIT no puede ser modificado una vez creada la empresa.
        /// </remarks>
        /// <response code="200">Empresa actualizada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> UpdateCompany(int id, [FromBody] UpdateCompanyRequestDto companyDto)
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

                await _companyService.UpdateCompanyAsync(id, companyDto);
                return Ok(ApiResponse.SuccessResponse("Empresa actualizada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar empresa con ID {CompanyId}", id);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar empresa con ID {CompanyId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina una empresa permanentemente (operación administrativa)
        /// </summary>
        /// <param name="id">ID de la empresa a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente una empresa del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados a la empresa.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// Solo usuarios administrativos pueden realizar esta operación.
        /// </remarks>
        /// <response code="200">Empresa eliminada exitosamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> DeleteCompany(int id)
        {
            try
            {
                await _companyService.DeleteCompanyAsync(id);
                return Ok(ApiResponse.SuccessResponse("Empresa eliminada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar empresa con ID {CompanyId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina una empresa de forma lógica (soft delete)
        /// </summary>
        /// <param name="id">ID de la empresa</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint marca una empresa como eliminada sin borrar sus datos de la base de datos.
        /// La empresa queda en estado "Eliminado" pero puede ser reactivada posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y cumplimiento legal.
        /// </remarks>
        /// <response code="200">Empresa eliminada lógicamente</response>
        /// <response code="404">Empresa no encontrada</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse>> SoftDeleteCompany(int id)
        {
            try
            {
                await _companyService.SoftDeleteCompanyAsync(id);
                return Ok(ApiResponse.SuccessResponse("Empresa eliminada lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Empresa con ID {CompanyId} no encontrada para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente empresa con ID {CompanyId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}