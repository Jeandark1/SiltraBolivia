using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class CompanyMappingProfile : Profile
    { 
        public CompanyMappingProfile() 
        {
           CreateMap<DataCompany, CompanyResponseDto>();
            CreateMap<CreateCompanyRequestDto, DataCompany>();
            CreateMap<UpdateCompanyRequestDto, DataCompany>();
            /*
             CreateMap<CompanyDocument, CompanyDocumentDto>();
            CreateMap<CompanyLegalRepresentative, CompanyLegalRepresentativeResponseDto>();*/
        }
    }
}
