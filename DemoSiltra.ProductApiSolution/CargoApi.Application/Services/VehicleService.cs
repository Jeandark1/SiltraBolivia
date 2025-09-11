using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.VehicleEnums;

namespace CargoApi.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;

        private readonly IUserRepository _userRepository;

        private readonly IMapper _mapper;

        // Constructor
        public VehicleService(IVehicleRepository vehicleRepository, IUserRepository userRepository, IMapper mapper)
        {
            _vehicleRepository = vehicleRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        // Metodos CRUD y otros
        // Obtener vehiculos por id con detalles
        public async Task<VehicleResponseDto> GetByIdAsync(int id)
        {
            var vehicle = await GetWithDetailsAsync(id);
            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Metodo para obtener el vehiculo con detalles
        public async Task<Vehicle> GetWithDetailsAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetWithDetailsAsync(id);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");

            return vehicle;
        }

        // Obtener todos los vehiculos
        public async Task<IEnumerable<VehicleResponseDto>> GetAllAsync()
        {
            var vehicles = await _vehicleRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
        }

        // Obtener vehiculos por id del conductor
        public async Task<IEnumerable<VehicleResponseDto>> GetByDriverIdAsync(int driverId)
        {
            var vehicles = await _vehicleRepository.GetByDriverIdAsync(driverId);
            return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
        }

        // Obtener vehiculos por estado operacional
        public async Task<IEnumerable<VehicleResponseDto>> GetByOperationalStatusAsync(OperationalStatus status)
        {
            var vehicles = await _vehicleRepository.GetByOperationalStatusAsync(status);
            return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
        }

        // Crear nuevo vehiculo
        public async Task<VehicleResponseDto> CreateAsync(CreateVehicleRequestDto dto)
        {
            // Validar la existencia del conductor
            await ValidateDriverAsync(dto.DriverId);

            // Validar placa única
            if (await _vehicleRepository.LicensePlateExistsAsync(dto.LicensePlate))
                throw new ArgumentException("La placa ya está en uso.");

            // Validar número de chasis único (si se proporciona)
            if (!string.IsNullOrEmpty(dto.ChassisNumber) && await _vehicleRepository.ChassisNumberExistsAsync(dto.ChassisNumber))
                throw new ArgumentException("El número de chasis ya está en uso.");

            var vehicle = _mapper.Map<Vehicle>(dto);
            vehicle.UserRegistry = "system"; // O obtener del contexto actual
            var createdVehicle = await _vehicleRepository.AddAsync(vehicle);
            return _mapper.Map<VehicleResponseDto>(createdVehicle);
        }

        // Actualizar vehiculo
        public async Task<VehicleResponseDto> UpdateAsync(int id, UpdateVehicleRequestDto dto)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");

            // Validar placa única (excluyendo el vehículo actual)
            if (dto.LicensePlate != null && await _vehicleRepository.LicensePlateExistsAsync(dto.LicensePlate, id))
                throw new ArgumentException("La placa ya está en uso.");

            // Validar número de chasis único (excluyendo el vehículo actual)
            if (dto.ChassisNumber != null && await _vehicleRepository.ChassisNumberExistsAsync(dto.ChassisNumber, id))
                throw new ArgumentException("El número de chasis ya está en uso.");

            _mapper.Map(dto, vehicle);
            await _vehicleRepository.UpdateAsync(vehicle);
            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Eliminar vehiculo
        public async Task DeleteAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");

            await _vehicleRepository.DeleteAsync(vehicle);
        }

        // Obtener vehiculo por placa
        public async Task<VehicleResponseDto> GetByLicensePlateAsync(string licensePlate)
        {
            var vehicle = await _vehicleRepository.GetByLicensePlateAsync(licensePlate);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con placa {licensePlate} no encontrado.");

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Obtener vehiculo por numero de chasis
        public async Task<VehicleResponseDto> GetByChassisNumberAsync(string chassisNumber)
        {
            var vehicle = await _vehicleRepository.GetByChassisNumberAsync(chassisNumber);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con número de chasis {chassisNumber} no encontrado.");

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        public async Task<VehicleResponseDto> GetByPassengerCapacityAsync(int passengerCapacity)
        {
            var vehicle = await _vehicleRepository.GetByPassengerCapacityAsync(passengerCapacity);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con capacidad para {passengerCapacity} pasajeros no encontrado.");

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        public async Task<VehicleResponseDto> UpdateOperationalStatusAsync(int id, OperationalStatus status)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con ID {id} no encontrado.");

            //Validar que el nuevo estado sea diferente al actual

            if (!Enum.IsDefined(typeof(OperationalStatus), status))
                throw new ArgumentException($"Estado operacional {status} no válido");

            vehicle.OperationalStatus = status;
            await _vehicleRepository.UpdateAsync(vehicle);

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Metodo para validar la existencia del conductor atravez de su ID
        private async Task ValidateDriverAsync(int? driverId) {
            if (!driverId.HasValue || driverId.Value <= 0)
                throw new ArgumentException("DriverId es requerido");

            //Obtener el usuario con detalles para verificar si tiene perfil de conductor
            var user = await _userRepository.GetByExternalIdWithDetailsAsync(driverId.Value);

            if (user == null)
                throw new KeyNotFoundException($"Usuarios con External ID {driverId} no encontrado");

            if (user.Driver == null)
                throw new InvalidOperationException($"El usuario con ID {driverId} no tiene perfil de conducto");

            if (!user.Driver.IsActive)
                throw new InvalidProgramException($"El conductor con ID {driverId} no esta activo");
        }
    }
}