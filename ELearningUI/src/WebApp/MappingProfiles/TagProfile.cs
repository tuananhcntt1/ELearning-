using AutoMapper;
using WebApp.DTOs.Tag;
using WebApp.ViewModels.Tag;

namespace WebApp.MappingProfiles
{
    public class TagProfile : Profile
    {
        public TagProfile()
        {
            CreateMap<TagDto, TagVm>().ReverseMap();
            CreateMap<TagDto, UpdateTagVm>().ReverseMap();
        }
    }
}
