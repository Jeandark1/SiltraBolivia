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
        private readonly IDriverRepository _driverRepository;
        private readonly IVehicleDocumentRepository _vehicleDocumentRepository;
        private readonly IMapper _mapper;

        // Constructor
        public VehicleService(IVehicleRepository vehicleRepository, IDriverRepository driverRepository, IVehicleDocumentRepository vehicleDocumentRepository, IMapper mapper)
        {
            _vehicleRepository = vehicleRepository;
            _driverRepository = driverRepository;
            _vehicleDocumentRepository = vehicleDocumentRepository;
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
        public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesWithDetailsAsync()
        {
            var vehicles = await _vehicleRepository.GetAllVehiclesWithDetailsAsync();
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

        // Eliminar logicamente el Documento de la empresa
        public async Task SoftDeleteAsync(int id)
        {
            var entity = await _vehicleRepository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Vehiculo con ID {id} no encontrado");

            entity.DateDeletionAt = DateTime.UtcNow;
            entity.UserDeletion = "system";
            entity.Status = "VEHICULO ELIMINADO LOGICAMENTE";

            await _vehicleRepository.UpdateAsync(entity);
            
            if (entity.Documents != null && entity.Documents.Any())
            {
                foreach (var document in entity.Documents.Where(d => d.DateDeletionAt == null))
                {
                    document.DateDeletionAt = DateTime.UtcNow;
                    document.UserDeletion = "system";
                    document.Status = "DOCUMENTO ELIMINADO POR ELIMINACION DE VEHICULO";
                    document.IsActive = false;
                    
                    await _vehicleDocumentRepository.UpdateAsync(document);
                }
            }

            var success = await _vehicleRepository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Vehiculo con ID: {id} no encontrado");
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

        // Obtener vehiculo por cantidad de pasajeros
        public async Task<VehicleResponseDto> GetByPassengerCapacityAsync(int passengerCapacity)
        {
            var vehicle = await _vehicleRepository.GetByPassengerCapacityAsync(passengerCapacity);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con capacidad para {passengerCapacity} pasajeros no encontrado.");

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Metodo para obtener todos los vehiculos segun su tipo 
        public async Task<IEnumerable<VehicleResponseDto>> GetAllVehiclesByTypeAsync(VehicleType vehicleType)
        {
            var vehicles = await _vehicleRepository.GetAllVehiclesByTypeAsync(vehicleType);
            return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
        }

        // Actualizar el estado operacional de un vehiculo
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
        
        //Asignacion de vehiculo a un conductor temporal
        public async Task<VehicleResponseDto> AssignDriverToVehicleAsync(int vehicleId, int driverId)
        {
            // Obtener el vehículo para verificar el dueño original
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
            if (vehicle == null)
                throw new KeyNotFoundException($"Vehículo con ID {vehicleId} no encontrado.");

            // Validar que el conductor a asignar no sea el dueño original del vehículo
            if (vehicle.DriverId == driverId)
            {
                throw new ArgumentException("No se puede asignar el vehículo temporalmente al mismo dueño del vehículo.");
            }

            // Validar que el conductor existe
            await ValidateDriverAsync(driverId);

            var success = await _vehicleRepository.AssignDriverToVehicleAsync(vehicleId, driverId);
            if (!success)
                throw new Exception("No se pudo asignar el conductor al vehículo");

            return _mapper.Map<VehicleResponseDto>(vehicle);
        }

        // Obtener vehiculos que se encuentran asignados a otros conductores
        public async Task<IEnumerable<VehicleResponseDto>> GetVehiclesByAssignedDriverAsync(int driverId)
        {
            var vehicles = await _vehicleRepository.GetVehiclesByAssignedDriverAsync(driverId);
            return _mapper.Map<IEnumerable<VehicleResponseDto>>(vehicles);
        }

        // Metodo para validar la existencia del conductor atravez de su ID
        private async Task ValidateDriverAsync(int? driverId)
        {
            if (!driverId.HasValue || driverId.Value <= 0)
                throw new ArgumentException("DriverId es requerido");

            var driver = await _driverRepository.GetByIdAsync(driverId.Value);

            if (driver == null)
                throw new KeyNotFoundException($"Conductor con ID {driverId} no encontrado");

            //if (!driver.IsActive)
            //throw new KeyNotFoundException($"El conductor con ID {driverId} no está activo");
        }
    }
}