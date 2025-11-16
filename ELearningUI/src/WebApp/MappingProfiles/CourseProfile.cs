using AutoMapper;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.ViewModels.Course;

namespace WebApp.MappingProfiles
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<CourseDto, CourseVm>().ReverseMap();
            CreateMap<CourseProgressDto, CourseProgressVm>().ReverseMap();
            CreateMap<CourseDetailDto, CourseDetailVm>().ReverseMap();
            CreateMap<CourseTagDto, CourseTagVm>().ReverseMap();
            CreateMap<CourseSectionDto, CourseSectionVm>().ReverseMap();
            CreateMap<CourseDetailDto, CourseDetailVm>().ReverseMap();
            CreateMap<CourseSectionQuizDto, CourseSectionQuizVm>().ReverseMap();
            CreateMap<CourseSectionLessonDto, CourseSectionLessonVm>().ReverseMap();
            CreateMap<CourseDetailDto, UpdateCourseVm>().ReverseMap();
            CreateMap<UpdateCourseDto, UpdateCourseVm>().ReverseMap();
            CreateMap<CreateCourseDto, CreateCourseVm>().ReverseMap();
            CreateMap<CreateCourseSectionDto, CreateCourseSectionVm>().ReverseMap();
            CreateMap<CreateCourseSectionLessonDto, CreateCourseSectionLessonVm>().ReverseMap();

            CreateMap(typeof(PagedResult<>), typeof(PagedResult<>)).ConvertUsing(typeof(PagedResultConverter<,>));
        }
    }
}
