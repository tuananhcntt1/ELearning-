using AutoMapper;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class ContactFormProfile : Profile
    {
        public ContactFormProfile()
        {
            CreateMap<Contact, ContactFormDto>().ReverseMap();
        }
    }
}
