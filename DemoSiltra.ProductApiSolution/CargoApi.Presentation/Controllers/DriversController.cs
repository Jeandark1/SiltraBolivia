using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriversController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DriverResponseDto>>> GetAllDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAllDriversAsync();
                return Ok(drivers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DriverResponseDto>> GetDriverById(int id)
        {
            try
            {
                var driver = await _driverService.GetDriverByIdAsync(id);
                return Ok(driver);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<DriverResponseDto>> GetDriverByUserId(int userId)
        {
            try
            {
                var driver = await _driverService.GetDriverByUserIdAsync(userId);
                return Ok(driver);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("license/{licenseNumber}")]
        public async Task<ActionResult<DriverResponseDto>> GetDriverByLicense(string licenseNumber)
        {
            try
            {
                var driver = await _driverService.GetDriverByLicenseAsync(licenseNumber);
                return Ok(driver);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<DriverResponseDto>>> GetDriversByStatus(VerificationStatus status)
        {
            try
            {
                var drivers = await _driverService.GetDriversByStatusAsync(status);
                return Ok(drivers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<DriverResponseDto>>> GetAvailableDrivers()
        {
            try
            {
                var drivers = await _driverService.GetAvailableDriversAsync();
                return Ok(drivers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DriverResponseDto>> CreateDriver([FromBody] CreateDriverRequestDto driverDto)
        {
            try
            {
                var createdDriver = await _driverService.CreateDriverAsync(driverDto);
                return CreatedAtAction(nameof(GetDriverById), new { id = createdDriver.Id }, createdDriver);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDriver(int id, [FromBody] UpdateDriverRequestDto driverDto)
        {
            try
            {
                await _driverService.UpdateDriverAsync(id, driverDto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDriver(int id)
        {
            try
            {
                await _driverService.DeleteDriverAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        /*

        [HttpPatch("{id}/verification-status")]
        public async Task<IActionResult> UpdateVerificationStatus(int id, [FromBody] UpdateVerificationStatusRequest request)
        {
            try
            {
                await _driverService.UpdateVerificationStatusAsync(id, request.Status, request.RejectionReason);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPatch("{id}/availability")]
        public async Task<IActionResult> ToggleAvailability(int id, [FromBody] bool isAvailable)
        {
            try
            {
                await _driverService.ToggleAvailabilityAsync(id, isAvailable);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

    public class UpdateVerificationStatusRequest
    {
        public VerificationStatus Status { get; set; }
        public string RejectionReason { get; set; }
    }
    */

        // activador de driver
        [HttpPatch("{id}/activatestatus")]
        public async Task<IActionResult> ActivateDriver(int id, [FromBody] bool isActive)
        {
            try
            {
                await _driverService.ChangeDriverStatusAsync(id, isActive);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // verificacion de driver
        [HttpPatch("{id}/changeverificationstatusdriver")]
        public async Task<IActionResult> ChangeVerificationDriver(int id, [FromBody] VerificationStatus status)
        {
            try
            {
                await _driverService.ChangeVerificationStatusAsync(id, status);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

    }
}