using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class PackageLoadMappingProfile : Profile
    {
        public PackageLoadMappingProfile()
        {
            CreateMap<CreatePackageLoadRequestDto, PackageLoad>();
            CreateMap<UpdatePackageLoadRequestDto, PackageLoad>();
            CreateMap<PackageLoad, PackageLoadResponseDto>()
                .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
                .ForMember(dest => dest.PackStatusProcess, opt => opt.MapFrom(src => src.PackStatusProcess.ToString()));
            CreateMap<PackageLoad, PackageLoadDetailResponseDto>();
            CreateMap<PackageLoad, PackageLoadListItemDto>()
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
                .ForMember(dest => dest.VehicleLicensePlate, opt => opt.MapFrom(src => src.Vehicle.LicensePlate));
        }
    }
}