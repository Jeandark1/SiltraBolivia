using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Application.Interfaces.Repositories;
using CargoApi.Application.Interfaces.Services;
using CargoApi.Domain.Entities;
using CargoApi.Domain.Interfaces.Services;
using static CargoApi.Domain.Enums.UserEnums;
using static CargoApi.Domain.Enums.GeneralEnums;
using CargoApi.Application.Common.Utils;

using CargoApi.Application.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using CargoApi.Application.DTOs.Templates;

namespace CargoApi.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;

        public UserService(IUserRepository userRepository, IMapper mapper,
            ICurrentUserService currentUserService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _currentUserService = currentUserService;
        }

        // Obtener usuario por ID con detalles
        public async Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserWithDetailsAsync(id);

            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            return _mapper.Map<UserResponseDto>(user);
        }

        // Obtener usuario por External ID
        public async Task<UserResponseDto> GetUserByExternalIdAsync(int externalId)
        {
            var user = await _userRepository.GetByExternalIdAsync(externalId);

            if (user == null)
                throw new KeyNotFoundException($"Usuario con External ID {externalId} no encontrado");

            return _mapper.Map<UserResponseDto>(user);
        }

        // Obtener usuario por Email
        public async Task<UserResponseDto> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con email {email} no encontrado");

            return _mapper.Map<UserResponseDto>(user);
        }

        // Obtener todos los usuarios
        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }

        // Obtener usuarios por estado
        public async Task<IEnumerable<UserResponseDto>> GetUsersByStatusAsync(UserStatus status)
        {
            var users = await _userRepository.GetUsersByStatusAsync(status);
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }

        // Obtener usuario por External ID con detalles 
        public async Task<UserResponseDto> GetUserByExternalWithDetailsIdAsync(int externalId)
        {
            var user = await _userRepository.GetByExternalIdWithDetailsAsync(externalId);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con External ID {externalId} no encontrado");

            return _mapper.Map<UserResponseDto>(user);
        }

        // Obtener todos los usuarios con detalles
        // SIN PAGINACION
       //public async Task<PagedResultDto<UserResponseDto>> GetAllUsersWithDetailsAsync(PaginationQueryDto query)
         /*public async Task<IEnumerable<UserResponseDto>> GetAllUsersWithDetailsAsync()
        {
            
            var users = await _userRepository.GetAllUsersWithDetailsAsync();
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);  
        } */
        
        // PAGINACION VERSION OPTIMIZADA CON AUTOMAPPER
        // VERSION OPTIMINZADA CON PAGINACION
        public async Task<PagedResultDto<UserResponseDto>> GetAllUsersWithDetailsAsync(PaginationQueryDto query)
        {
            
                // Puedes usar los métodos helpers:
                var page = query.GetPageValue(); // → 1
                var pageSize = query.GetPageSizeValue(); // → 10
                //var isPaged = query.GetIsPagedValue(); // → true


                // Definir el predicado de filtrado
                Expression<Func<DataUser, bool>> predicate = null;
                
                if (!string.IsNullOrWhiteSpace(query.Filter))
                {
                    var filter = query.Filter.ToLower();
                    predicate = u => 
                        u.Name.ToLower().Contains(filter) ||
                        u.FSurname.ToLower().Contains(filter) ||
                        u.MSurname.ToLower().Contains(filter) ||
                        (u.Email != null && u.Email.ToLower().Contains(filter)) ||
                        (u.Phone != null && u.Phone.Contains(filter)) ||
                        (u.IdentityNumber != null && u.IdentityNumber.Contains(filter)) ||
                        (u.Nationality != null && u.Nationality.ToLower().Contains(filter)) ||
                        (u.Position != null && u.Position.ToLower().Contains(filter)) ||
                        u.UserType.ToString().ToLower().Contains(filter) ||
                        u.GeneralStatus.ToString().ToLower().Contains(filter);
                }  

                // Definir el ordenamiento
                Func<IQueryable<DataUser>, IOrderedQueryable<DataUser>> orderBy = (query.SortBy?.ToLower(), query.SortDirection?.ToLower()) switch
                {
                    ("name", "asc") => q => q.OrderBy(u => u.Name),
                    ("name", "desc") => q => q.OrderByDescending(u => u.Name),
                    ("fsurname", "asc") => q => q.OrderBy(u => u.FSurname),
                    ("fsurname", "desc") => q => q.OrderByDescending(u => u.FSurname),
                    ("msurname", "asc") => q => q.OrderBy(u => u.MSurname),
                    ("msurname", "desc") => q => q.OrderByDescending(u => u.MSurname),
                    ("email", "asc") => q => q.OrderBy(u => u.Email),
                    ("email", "desc") => q => q.OrderByDescending(u => u.Email),
                    ("createdat", "asc") => q => q.OrderBy(u => u.CreatedAt),
                    ("createdat", "desc") => q => q.OrderByDescending(u => u.CreatedAt),
                    ("usertype", "asc") => q => q.OrderBy(u => u.UserType),
                    ("usertype", "desc") => q => q.OrderByDescending(u => u.UserType),
                    ("generalstatus", "asc") => q => q.OrderBy(u => u.GeneralStatus),
                    ("generalstatus", "desc") => q => q.OrderByDescending(u => u.GeneralStatus),
                    ("externaluserid", "asc") => q => q.OrderBy(u => u.ExternalUserId),
                    ("externaluserid", "desc") => q => q.OrderByDescending(u => u.ExternalUserId),
                    (_, "asc") => q => q.OrderBy(u => u.Id),
                    (_, "desc") => q => q.OrderByDescending(u => u.Id),
                    _ => q => q.OrderByDescending(u => u.Id)
                };

            // Usar el método de paginación del Repository General
            var (users, totalCount) = await _userRepository.GetPagedAsync(
                page,
                pageSize,
                predicate,
                orderBy,
                u => u.DataClient,
                u => u.DataCompany,
                u => u.Driver
            );

            // Mapear directamente con AutoMapper
            var userDtos = _mapper.Map<IEnumerable<UserResponseDto>>(users);

            return new PagedResultDto<UserResponseDto>
            {
                Items = userDtos,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }


        // Obtener usuarios por estado con detalles
        public async Task<IEnumerable<UserResponseDto>> GetUsersByStatusWithDetailsAsync(UserStatus status)
        {
            var users = await _userRepository.GetUsersByStatusWithDetailsAsync(status);
            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }


        // Crear nuevo usuario
        public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto userDto)
        {
            // Verificar si el usuario ya existe
            var existingUser = await _userRepository.GetByExternalIdAsync(userDto.ExternalUserId);
            if (existingUser != null)
                throw new InvalidOperationException("El usuario esterno ya existe");

            var user = _mapper.Map<DataUser>(userDto);
            user.GeneralStatus = UserStatus.Pendiente;
            user.UserType = UserType.Indefinido;

            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            user.UserRegistry = currentUserId ?? "system";
            user.Status = "CREADO PARCIAL";

            var createdUser = await _userRepository.AddAsync(user);
            return _mapper.Map<UserResponseDto>(createdUser);
        }

        // Actualizar usuario existente
        public async Task UpdateUserAsync(int id, UpdateUserRequestDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            _mapper.Map(userDto, user);

            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            user.UserModification = currentUserId ?? "system";
            user.UpdatedAt = DateTime.UtcNow;
            user.Status = "ACTUALIZADO";

            await _userRepository.UpdateAsync(user);
        }

        // Eliminar usuario permanentemente
        public async Task DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            var result = await _userRepository.DeleteAsync(user);
            if (!result)
                throw new InvalidOperationException("No se pudo eliminar el usuario");
        }

        // Eliminar usuario de forma lógica (soft delete)
        public async Task SoftDeleteUserAsync(int id)
        {

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            var currentUserId = _currentUserService.GetCurrentUserId();

            user.DateDeletionAt = DateTime.UtcNow;
            user.UserDeletion = currentUserId ?? "system";;
            user.GeneralStatus = UserStatus.Inactivo;
            user.Status = "ELIMINADO LOGICAMENTE";

            var success = await _userRepository.SoftDeleteAsync(id);

            if (!success)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");
        }

        // Cambiar estado del usuario
        public async Task ChangeUserStatusAsync(int id, UserStatus status)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            user.GeneralStatus = status;
            
            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            user.UserModification = currentUserId ?? "system";
            user.UpdatedAt = DateTime.UtcNow;
            user.Status = "CAMBIO DE ESTADO A " + status.ToString().ToUpper();

            await _userRepository.UpdateAsync(user);
        }

        // Completar registro según tipo de usuario
        public async Task CompleteRegistrationAsync(int userId, string userType, CompleteRegistrationRequestDto registrationDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            //Verificar la existencia del usuario
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {userId} no encontrado");

            //Verificar si el usuario ya tiene un tipo de usuario asignado
            if (user.UserType != UserType.Indefinido && user.UserType != GetUserTypeFromString(userType))
                throw new KeyNotFoundException($"El usuario ya tiene un tipo de registro diferente: {user.UserType}");

            // Lógica específica según el tipo de usuario
            switch (userType.ToLower())
            {
                case "cliente":
                    CompleteClientRegistration(user, registrationDto);
                    user.UserType = UserType.Cliente;
                    user.GeneralStatus = UserStatus.Activo;
                    break;
                case "empresa":
                    CompleteCompanyRegistration(user, registrationDto);
                    user.UserType = UserType.Empresa;
                    break;
                case "chofer":
                    CompleteDriverRegistration(user, registrationDto);
                    user.UserType = UserType.Chofer;
                    break;
                default:
                    throw new ArgumentException("Tipo de usuario inválido avisar a los de sistemas");
            }


            //user.GeneralStatus = UserStatus.Pendiente;
            user.UserType = GetUserTypeFromString(userType);
            
            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            user.UserRegistry = currentUserId ?? "system";
            user.Status = "CREADO COMPLETO";

            await _userRepository.UpdateAsync(user);
        }

        // Métodos privados para completar registros específicos
        private void CompleteClientRegistration(DataUser user, CompleteRegistrationRequestDto registrationDto)
        {
            user.DataClient = new DataClient
            {
                UserId = user.Id,
                TermsAccepted = registrationDto.TermsAccepted,
                PoliticsAccepted = registrationDto.PoliticsAccepted,
                TermsAcceptedDate = DateTime.UtcNow,
                IsActive = true,
                Status = "CREADO Y ACTIVO"
            };
        }

        private void CompleteCompanyRegistration(DataUser user, CompleteRegistrationRequestDto registrationDto)
        {
            user.DataCompany = new DataCompany
            {
                UserId = user.Id,
                CompanyName = registrationDto.CompanyName,
                ComercialName = registrationDto.ComercialName,
                NitId = registrationDto.NitId,
                SeprecRegistration = registrationDto.SeprecRegistration,
                CompanyType = registrationDto.CompanyType,
                MainActivity = registrationDto.MainActivity,
                LegalAddress = registrationDto.LegalAddress,
                OperatingCities = registrationDto.OperatingCities,
                OfficePhone = registrationDto.OfficePhone,
                CorporateEmail = registrationDto.CorporateEmail,
                Website = registrationDto.Website,
                // Terminos
                TermsAccepted = registrationDto.TermsAccepted,
                PoliticsAccepted = registrationDto.PoliticsAccepted,
                TermsAcceptedDate = DateTime.UtcNow,
                // estado de verificacion
                VerificationStatus = VerificationStatus.Pendiente,
                IsActive = false,
                Status = "CREADO Y PENDIENTE DE ACTIVACION"
            };
        }

        private void CompleteDriverRegistration(DataUser user, CompleteRegistrationRequestDto registrationDto)
        {
            user.Driver = new Driver
            {
                UserId = user.Id,
                DriverType = registrationDto.DriverType.ToEnum(Drivertype.Independiente),
                LicenseNumber = registrationDto.LicenseNumber,
                LicenseCategory = registrationDto.LicenseCategory,
                LicenseExpiry = registrationDto.LicenseExpiry,
                EmergencyContactName = registrationDto.EmergencyContactName,
                EmergencyContactPhone = registrationDto.EmergencyContactPhone,

                // Terminos
                TermsAccepted = registrationDto.TermsAccepted,
                PoliticsAccepted = registrationDto.PoliticsAccepted,
                TermsAcceptedDate = DateTime.UtcNow,
                // estado de verificacion
                VerificationStatus = VerificationStatus.Pendiente,
                IsActive = false,
                Status = "CREADO Y PENDIENTE DE ACTIVACION"
            };
        }

        private UserType GetUserTypeFromString(string userType)
        {
            return userType.ToLower() switch
            {
                "cliente" => UserType.Cliente,
                "empresa" => UserType.Empresa,
                "chofer" => UserType.Chofer,
                _ => UserType.Indefinido
            };
        }

        public async Task<bool> UpdateUserType(int id, UserType userType)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuario con ID {id} no encontrado");

            var typebefore = user.UserType;
            user.UserType = userType;
            // Setear información de auditoría
            var currentUserId = _currentUserService.GetCurrentUserId();
            
            user.UserModification = currentUserId ?? "system";
            user.UpdatedAt = DateTime.UtcNow;
            user.Status = "ANTES"+ typebefore + "CAMBIO DE TIPO USER A " + userType.ToString().ToUpper();

            return await _userRepository.UpdateUserType(id, userType);
        }
    }
}
