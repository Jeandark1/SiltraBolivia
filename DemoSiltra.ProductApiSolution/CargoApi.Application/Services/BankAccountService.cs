// CargoApi.Application/Services/BankAccountService.cs
using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;

namespace CargoApi.Application.Services
{
    public class BankAccountService : IBankAccountService
    {
        private readonly IBankAccountRepository _bankAccountRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public BankAccountService(
            IBankAccountRepository bankAccountRepository,
            IUserRepository userRepository,
            IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _bankAccountRepository = bankAccountRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        public async Task<BankAccountResponseDto> GetBankAccountByIdAsync(int id)
        {
            var bankAccount = await _bankAccountRepository.GetByIdAsync(id, ba => ba.User);
            if (bankAccount == null)
                throw new KeyNotFoundException($"Cuenta bancaria con ID {id} no encontrada");

            return _mapper.Map<BankAccountResponseDto>(bankAccount);
        }

        public async Task<IEnumerable<BankAccountResponseDto>> GetBankAccountsByUserIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {userId} no encontrado");

            var bankAccounts = await _bankAccountRepository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BankAccountResponseDto>>(bankAccounts);
        }

        public async Task<IEnumerable<BankAccountResponseDto>> GetActiveBankAccountsByUserIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {userId} no encontrado");

            var bankAccounts = await _bankAccountRepository.GetActiveAccountsByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<BankAccountResponseDto>>(bankAccounts);
        }

        public async Task<BankAccountResponseDto> CreateBankAccountAsync(CreateBankAccountRequestDto bankAccountDto)
        {
            // Verificar si el usuario existe
            var user = await _userRepository.GetByIdAsync(bankAccountDto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {bankAccountDto.UserId} no encontrado");

            // Verificar si ya existe una cuenta con el mismo número
            var existingAccount = await _bankAccountRepository.GetByAccountNumberAsync(bankAccountDto.BankAccountNumber);
            if (existingAccount != null)
                throw new InvalidOperationException("Ya existe una cuenta bancaria con este número");

            var bankAccount = _mapper.Map<BankAccount>(bankAccountDto);

            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            bankAccount.UserRegistry = currentUserId ?? "system";

            var createdAccount = await _bankAccountRepository.AddAsync(bankAccount);
            return _mapper.Map<BankAccountResponseDto>(createdAccount);
        }

        public async Task UpdateBankAccountAsync(int id, UpdateBankAccountRequestDto bankAccountDto)
        {
            var bankAccount = await _bankAccountRepository.GetByIdAsync(id);
            if (bankAccount == null)
                throw new KeyNotFoundException($"Cuenta bancaria con ID {id} no encontrada");

            _mapper.Map(bankAccountDto, bankAccount);

            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            bankAccount.UserModification = currentUserId;
            bankAccount.UpdatedAt = DateTime.UtcNow;

            await _bankAccountRepository.UpdateAsync(bankAccount);
        }

        public async Task DeleteBankAccountAsync(int id)
        {
            var bankAccount = await _bankAccountRepository.GetByIdAsync(id);
            if (bankAccount == null)
                throw new KeyNotFoundException($"Cuenta bancaria con ID {id} no encontrada");

            var result = await _bankAccountRepository.DeleteAsync(bankAccount);
            if (!result)
                throw new InvalidOperationException("No se pudo eliminar la cuenta bancaria");
        }

        public async Task DeactivateBankAccountAsync(int id)
        {
            var result = await _bankAccountRepository.DeactivateAccountAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Cuenta bancaria con ID {id} no encontrada");
        }

        public async Task ReactivateBankAccountAsync(int id)
        {
            var result = await _bankAccountRepository.ReactivateAccountAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Cuenta bancaria con ID {id} no encontrada");
        }
    }
}