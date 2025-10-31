using AutoMapper;
using Login.SZ.Server.Dtos;
using Login.SZ.Server.Entities;

namespace Login.SZ.Server.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
      {
            CreateMap<AppUser, UserDto>()
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName))
   .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        }
    }
}