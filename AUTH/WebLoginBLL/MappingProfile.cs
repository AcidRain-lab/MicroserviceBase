using AlexSecurity;
using AutoMapper;
using DAL.Models;
using WebLoginBLL.DTO;

namespace WebLoginBLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User → UserDTO: RoleId -> normalized role name via AlxRoleMapper (handles aliases like Client → UserClient)
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => AlxRoleMapper.ToName(src.RoleId)))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country != null ? src.Country.Name : null))
                .ForMember(dest => dest.IsShared, opt => opt.MapFrom(src => src.IsShared ?? false))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => (UserGender)(src.Gender ?? (int)UserGender.Unknown)));

            // UserDTO → User: RoleName -> RoleId via AlxRoleMapper; explicit RoleId has priority
            CreateMap<UserDTO, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Country, opt => opt.Ignore())
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src =>
                    src.RoleId != 0 ? src.RoleId : AlxRoleMapper.ToId(src.RoleName)))
                .ForMember(dest => dest.IsShared, opt => opt.MapFrom(src => (bool?)src.IsShared))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => (int?)src.Gender));

            // Role entity mappings removed: roles come from aLX (AlxRoles/AlxRoleIds/AlxRoleDisplayNames)

            // Country mappings
            CreateMap<Country, CountryDTO>();
            CreateMap<CountryDTO, Country>();

            // PasswordResetToken mappings
            CreateMap<PasswordResetToken, PasswordResetTokenDTO>();
        }
    }
}

