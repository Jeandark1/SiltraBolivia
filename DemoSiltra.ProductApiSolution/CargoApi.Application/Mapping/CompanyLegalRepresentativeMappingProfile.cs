using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class CompanyLegalRepresentativeMappingProfile : Profile
    {
        public CompanyLegalRepresentativeMappingProfile()
        {
            CreateMap<CreateCompanyLegalRepresentativeRequestDto, CompanyLegalRepresentative>();
            CreateMap<UpdateCompanyLegalRepresentativeRequestDto, CompanyLegalRepresentative>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<CompanyLegalRepresentative, CompanyLegalRepresentativeResponseDto>()
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.CompanyName));
        }
    }
}