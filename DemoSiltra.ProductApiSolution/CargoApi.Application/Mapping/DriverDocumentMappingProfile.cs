using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class DriverDocumentMappingProfile : Profile
    {
        public DriverDocumentMappingProfile()
        {
            CreateMap<CreateDriverDocumentRequestDto, DriverDocument>();
            CreateMap<UpdateDriverDocumentRequestDto, DriverDocument>();
            CreateMap<DriverDocument, DriverDocumentResponseDto>()
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()))
                .ForMember(dest => dest.VerificationStatus, opt => opt.MapFrom(src => src.VerificationStatus.ToString()));
        }
    }
}