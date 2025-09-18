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
        /// Obtiene un vehiculo por su ID
        /// </summary>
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
        /// Obtiene todos los vehiculos registrados
        /// </summary>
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
        /// Obtiene un vehiculo por su ID de conductor
        /// </summary>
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
        /// Obtiene vehiculos por su estado operativo
        /// </summary>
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
        /// Obtiene un vehiculo por su placa
        /// </summary>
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
        /// Obtiene un vehiculo por su numero de chasis
        /// </summary>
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
        /// Obtiene un vehiculo por su capacidad de pasajeros
        /// </summary>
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
        /// Crea un nuevo vehiculo
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<VehicleResponseDto>> Create([FromBody] CreateVehicleRequestDto dto)
        {

            try
            {
                //  Validar que el conductor exista

                // Validar que la placa y el numero de chasis sean unicos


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
        /// Actualiza un vehiculo existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<VehicleResponseDto>> Update(int id, [FromBody] UpdateVehicleRequestDto dto)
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
        /// Elimina un vehiculo existente
        /// </summary>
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
        /// Actualiza el estado operacional de un vehículo 
        /// </summary>
        [HttpPatch("{id}/operational-status")]
        public async Task<ActionResult<VehicleResponseDto>> UpdateOperationalStatus(int id, [FromBody] UpdateOperationalStatusVehicleRequestDto dto)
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
        /// Asigna un conductor temporal a un vehículo
        /// </summary>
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
        /// Obtiene los vehículos asignados a un conductor específico
        /// </summary>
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
    }
}