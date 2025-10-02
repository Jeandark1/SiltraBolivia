using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class VehicleMappingProfile : Profile
    {
        public VehicleMappingProfile()
        {
            CreateMap<CreateVehicleRequestDto, Vehicle>();
            CreateMap<UpdateVehicleRequestDto, Vehicle>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Vehicle, VehicleResponseDto>()
                .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src =>
                    src.Driver != null && src.Driver.User != null
                        ? $"{src.Driver.User.Name} {src.Driver.User.FSurname} {src.Driver.User.MSurname}"
                        : null))
                .ForMember(dest => dest.DriverAssingnment, opt => opt.MapFrom(src => src.DriverAssingnment));
        }
    }
}