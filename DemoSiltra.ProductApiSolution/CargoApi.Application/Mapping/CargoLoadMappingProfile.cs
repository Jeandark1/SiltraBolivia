using CargoApi.Application.DTOs;
using AutoMapper;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class CargoLoadMappingProfile : Profile
    {
        public CargoLoadMappingProfile()
        {
            CreateMap<CreateCargoLoadRequestDto, CargoLoad>();
            CreateMap<UpdateCargoLoadRequestDto, CargoLoad>();
            CreateMap<CargoLoad, CargoLoadResponseDto>()
                .ForMember(dest => dest.ServiceType, opt => opt.MapFrom(src => src.ServiceType.ToString()))
                .ForMember(dest => dest.Status_Cargo, opt => opt.MapFrom(src => src.Status_Cargo.ToString()));
        }
    }
}