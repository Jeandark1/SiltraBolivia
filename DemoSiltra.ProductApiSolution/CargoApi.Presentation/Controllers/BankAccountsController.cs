using Microsoft.AspNetCore.Mvc;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Application.DTOs;
using CargoApi.Application.Common;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

namespace CargoApi.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankAccountsController : ControllerBase
    {
        private readonly IBankAccountService _bankAccountService;
        private readonly ILogger<BankAccountsController> _logger;

        public BankAccountsController(IBankAccountService bankAccountService, ILogger<BankAccountsController> logger)
        {
            _bankAccountService = bankAccountService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene una cuenta bancaria por su ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<BankAccountResponseDto>>> GetBankAccountById(int id)
        {
            try
            {
                var bankAccount = await _bankAccountService.GetBankAccountByIdAsync(id);
                return Ok(ApiResponse<BankAccountResponseDto>.SuccessResponse("Cuenta bancaria obtenida correctamente", bankAccount));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cuenta bancaria con ID {BankAccountId} no encontrada", id);
                return NotFound(ApiResponse<BankAccountResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cuenta bancaria con ID {BankAccountId}", id);
                return StatusCode(500, ApiResponse<BankAccountResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene todas las cuentas bancarias de un usuario
        /// </summary>
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<BankAccountResponseDto>>>> GetBankAccountsByUserId(int userId)
        {
            try
            {
                var bankAccounts = await _bankAccountService.GetBankAccountsByUserIdAsync(userId);
                return Ok(ApiResponse<IEnumerable<BankAccountResponseDto>>.SuccessResponse("Cuentas bancarias obtenidas correctamente", bankAccounts));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "No se encontraron cuentas bancarias para el usuario con ID {UserId}", userId);
                return NotFound(ApiResponse<IEnumerable<BankAccountResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cuentas bancarias para el usuario con ID {UserId}", userId);
                return StatusCode(500, ApiResponse<IEnumerable<BankAccountResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene las cuentas bancarias activas de un usuario
        /// </summary>
        [HttpGet("user/{userId}/active")]
        public async Task<ActionResult<ApiResponse<IEnumerable<BankAccountResponseDto>>>> GetActiveBankAccountsByUserId(int userId)
        {
            try
            {
                var bankAccounts = await _bankAccountService.GetActiveBankAccountsByUserIdAsync(userId);
                return Ok(ApiResponse<IEnumerable<BankAccountResponseDto>>.SuccessResponse("Cuentas bancarias activas obtenidas correctamente", bankAccounts));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "No se encontraron cuentas bancarias activas para el usuario con ID {UserId}", userId);
                return NotFound(ApiResponse<IEnumerable<BankAccountResponseDto>>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cuentas bancarias activas para el usuario con ID {UserId}", userId);
                return StatusCode(500, ApiResponse<IEnumerable<BankAccountResponseDto>>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea una nueva cuenta bancaria
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<BankAccountResponseDto>>> CreateBankAccount([FromBody] CreateBankAccountRequestDto bankAccountDto)
        {
            try
            {
                var createdBankAccount = await _bankAccountService.CreateBankAccountAsync(bankAccountDto);
                return CreatedAtAction(nameof(GetBankAccountById), new { id = createdBankAccount.Id },
                    ApiResponse<BankAccountResponseDto>.SuccessResponse("Cuenta bancaria creada correctamente", createdBankAccount));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Error al crear cuenta bancaria: {Message}", ex.Message);
                return NotFound(ApiResponse<BankAccountResponseDto>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error al crear cuenta bancaria: {Message}", ex.Message);
                return Conflict(ApiResponse<BankAccountResponseDto>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear cuenta bancaria");
                return StatusCode(500, ApiResponse<BankAccountResponseDto>.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Actualiza una cuenta bancaria existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateBankAccount(int id, [FromBody] UpdateBankAccountRequestDto bankAccountDto)
        {
            try
            {
                await _bankAccountService.UpdateBankAccountAsync(id, bankAccountDto);
                return Ok(ApiResponse.SuccessResponse("Cuenta bancaria actualizada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cuenta bancaria con ID {BankAccountId} no encontrada para actualizar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar cuenta bancaria con ID {BankAccountId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina una cuenta bancaria permanentemente
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteBankAccount(int id)
        {
            try
            {
                await _bankAccountService.DeleteBankAccountAsync(id);
                return Ok(ApiResponse.SuccessResponse("Cuenta bancaria eliminada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cuenta bancaria con ID {BankAccountId} no encontrada para eliminar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error al eliminar cuenta bancaria: {Message}", ex.Message);
                return BadRequest(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar cuenta bancaria con ID {BankAccountId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Desactiva una cuenta bancaria
        /// </summary>
        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult<ApiResponse>> DeactivateBankAccount(int id)
        {
            try
            {
                await _bankAccountService.DeactivateBankAccountAsync(id);
                return Ok(ApiResponse.SuccessResponse("Cuenta bancaria desactivada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cuenta bancaria con ID {BankAccountId} no encontrada para desactivar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al desactivar cuenta bancaria con ID {BankAccountId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Reactiva una cuenta bancaria
        /// </summary>
        [HttpPatch("{id}/reactivate")]
        public async Task<ActionResult<ApiResponse>> ReactivateBankAccount(int id)
        {
            try
            {
                await _bankAccountService.ReactivateBankAccountAsync(id);
                return Ok(ApiResponse.SuccessResponse("Cuenta bancaria reactivada correctamente"));
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Cuenta bancaria con ID {BankAccountId} no encontrada para reactivar", id);
                return NotFound(ApiResponse.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al reactivar cuenta bancaria con ID {BankAccountId}", id);
                return StatusCode(500, ApiResponse.ErrorResponse("Error interno del servidor"));
            }
        }
    }
}