using AutoMapper;
using WebApp.DTOs.User;
using WebApp.ViewModels.MyProfile;
using WebApp.ViewModels.User;

namespace WebApp.MappingProfiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDto, UserVm>().ReverseMap();
            CreateMap<UserDto, UpdateUserForAdminVm>().ReverseMap();
            CreateMap<CreateUserDto, CreateUserVm>().ReverseMap();
            CreateMap<UpdateUserForAdminDto, UpdateUserForAdminVm>().ReverseMap();
            CreateMap<MyProfileInputVm, UpdateProfileDto>();
        }
    }
}
