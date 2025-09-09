using AutoMapper;
using CargoApi.Application.DTOs;
using CargoApi.Domain.Entities;

namespace CargoApi.Application.Mapping
{
    public class BankAccountMappingProfile : Profile
    {
        public BankAccountMappingProfile()
        {
            CreateMap<CreateBankAccountRequestDto, BankAccount>();
            CreateMap<UpdateBankAccountRequestDto, BankAccount>();
            CreateMap<BankAccount, BankAccountResponseDto>()
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));
        }
    }
}