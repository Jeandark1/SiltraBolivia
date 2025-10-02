using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using static CargoApi.Domain.Enums.VehicleEnums;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar el catálogo de vehículos.
    /// </summary>
    /// <remarks>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        private readonly ILogger<VehiclesController> _logger;

        public VehiclesController(IVehicleService vehicleService, ILogger<VehiclesController> logger)
        {
            _vehicleService = vehicleService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene un vehículo por su ID.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite recuperar la información completa de un vehículo,
        /// incluyendo datos del conductor, estado operativo y capacidad.
        /// </remarks>
        /// <param name="id">ID único del vehículo</param>
        /// <response code="200">Retorna el vehículo encontrado</response>
        /// <response code="404">Si el vehículo no existe</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VehicleResponseDto>> GetById(int id)
        {
            try
            {
                var vehicle = await _vehicleService.GetByIdAsync(id);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Vehículo obtenido correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado", id);
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todos los vehículos registrados.
        /// </summary>
        /// <returns>Lista de todos los vehículos</returns>
        /// <remarks>
        /// Este endpoint devuelve una lista completa de todos los vehículos registrados.
        /// Incluye información detallada de cada vehículo y su conductor asociado.
        /// Si no hay vehículos registrados, retorna una lista vacía.
        /// </remarks>
        /// <response code="200">Vehículos obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetAll()
        {
            try
            {
                var vehicles = await _vehicleService.GetAllVehiclesWithDetailsAsync();
                
                if (vehicles == null || !vehicles.Any())
                {
                    return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                        "No se encontraron vehículos", 
                        Enumerable.Empty<VehicleResponseDto>()));
                }
                
                return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                    "Vehículos obtenidos correctamente", vehicles));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los vehículos");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene vehículos por ID de conductor.
        /// </summary>
        /// <returns>Lista de vehículos del conductor</returns>
        /// <remarks>
        /// Este endpoint devuelve todos los vehículos asociados a un conductor específico.
        /// Útil para que los conductores vean su flota asignada.
        /// </remarks>
        /// <response code="200">Vehículos del conductor obtenidos exitosamente</response>
        /// <response code="404">Conductor no encontrado o sin vehículos asignados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("driver/{driverId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByDriverId(int driverId)
        {
            try
            {
                var vehicles = await _vehicleService.GetByDriverIdAsync(driverId);
                
                if (vehicles == null || !vehicles.Any())
                {
                    return NotFound(ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse(
                        "No se encontraron vehículos para el conductor especificado"));
                }
                
                return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                    "Vehículos del conductor obtenidos correctamente", vehicles));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor con ID {DriverId} no encontrado", driverId);
                return NotFound(ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos para conductor con ID {DriverId}", driverId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene vehículos filtrados por estado operativo.
        /// </summary>
        /// <param name="status">Estado operativo (Active, Inactive, Maintenance, etc.)</param>
        /// <returns>Lista de vehículos con el estado especificado</returns>
        /// <remarks>
        /// Este endpoint devuelve vehículos filtrados por su estado operativo.
        /// 
        /// **Estados operativos disponibles:**
        /// - **Disponible**: Vehículo disponible para servicio
        /// - **EnServicio**: Vehículo en servicio activo
        /// - **EnMantenimiento**: Vehículo en mantenimiento
        /// - **Inactivo**: Vehículo temporalmente inactivo
        /// - **Deshabilitado**: Vehículo deshabilitado permanentemente
        /// </remarks>
        /// <response code="200">Vehículos obtenidos exitosamente</response>
        /// <response code="404">No se encontraron vehículos con ese estado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByOperationalStatus(OperationalStatus status)
        {
            try
            {
                var vehicles = await _vehicleService.GetByOperationalStatusAsync(status);
                
                if (vehicles == null || !vehicles.Any())
                {
                    return NotFound(ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse(
                        $"No se encontraron vehículos con estado operativo {status}"));
                }
                
                return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                    $"Vehículos con estado {status} obtenidos correctamente", vehicles));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos por estado operativo {Status}", status);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su número de placa.
        /// </summary>
        /// <param name="licensePlate">Número de placa del vehículo</param>
        /// <returns>Vehículo encontrado</returns>
        /// <remarks>
        /// Este endpoint busca un vehículo específico por su número de placa.
        /// La búsqueda es case-insensitive y ignora espacios.
        /// </remarks>
        /// <response code="200">Vehículo obtenido exitosamente</response>
        /// <response code="404">No existe vehículo con esa placa</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("license-plate/{licensePlate}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VehicleResponseDto>> GetByLicensePlate(string licensePlate)
        {
            try
            {
                var vehicle = await _vehicleService.GetByLicensePlateAsync(licensePlate);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Vehículo obtenido correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con placa '{LicensePlate}' no encontrado", licensePlate);
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con placa {LicensePlate}", licensePlate);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su número de chasis.
        /// </summary>
        /// <param name="chassisNumber">Número de chasis</param>
        /// <returns>Vehículo encontrado</returns>
        /// <remarks>
        /// Este endpoint busca un vehículo específico por su número de chasis.
        /// El número de chasis debe ser exacto y único.
        /// </remarks>
        /// <response code="200">Vehículo obtenido exitosamente</response>
        /// <response code="404">No existe vehículo con ese número de chasis</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("chassis-number/{chassisNumber}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VehicleResponseDto>> GetByChassisNumber(string chassisNumber)
        {
            try
            {
                var vehicle = await _vehicleService.GetByChassisNumberAsync(chassisNumber);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Vehículo obtenido correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con número de chasis '{ChassisNumber}' no encontrado", chassisNumber);
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con número de chasis {ChassisNumber}", chassisNumber);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su capacidad de pasajeros.
        /// </summary>
        /// <param name="passengerCapacity">Número de pasajeros</param>
        /// <returns>Lista de vehículos con la capacidad especificada</returns>
        /// <remarks>
        /// Este endpoint devuelve vehículos que tienen exactamente la capacidad de pasajeros especificada.
        /// Útil para encontrar vehículos adecuados para grupos específicos.
        /// </remarks>
        /// <response code="200">Vehículos obtenidos exitosamente</response>
        /// <response code="404">No se encontró vehículo con esa capacidad</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("passenger-capacity/{passengerCapacity:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VehicleResponseDto>> GetByPassengerCapacity(int passengerCapacity)
        {
            try
            {
                var vehicle = await _vehicleService.GetByPassengerCapacityAsync(passengerCapacity);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehiculo con capacidad para '{PassengerCapacity}' pasajeros no encontrado", passengerCapacity);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con capacidad para {PassengerCapacity} pasajeros", passengerCapacity);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene vehículos filtrados por su tipo de vehículo
        /// </summary>
        /// <returns>Lista de vehículos del tipo especificado</returns>
        /// <remarks>
        /// Este endpoint devuelve vehículos filtrados por su tipo.
        /// 
        /// **Tipos de vehículo disponibles:**
        /// - **Camion**: Camión de carga
        /// - **Camioneta**: Camioneta utilitaria
        /// - **Moto**: Motocicleta
        /// - **Minibus**: Minibús de pasajeros
        /// </remarks>
        /// <response code="200">Vehículos obtenidos exitosamente</response>
        /// <response code="404">No se encontró vehículo de ese tipo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("Vehicle-Type/{vehicleType}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<VehicleResponseDto>> GetAllVehiclesByType(VehicleType vehicleType)
        {
            try
            {
                var vehicles = await _vehicleService.GetAllVehiclesByTypeAsync(vehicleType);
                
                if (vehicles == null || !vehicles.Any())
                {
                    return NotFound(ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse(
                        $"No se encontraron vehículos del tipo {vehicleType}"));
                }
                
                return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                    $"Vehículos del tipo {vehicleType} obtenidos correctamente", vehicles));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos por tipo {VehicleType}", vehicleType);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }


        /// <summary>
        /// Crea un nuevo vehículo.
        /// </summary>
        /// <param name="dto">Datos del vehículo a registrar</param>
        /// <remarks>
        /// <h2>Ejemplos de uso:</h2>
        /// <h3>1. Registro de Vehiculo:</h3>
        /// <code>
        /// POST 
        /// {
        ///     "driverId": 2,
        ///     "vehicleType" : "Camioneta",
        ///     "brand" : "Susuki",
        ///     "model" : "Vitara",
        ///     "year" : 2018,
        ///     "color" : "rojo"
        ///     "licensePlate" : "ACB2134"
        ///     "chassisNumber" : "ASDF23SFS323SSF"
        ///     "passengerCapacity" : 5,
        ///     "cargoCapacity" : 0,
        ///     "cargoVolume" : 0,
        ///     "operationalStatus" : "Disponible",
        ///     "currentLatitude" : 0
        ///     "currentLongitude" : 0,
        ///     "lastLocationUpdate" : "2025-09-13T12:44:50.707Z"
        ///     "estimatedAvailabityTime" : "2025-09-13T12:44:50.707Z"
        ///     "currentRoute" : "",
        ///     "scheduledDestination" : "",
        ///     "rentalRatePerHour" : 0,
        ///     "rentalRatePerKm" : 0,
        ///     "isAvailableForRental" : true,
        ///     "maintenanceNotes" : ""
        ///     "lastMaintenanceDate" : "2025-09-13T12:44:50.707Z"
        ///     "ownerType" : "Propio",
        ///     "isActive" : true
        /// }
        /// </code>
        /// </remarks>
        /// <response code="201">Vehículo creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Conductor no encontrado</response>
        /// <response code="409">La placa o chasis ya existen</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleResponseDto>>> Create([FromBody] CreateVehicleRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    _logger.LogWarning("Validación fallida al crear vehículo: {Errors}", 
                        string.Join(", ", errors));
                    
                    return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse(
                        "Datos de entrada inválidos", errors));
                }

                var vehicle = await _vehicleService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = vehicle.Id },
                    ApiResponse<VehicleResponseDto>.SuccessResponse("Vehículo creado correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Conductor no encontrado al crear vehículo");
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear vehículo");
                return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error de operación al crear vehículo: {Message}", ex.Message);
                return Conflict(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear vehículo");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza un vehículo existente.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="dto">Datos actualizados del vehículo</param>
        /// <returns>Vehículo actualizado</returns>
        /// <remarks>
        /// Este endpoint actualiza los datos de un vehículo existente.
        /// 
        /// **Restricciones:**
        /// - No se puede cambiar la placa de un vehículo en servicio activo
        /// - No se puede modificar el número de chasis
        /// - Algunos campos requieren autorización especial para modificar
        /// </remarks>
        /// <response code="200">Vehículo actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="409">Conflicto en la actualización</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleResponseDto>>> Update(int id, [FromBody] UpdateVehicleRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse("Datos de entrada inválidos", errors));
                }

                var vehicle = await _vehicleService.UpdateAsync(id, dto);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Vehículo actualizado correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado para actualizar", id);
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar vehículo con ID {VehicleId}", id);
                return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "Operación inválida al actualizar vehículo con ID {VehicleId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un vehículo existente.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// ⚠️ **ADVERTENCIA**: Este endpoint elimina permanentemente un vehículo del sistema.
        /// Esta operación no se puede deshacer y elimina todos los datos asociados al vehículo.
        /// Para una eliminación reversible, use el endpoint de soft-delete.
        /// 
        /// **Restricciones:**
        /// - Solo vehículos en estado "Inactivo" o "Deshabilitado" pueden ser eliminados
        /// - Vehículos con historial de servicios activos no pueden eliminarse
        /// - Solo usuarios administrativos pueden realizar esta operación
        /// </remarks>
        /// <response code="200">Vehículo eliminado exitosamente</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="409">No se puede eliminar el vehículo</response>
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
                await _vehicleService.DeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Vehículo eliminado correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede eliminar el vehículo con ID {VehicleId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza el estado operacional de un vehículo.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="dto">Nuevo estado operacional</param>
        /// <returns>Vehículo actualizado</returns>
        /// <remarks>
        /// Este endpoint permite cambiar el estado operacional de un vehículo.
        /// 
        /// **Transiciones de estado permitidas:**
        /// - Disponible → EnServicio, EnMantenimiento, Inactivo
        /// - EnServicio → Disponible, EnMantenimiento
        /// - EnMantenimiento → Disponible, Inactivo
        /// - Inactivo → Disponible, Deshabilitado
        /// </remarks>
        /// <response code="200">Estado operacional actualizado exitosamente</response>
        /// <response code="400">Datos de estado inválidos</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="409">Transición de estado no permitida</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id:int}/operational-status")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleResponseDto>>> UpdateOperationalStatus(int id, [FromBody] UpdateOperationalStatusVehicleRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse("Datos de estado inválidos", errors));
                }

                var updateDto = new UpdateVehicleRequestDto
                {
                    OperationalStatus = dto.OperationalStatus
                };

                var vehicle = await _vehicleService.UpdateAsync(id, updateDto);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Estado operacional actualizado correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado para actualizar estado", id);
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar estado del vehículo con ID {VehicleId}", id);
                return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "Transición de estado no permitida para vehículo con ID {VehicleId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Asigna un conductor temporal a un vehículo.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="driverId">ID del conductor</param>
        /// <returns>Vehículo actualizado</returns>
        /// <remarks>
        /// Este endpoint asigna un conductor específico a un vehículo.
        /// 
        /// **Validaciones:**
        /// - El conductor debe existir y estar activo
        /// - El vehículo debe estar disponible
        /// - El conductor debe tener licencia válida para el tipo de vehículo
        /// - No se puede asignar un conductor a múltiples vehículos activos simultáneamente
        /// </remarks>
        /// <response code="200">Conductor asignado exitosamente</response>
        /// <response code="400">Datos de asignación inválidos</response>
        /// <response code="404">Vehículo o conductor no encontrado</response>
        /// <response code="409">No se puede realizar la asignación</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("{id}/assign-driver/{driverId:int}")]
        [ProducesResponseType(typeof(ApiResponse<VehicleResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<VehicleResponseDto>>> AssignDriverToVehicle(int id, int driverId)
        {
            try
            {
                var vehicle = await _vehicleService.AssignDriverToVehicleAsync(id, driverId);
                return Ok(ApiResponse<VehicleResponseDto>.SuccessResponse("Conductor asignado correctamente", vehicle));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo o conductor no encontrado para asignación");
                return NotFound(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Error de validación al asignar conductor al vehículo con ID {VehicleId}", id);
                return BadRequest(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede asignar conductor al vehículo con ID {VehicleId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse<VehicleResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar conductor al vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<VehicleResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene los vehículos asignados a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <returns>Lista de vehículos asignados</returns>
        /// <remarks>
        /// Este endpoint devuelve todos los vehículos actualmente asignados a un conductor.
        /// Incluye vehículos en todos los estados operativos.
        /// </remarks>
        /// <response code="200">Vehículos asignados obtenidos exitosamente</response>
        /// <response code="404">No se encontraron vehículos asignados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("assigned-to-driver/{driverId:int}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VehicleResponseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VehicleResponseDto>>>> GetVehiclesByAssignedDriver(int driverId)
        {
            try
            {
                var vehicles = await _vehicleService.GetVehiclesByAssignedDriverAsync(driverId);
                
                if (vehicles == null || !vehicles.Any())
                {
                    return NotFound(ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse(
                        $"No se encontraron vehículos asignados al conductor con ID {driverId}"));
                }
                
                return Ok(ApiResponse<IEnumerable<VehicleResponseDto>>.SuccessResponse(
                    "Vehículos asignados obtenidos correctamente", vehicles));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos asignados al conductor {DriverId}", driverId);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<IEnumerable<VehicleResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina lógicamente un vehiculo (soft delete).
        /// </summary>
        /// <param name="id">ID del vehiculo a eliminar lógicamente</param>
        /// <remarks>
        /// <returns>Resultado de la operación</returns>
        /// <remarks>
        /// Este endpoint marca un vehículo como eliminado sin borrar sus datos de la base de datos.
        /// El vehículo queda oculto en el sistema pero puede ser reactivado posteriormente.
        /// Los datos permanecen en el sistema para propósitos de auditoría y reportes históricos.
        /// 
        /// **Restricciones:**
        /// - No se puede eliminar lógicamente un vehículo en servicio activo
        /// - Vehículos con servicios pendientes no pueden eliminarse
        /// </remarks>
        /// <response code="200">Vehículo eliminado lógicamente</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="409">No se puede eliminar en el estado actual</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> SoftDelete(int id)
        {
            try
            {
                await _vehicleService.SoftDeleteAsync(id);
                return Ok(ApiResponse.SuccessResponse("Vehículo eliminado lógicamente correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {VehicleId} no encontrado para eliminación lógica", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, 
                    "No se puede eliminar lógicamente el vehículo con ID {VehicleId}: {Message}", 
                    id, ex.Message);
                return Conflict(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente el vehículo con ID {VehicleId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}