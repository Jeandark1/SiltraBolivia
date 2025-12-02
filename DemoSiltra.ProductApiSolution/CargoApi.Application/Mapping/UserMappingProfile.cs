using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile() 
        {
            // Mapeos para DataUser  
              
            CreateMap<CreateUserRequestDto, DataUser>();
            CreateMap<UpdateUserRequestDto, DataUser>();
            CreateMap<DataUser, UserResponseDto>()
                .ForMember(dest => dest.ClientInfo, opt => opt.MapFrom(src => src.DataClient))
                .ForMember(dest => dest.CompanyInfo, opt => opt.MapFrom(src => src.DataCompany))
                .ForMember(dest => dest.DriverInfo, opt => opt.MapFrom(src => src.Driver));
           
           
           
            // linea
            CreateMap<DataUser, CreateUserRequestDto>().ReverseMap();
            
            // Mapeos para DataClient
            CreateMap<DataClient, ClientInfoDto>();
            CreateMap<CreateClientRequestDto, DataClient>();
            CreateMap<UpdateClientRequestDto, DataClient>();
            CreateMap<DataClient, ClientResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.Name} {src.User.FSurname} {src.User.MSurname}" : ""))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
                .ForMember(dest => dest.UserPhone, opt => opt.MapFrom(src => src.User != null ? src.User.Phone : ""));

            // Mapeos para DataCompany
            CreateMap<DataCompany, CompanyInfoDto>();
            CreateMap<CreateCompanyRequestDto, DataCompany>();
            CreateMap<UpdateCompanyRequestDto, DataCompany>();
            CreateMap<DataCompany, CompanyResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.Name} {src.User.FSurname} {src.User.MSurname}" : ""))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
                .ForMember(dest => dest.UserPhone, opt => opt.MapFrom(src => src.User != null ? src.User.Phone : ""));

            // Mapeos para Driver
            CreateMap<Driver, DriverInfoDto>();   
            CreateMap<CreateDriverRequestDto, Driver>();
            CreateMap<UpdateDriverRequestDto, Driver>();
            CreateMap<Driver, DriverResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.Name} {src.User.FSurname} {src.User.MSurname}" : ""))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
                .ForMember(dest => dest.UserPhone, opt => opt.MapFrom(src => src.User != null ? src.User.Phone : ""));
            
            // Mapeos para otras entidades (agregar según sea necesario)
            CreateMap<Vehicle, VehicleResponseDto>();
            CreateMap<CreateVehicleRequestDto, Vehicle>();
            CreateMap<UpdateVehicleRequestDto, Vehicle>();  
        }
    }
}
