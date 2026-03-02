using AutoMapper;
using SigortaSon.Application.DTOs.AppUsers;
using SigortaSon.Domain.Entities;


namespace SigortaSon.Application.MappingProfile
{
    internal class AppUserProfile:Profile
    {
        public AppUserProfile()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => $"{src.Phone}@dummy.com")); ;
        }

    }
}
