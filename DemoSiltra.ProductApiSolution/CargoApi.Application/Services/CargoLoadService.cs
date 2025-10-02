using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoApi.Application.Services
{
    public class CargoLoadService : ICargoLoadService
    {
        private readonly ICargoLoadRepository _repository;
        private readonly IMapper _mapper;

        public CargoLoadService(ICargoLoadRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CargoLoadResponseDto> GetByIdAsync(int id)
        {
            var entity = await _repository.GetWithDetailsAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");
            return _mapper.Map<CargoLoadResponseDto>(entity);
        }

        public async Task<IEnumerable<CargoLoadResponseDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
        }

        public async Task<IEnumerable<CargoLoadResponseDto>> GetByDriverIdAsync(int driverId)
        {
            var list = await _repository.GetByDriverIdAsync(driverId);
            return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
        }

        public async Task<IEnumerable<CargoLoadResponseDto>> GetByVehicleIdAsync(int vehicleId)
        {
            var list = await _repository.GetByVehicleIdAsync(vehicleId);
            return _mapper.Map<IEnumerable<CargoLoadResponseDto>>(list);
        }

        public async Task<CargoLoadResponseDto> CreateAsync(CreateCargoLoadRequestDto dto)
        {
            var entity = _mapper.Map<CargoLoad>(dto);
            var created = await _repository.AddAsync(entity);
            return _mapper.Map<CargoLoadResponseDto>(created);
        }

        public async Task UpdateAsync(int id, UpdateCargoLoadRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");

            entity.UpdatedAt = DateTime.UtcNow;
            entity.UserModification = "system";
            entity.Status = "MODIFICADO POR USUARIO";
            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
        }

        public async Task CancelAsync(int id, CancelCargoLoadRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");

            entity.CancellationReason = dto.CancellationReason;
            entity.CancelledById = dto.CancelledById;
            entity.IsActive = false;

            await _repository.UpdateAsync(entity);
        }

        public async Task CompleteAsync(int id, CompleteCargoLoadRequestDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");

            entity.CompletedAt = DateTime.UtcNow;
            entity.IsActive = false;

            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");

            await _repository.DeleteAsync(entity);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
                throw new KeyNotFoundException($"Carga con ID {id} no encontrada");

            result.DateDeletionAt = DateTime.UtcNow;
            result.UserDeletion = "system";
            result.IsActive = false;
            result.Status = "ELIMINADO CORRECTAMENTE";

            var success = await _repository.SoftDeleteAsync(id);
            if (!success)
                throw new KeyNotFoundException($"Carga con ID: {id} no encontrado");
        }
    }
}