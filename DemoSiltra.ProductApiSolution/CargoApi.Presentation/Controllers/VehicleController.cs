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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetAll()
        {
            try
            {
                var vehicles = await _vehicleService.GetAllAsync();
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los vehículos");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpGet("driver/{driverId}")]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByDriverId(int driverId)
        {
            try
            {
                var vehicles = await _vehicleService.GetByDriverIdAsync(driverId);
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos del conductor {DriverId}", driverId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetByOperationalStatus(OperationalStatus status)
        {
            try
            {
                var vehicles = await _vehicleService.GetByOperationalStatusAsync(status);
                return Ok(vehicles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículos por estado operativo {Status}", status);
                return StatusCode(500, "Error interno del servidor");
            }
        }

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
                _logger.LogWarning(ex, "Vehículo con placa {LicensePlate} no encontrado", licensePlate);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con placa {LicensePlate}", licensePlate);
                return StatusCode(500, "Error interno del servidor");
            }
        }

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
                _logger.LogWarning(ex, "Vehículo con número de chasis {ChassisNumber} no encontrado", chassisNumber);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener vehículo con número de chasis {ChassisNumber}", chassisNumber);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost]
        public async Task<ActionResult<VehicleResponseDto>> Create([FromBody] CreateVehicleRequestDto dto)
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
    }
}