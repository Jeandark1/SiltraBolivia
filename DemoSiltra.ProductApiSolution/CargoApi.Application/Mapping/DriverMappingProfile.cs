
using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class DriverMappingProfile : Profile
    {
        public DriverMappingProfile()
        {
            CreateMap<Driver, DriverResponseDto>();
             CreateMap<CreateDriverRequestDto, Driver>();
             CreateMap<UpdateDriverRequestDto, Driver>();
             CreateMap<DriverDocument, DriverDocumentResponseDto>();
        }
    }
}
