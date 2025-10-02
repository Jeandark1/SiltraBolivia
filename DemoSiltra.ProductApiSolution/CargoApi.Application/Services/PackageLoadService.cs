using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Services
{
    public class PackageLoadService : IPackageLoadService
    {
        private readonly IPackageLoadRepository _repository;
        private readonly IMapper _mapper;
        
        public PackageLoadService(IPackageLoadRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Obtene un paquete por su id
        public async Task<PackageLoadResponseDto> GetByIdAsync(int id)
        {
            var package = await _repository.GetWithDetailsAsync(id);
            if (package == null)
                throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
            return _mapper.Map<PackageLoadResponseDto>(package);
        }

        // Obtener todos los paquetes con filtros
        public async Task<IEnumerable<PackageLoadListItemDto>> GetAllAsync(PackageLoadFilterDto filter)
        {
            var packages = await _repository.GetAllAsync();
            // Aquí podrías aplicar filtros adicionales si no usas IQueryable
            return _mapper.Map<IEnumerable<PackageLoadListItemDto>>(packages);
        }

        // Crear un paquete
        public async Task<PackageLoadDetailResponseDto> CreateAsync(CreatePackageLoadRequestDto dto)
        {
            var entity = _mapper.Map<PackageLoad>(dto);
            var created = await _repository.AddAsync(entity);
            return _mapper.Map<PackageLoadDetailResponseDto>(created);
        }

        // Actualizar el paquete
        public async Task UpdateAsync(int id, UpdatePackageLoadRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UserModification = "system";
            entity.Status = "MODIFICADO POR USUARIO";

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
        }

        // Eliminar el paquete 
        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");
            await _repository.DeleteAsync(entity);
        }

        // Eliminar de manera logica un paquete
        public async Task SoftDeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Paquete con ID {id} no encontrado");

            entity.DateDeletionAt = DateTime.UtcNow;
            entity.UserDeletion = "system";
            entity.Status = "PAQUETE ELIMINADO LOGICAMENTE";

            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Paquete con ID: {id} no encontrado");
        }

        // Asignar paquete a vehiculo
        public async Task AssignVehicleAsync(int packageId, AssignVehicleToPackageRequestDto dto)
        {
            var success = await _repository.AssignVehicleAsync(packageId, dto.VehicleId, dto.AssignedById);
            if (!success)
                throw new Exception("No se pudo asignar el vehículo al paquete");
        }

        // Actualizar el estado de un paquete
        public async Task UpdateStatusAsync(int packageId, UpdatePackageStatusRequestDto dto)
        {
            var success = await _repository.UpdateStatusAsync(packageId, dto.UpdatedById, dto.StatusNotes, (int)dto.PackStatusProcess);
            if (!success)
                throw new Exception("No se pudo actualizar el estado del paquete");
        }

        // Registrar un paquete como pagado
        public async Task MarkAsPaidAsync(int packageId, MarkPackageAsPaidRequestDto dto)
        {
            var success = await _repository.MarkAsPaidAsync(packageId, dto.MarkedById, dto.ActualPaymentAmount, dto.PaymentDate);
            if (!success)
                throw new Exception("No se pudo marcar el paquete como pagado");
        }

        // Actualizar la ubicacion de un paquete
        public async Task UpdateLocationAsync(int packageId, UpdatePackageLocationRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(packageId);
            if (entity == null)
                throw new KeyNotFoundException($"Paquete con ID {packageId} no encontrado");

            await _repository.UpdateAsync(entity);
        }
    }
}