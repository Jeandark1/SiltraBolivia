using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces;
using CargoApi.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;
using static CargoApi.Domain.Enums.UserEnums;

namespace CargoApi.Application.Services
{
    public class CompanyLegalRepresentativeService : ICompanyLegalRepresentativeService
    {
        private readonly ICompanyLegalRepresentativeRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyLegalRepresentativeService> _logger;
        public CompanyLegalRepresentativeService(ICompanyLegalRepresentativeRepository repository, IMapper mapper, ILogger<CompanyLegalRepresentativeService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        // Obtener representante legal por su ID
        public async Task<CompanyLegalRepresentativeResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Obteniendo representante legal con ID {RepresentativeId}", id);

            try
            {
                var representative = await _repository.GetByIdAsync(id);
                if (representative == null)
                {
                    _logger.LogWarning("Representante legal con ID {id} no encontrado", id);

                    throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");
                }
                _logger.LogDebug("Representante legal con ID {RepresentativeId} obtenido exitosamente", id);
                return _mapper.Map<CompanyLegalRepresentativeResponseDto>(representative);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante legal con ID {RepresentativeId}", id);
                throw;
            }
        }

        // Obtener todos los representates legales registrados
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetAllAsync()
        {
            _logger.LogDebug("Obteniendo todos los representantes legales");
            
            try
            {
                var representatives = await _repository.GetAllAsync();
                _logger.LogDebug("Se obtuvieron {Count} representantes legales", representatives.Count());
                return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener todos los representantes legales");
                throw;
            }
        }

        // Obtener representante legal por medio del id de una empresa
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetByCompanyIdAsync(int companyId)
        {
            _logger.LogDebug("Obteniendo representantes legales para la empresa {CompanyId}", companyId);
            
            try
            {
                var representatives = await _repository.GetByCompanyIdAsync(companyId);
                _logger.LogDebug("Se obtuvieron {Count} representantes legales para la empresa {CompanyId}", 
                    representatives.Count(), companyId);
                return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales para la empresa {CompanyId}", companyId);
                throw;
            }
        }

        // Obtener representantes legales activos por medio del id de una empresa
        public async Task<IEnumerable<CompanyLegalRepresentativeResponseDto>> GetActiveByCompanyIdAsync(int companyId)
        {
            _logger.LogDebug("Obteniendo representantes legales activos para la empresa {CompanyId}", companyId);
            
            try
            {
                var representatives = await _repository.GetActiveRepresentativesAsync(companyId);
                _logger.LogDebug("Se obtuvieron {Count} representantes legales activos para la empresa {CompanyId}", 
                    representatives.Count(), companyId);
                return _mapper.Map<IEnumerable<CompanyLegalRepresentativeResponseDto>>(representatives);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representantes legales activos para la empresa {CompanyId}", companyId);
                throw;
            }
        }

        // Crear un nuevo representante legal de una empresa
        public async Task<CompanyLegalRepresentativeResponseDto> CreateAsync(CreateCompanyLegalRepresentativeRequestDto dto)
        {
            _logger.LogDebug("Creando nuevo representante legal para la empresa {CompanyId}", dto.CompanyId);
            
            try
            {
                // Validar que el número de identificación sea único
                if (await _repository.IdentityNumberExistsAsync(dto.IdentityNumber))
                {
                    _logger.LogWarning("Intento de crear representante legal con número de identificación duplicado: {IdentityNumber}", 
                        dto.IdentityNumber);
                    throw new ArgumentException("El número de identificación ya está en uso.");
                }

                // Si es el representante principal, desmarcar otros representantes principales
                if (dto.IsPrimary)
                {
                    var currentPrimary = await _repository.GetPrimaryRepresentativeAsync(dto.CompanyId);
                    if (currentPrimary != null)
                    {
                        _logger.LogDebug("Desmarcando representante principal anterior con ID {PreviousPrimaryId} para la empresa {CompanyId}", 
                            currentPrimary.Id, dto.CompanyId);
                        currentPrimary.IsPrimary = false;
                        await _repository.UpdateAsync(currentPrimary);
                    }
                }

                var representative = _mapper.Map<CompanyLegalRepresentative>(dto);
                var createdRepresentative = await _repository.AddAsync(representative);
                
                _logger.LogInformation("Representante legal creado exitosamente con ID {RepresentativeId} para la empresa {CompanyId}", 
                    createdRepresentative.Id, dto.CompanyId);
                    
                return _mapper.Map<CompanyLegalRepresentativeResponseDto>(createdRepresentative);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear representante legal para la empresa {CompanyId}", dto.CompanyId);
                throw;
            }
        }

        // Actualizar representante legal 
        public async Task<CompanyLegalRepresentativeResponseDto> UpdateAsync(int id, UpdateCompanyLegalRepresentativeRequestDto dto)
        {
            _logger.LogDebug("Actualizando representante legal con ID {RepresentativeId}", id);
            
            try
            {
                var representative = await _repository.GetByIdAsync(id);
                if (representative == null)
                {
                    _logger.LogWarning("Representante legal con ID {RepresentativeId} no encontrado para actualización", id);
                    throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");
                }

                // Validar que el número de identificación sea único (excluyendo el actual)
                if (!string.IsNullOrEmpty(dto.IdentityNumber) &&
                    await _repository.IdentityNumberExistsAsync(dto.IdentityNumber, id))
                {
                    _logger.LogWarning("Intento de actualizar representante legal con número de identificación duplicado: {IdentityNumber}", 
                        dto.IdentityNumber);
                    throw new ArgumentException("El número de identificación ya está en uso.");
                }

                // Si se está marcando como principal, desmarcar otros representantes principales
                if (dto.IsPrimary.HasValue && dto.IsPrimary.Value)
                {
                    var currentPrimary = await _repository.GetPrimaryRepresentativeAsync(representative.CompanyId);
                    if (currentPrimary != null && currentPrimary.Id != id)
                    {
                        _logger.LogDebug("Desmarcando representante principal anterior con ID {PreviousPrimaryId} para la empresa {CompanyId}", 
                            currentPrimary.Id, representative.CompanyId);
                        currentPrimary.IsPrimary = false;
                        await _repository.UpdateAsync(currentPrimary);
                    }
                }
                
                representative.UpdatedAt = DateTime.UtcNow;
                representative.UserModification = "system";
                representative.Status = "MODIFICADO POR USUARIO";

                _mapper.Map(dto, representative);
                await _repository.UpdateAsync(representative);
                
                _logger.LogInformation("Representante legal con ID {RepresentativeId} actualizado exitosamente", id);
                return _mapper.Map<CompanyLegalRepresentativeResponseDto>(representative);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar representante legal con ID {RepresentativeId}", id);
                throw;
            }
        }

        // Eliminar un repesentante de una empresa por su id
        public async Task DeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando representante legal con ID {RepresentativeId}", id);
            
            try
            {
                var representative = await _repository.GetByIdAsync(id);
                if (representative == null)
                {
                    _logger.LogWarning("Representante legal con ID {RepresentativeId} no encontrado para eliminación", id);
                    throw new KeyNotFoundException($"Representante legal con ID {id} no encontrado.");
                }

                await _repository.DeleteAsync(representative);
                _logger.LogInformation("Representante legal con ID {RepresentativeId} eliminado exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar representante legal con ID {RepresentativeId}", id);
                throw;
            }
        }

        // Eliminar logicamente un representante legal de una empresa
        public async Task SoftDeleteAsync(int id)
        {
            _logger.LogDebug("Eliminando lógicamente representante legal con ID {RepresentativeId}", id);
            
            try
            {
                var representative = await _repository.GetByIdAsync(id);
                if (representative == null)
                {
                    _logger.LogWarning("Representante legal con ID {RepresentativeId} no encontrado para eliminación lógica", id);
                    throw new KeyNotFoundException($"Representante con ID {id} no encontrado");
                }
                
                representative.DateDeletionAt = DateTime.UtcNow;
                representative.UserDeletion = "system";
                representative.IsActive = false;
                representative.Status = "REPRESENTANTE ELIMINADO LOGICAMENTE";

                var success = await _repository.SoftDeleteAsync(id);
                if (!success)
                {
                    _logger.LogWarning("No se pudo eliminar lógicamente el representante legal con ID {RepresentativeId}", id);
                    throw new KeyNotFoundException($"Representante con ID: {id} no encontrado");
                }

                _logger.LogInformation("Representante legal con ID {RepresentativeId} eliminado lógicamente exitosamente", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar lógicamente representante legal con ID {RepresentativeId}", id);
                throw;
            }
        }
        
        // Obtener representante legal principal por medio del id de una empresa
        public async Task<CompanyLegalRepresentativeResponseDto> GetPrimaryByCompanyIdAsync(int companyId)
        {
            _logger.LogDebug("Obteniendo representante legal principal para la empresa {CompanyId}", companyId);
            
            try
            {
                var primary = await _repository.GetPrimaryRepresentativeAsync(companyId);
                if (primary == null)
                {
                    _logger.LogWarning("No se encontró representante principal para la empresa {CompanyId}", companyId);
                    throw new KeyNotFoundException($"No se encontró un representante principal para la compañía con ID {companyId}.");
                }

                _logger.LogDebug("Representante principal con ID {RepresentativeId} obtenido para la empresa {CompanyId}", 
                    primary.Id, companyId);
                return _mapper.Map<CompanyLegalRepresentativeResponseDto>(primary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener representante principal para la empresa {CompanyId}", companyId);
                throw;
            }
        }
    }
}