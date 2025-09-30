using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Enums;
using CargoApi.Application.Common;
using System.ComponentModel.DataAnnotations;
using CargoApi.Application.Interfaces.Services;
using static CargoApi.Domain.Enums.VehicleEnums;

namespace CargoApi.Presentation.Controllers
{
    /// <summary>
    /// Endpoints para gestionar el catálogo de vehículos.
    /// </summary>
    /// <remarks>
    /// Incluye operaciones de creación, actualización, eliminación y filtrado por distintos criterios
    /// (placa, chasis, capacidad, tipo de vehículo, etc.).
    /// </remarks>
    [ApiController]
    [Route("api/[controller]")]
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
        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleResponseDto>> GetById(int id)
        {
            try
            {
                var vehicle = await _vehicleService.GetByIdAsync(id);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene todos los vehículos registrados.
        /// </summary>
        /// <remarks>
        /// Retorna una lista con todos los vehículos, incluyendo información de conductor y estado.
        /// </remarks>
        /// <response code="200">Listado de vehículos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetAll()
        {
            try
            {
                var vehicles = await _vehicleService.GetAllVehiclesWithDetailsAsync();
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los vehículos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene vehículos por ID de conductor.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <response code="200">Lista de vehículos del conductor</response>
        /// <response code="404">No se encontraron vehículos para el conductor</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByDriverId(int driverId)
        {
            try
            {
                //Verificar si la lista de vehiculos esta vacia
                var vehicles = await _vehicleService.GetByDriverIdAsync(driverId);
                if (vehicles == null || !vehicles.Any())
                    return NotFound("No se encontraron vehículos para el conductor o no se encontró al conductor");
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos del conductor {DriverId}", driverId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene vehículos filtrados por estado operativo.
        /// </summary>
        /// <param name="status">Estado operativo (Active, Inactive, Maintenance, etc.)</param>
        /// <response code="200">Vehículos encontrados</response>
        /// <response code="404">No se encontraron vehículos con ese estado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByOperationalStatus(OperationalStatus status)
        {
            try
            {
                var vehicles = await _vehicleService.GetByOperationalStatusAsync(status);
                if (vehicles == null || !vehicles.Any())
                    return NotFound($"No se encontraron vehiculos con el estado operativo {status}");
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos por estado operativo {Status}", status);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su número de placa.
        /// </summary>
        /// <param name="licensePlate">Número de placa del vehículo</param>
        /// <response code="200">Vehículo encontrado</response>
        /// <response code="404">No existe vehículo con esa placa</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("license-plate/{licensePlate}")]
        public async Task<ActionResult<VehicleResponseDto>> GetByLicensePlate(string licensePlate)
        {
            try
            {
                var vehicle = await _vehicleService.GetByLicensePlateAsync(licensePlate);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con placa '{LicensePlate}' no encontrado", licensePlate);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con placa {LicensePlate}", licensePlate);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su número de chasis.
        /// </summary>
        /// <param name="chassisNumber">Número de chasis</param>
        /// <response code="200">Vehículo encontrado</response>
        /// <response code="404">No existe vehículo con ese número de chasis</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("chassis-number/{chassisNumber}")]
        public async Task<ActionResult<VehicleResponseDto>> GetByChassisNumber(string chassisNumber)
        {
            try
            {
                var vehicle = await _vehicleService.GetByChassisNumberAsync(chassisNumber);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con número de chasis '{ChassisNumber}' no encontrado", chassisNumber);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con número de chasis {ChassisNumber}", chassisNumber);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene un vehículo por su capacidad de pasajeros.
        /// </summary>
        /// <param name="passengerCapacity">Número de pasajeros</param>
        /// <response code="200">Vehículo encontrado</response>
        /// <response code="404">No se encontró vehículo con esa capacidad</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("passenger-capacity/{passengerCapacity}")]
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
        /// <param name="vehicleType">Tipo de Vehiculo (Camion, Camioneta, Moto, Minibus) </param>
        /// <response code="200">Tipos de vehiculos encontrados</response>
        /// <response code="404">No se encontró vehículo de ese tipo</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("Vehicle-Type/{vehicleType}")]
        public async Task<ActionResult<VehicleResponseDto>> GetAllVehiclesByType(VehicleType vehicleType)
        {
            try
            {
                var vehicles = await _vehicleService.GetAllVehiclesByTypeAsync(vehicleType);
                if (vehicles == null || !vehicles.Any())
                    return NotFound($"No se encontraron vehiculos con el Tipo {vehicleType}");
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos por tipo de vehiculo {vehicleType}", vehicleType);
                return StatusCode(500, "Error interno del servidor");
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
        /// <response code="201">Vehículo creado correctamente</response>
        /// <response code="400">Datos inválidos o duplicados</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        public async Task<ActionResult<VehicleResponseDto>> Create([FromQuery] CreateVehicleRequestDto dto)
        {
            try
            {
                var vehicle = await _vehicleService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear vehículo");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear vehículo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza un vehículo existente.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="dto">Datos actualizados del vehículo</param>
        /// <response code="200">Vehículo actualizado</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="400">Datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPut("{id}")]
        public async Task<ActionResult<VehicleResponseDto>> Update(int id, [FromQuery] UpdateVehicleRequestDto dto)
        {
            try
            {
                var vehicle = await _vehicleService.UpdateAsync(id, dto);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {Id} no encontrado para actualizar", id);
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar vehículo con ID {Id}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina un vehículo existente.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <response code="204">Vehículo eliminado</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _vehicleService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {Id} no encontrado para eliminar", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza el estado operacional de un vehículo.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="dto">Nuevo estado operacional</param>
        /// <response code="200">Estado actualizado</response>
        /// <response code="404">Vehículo no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/operational-status")]
        public async Task<ActionResult<VehicleResponseDto>> UpdateOperationalStatus(int id, [FromQuery] UpdateOperationalStatusVehicleRequestDto dto)
        {
            try
            {
                var statusDto = new UpdateVehicleRequestDto
                {
                    OperationalStatus = dto.OperationalStatus
                };

                var vehicle = await _vehicleService.UpdateAsync(id, statusDto);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo con ID {Id} no encontrado", id);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar vehículo con ID {Id}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Asigna un conductor temporal a un vehículo.
        /// </summary>
        /// <param name="id">ID del vehículo</param>
        /// <param name="driverId">ID del conductor</param>
        /// <response code="200">Conductor asignado correctamente</response>
        /// <response code="404">Vehículo o conductor no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost("{id}/assign-driver/{driverId}")]
        public async Task<ActionResult<VehicleResponseDto>> AssignDriverToVehicle(int id, int driverId)
        {
            try
            {
                var vehicle = await _vehicleService.AssignDriverToVehicleAsync(id, driverId);
                return Ok(vehicle);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Vehículo o conductor no encontrado");
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar conductor al vehículo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene los vehículos asignados a un conductor específico.
        /// </summary>
        /// <param name="driverId">ID del conductor</param>
        /// <response code="200">Lista de vehículos asignados</response>
        /// <response code="404">No se encontraron vehículos para ese conductor</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("assigned-to-driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetVehiclesByAssignedDriver(int driverId)
        {
            try
            {
                var vehicles = await _vehicleService.GetVehiclesByAssignedDriverAsync(driverId);
                if (vehicles == null || !vehicles.Any())
                    return NotFound($"No se encontraron vehículos asignados al conductor con ID {driverId}");

                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos asignados al conductor {DriverId}", driverId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina lógicamente un vehiculo (soft delete).
        /// </summary>
        /// <remarks>
        /// El vehiculo no se elimina físicamente de la base de datos, solo se marca como eliminada.
        /// </remarks>
        /// <param name="id">ID del vehiculo a eliminar lógicamente</param>
        /// <response code="200">Vehiculo legal marcado como eliminada</response>
        /// <response code="404">Vehiculo legal no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPatch("{id}/soft-delete")]
        public async Task<ActionResult> SoftDelete(int id)
        {
            await _vehicleService.SoftDeleteAsync(id);
            return Ok();
        }
    }
}