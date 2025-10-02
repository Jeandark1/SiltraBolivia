using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class VehicleDocumentMappingProfile : Profile
    {
        public VehicleDocumentMappingProfile()
        {
            CreateMap<CreateVehicleDocumentRequestDto, VehicleDocument>();
            CreateMap<UpdateVehicleDocumentRequestDto, VehicleDocument>();
            CreateMap<VehicleDocument, VehicleDocumentResponseDto>()
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()))
                .ForMember(dest => dest.VerificationStatus, opt => opt.MapFrom(src => src.VerificationStatus.ToString()));
        }
    }
}