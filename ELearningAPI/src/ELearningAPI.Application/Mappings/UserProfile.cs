using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<DomainUser, UserDto>();
            CreateMap<RegisterDto, UserDto>();
            CreateMap<CreateUserDto, DomainUser>().ReverseMap();
            CreateMap<UpdateProfileDto, DomainUser>().ReverseMap();

            CreateMap<UpdateUserForAdminDto, DomainUser>()
                .ForAllMembers(opts =>
                    opts.Condition((src, dest, srcMember) => srcMember != null)
                );
        }
    }

}
