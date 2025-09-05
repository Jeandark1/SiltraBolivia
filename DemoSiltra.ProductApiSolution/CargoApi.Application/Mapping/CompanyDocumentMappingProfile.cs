using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class CompanyDocumentMappingProfile : Profile
    {
        public CompanyDocumentMappingProfile()
        {
            CreateMap<CreateCompanyDocumentRequestDto, CompanyDocument>();
            CreateMap<UpdateCompanyDocumentRequestDto, CompanyDocument>();
            CreateMap<CompanyDocument, CompanyDocumentResponseDto>()
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType.ToString()))
                .ForMember(dest => dest.VerificationStatus, opt => opt.MapFrom(src => src.VerificationStatus.ToString()));
        }
    }
}