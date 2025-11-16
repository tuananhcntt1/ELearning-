using AutoMapper;
using WebApp.DTOs.Auth;
using WebApp.ViewModels.Auth;

namespace WebApp.MappingProfiles
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<LoginInputVm, LoginDto>();
            CreateMap<RegisterInputVm, RegisterDto>();
            CreateMap<ChangePasswordInputVm, ChangePasswordDto>();
            CreateMap<ResetPasswordInputVm, ResetPasswordDto>();
            CreateMap<VerifyRegistrationInputVm, ConfirmEmailDto>();
        }
    }
}
