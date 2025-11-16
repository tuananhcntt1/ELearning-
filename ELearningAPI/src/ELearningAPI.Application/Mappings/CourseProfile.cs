using AutoMapper;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.DTOs.Dashboard;
using ELearningAPI.Domain.Entities;

namespace ELearningAPI.Application.Mappings
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<CreateCourseDto, Course>()
                .ForMember(dest => dest.Sections, opt => opt.Ignore())
                .ForMember(dest => dest.Tags, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<CreateCourseSectionDto, Section>()
                .ForMember(dest => dest.Lessons, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UpdateCourseDto, Course>()
                .ForMember(dest => dest.Tags, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Category.Slug))
                .ForMember(dest => dest.TotalEnrolled, opt => opt.MapFrom(src => src.UserCourses.Count))
                .ForMember(dest => dest.IsEnrolled, opt => opt.Ignore())
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Course, CourseDetailDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Category.Slug))
                .ForMember(dest => dest.TotalEnrolled, opt => opt.MapFrom(src => src.UserCourses.Count))
                .ForMember(dest => dest.IsEnrolled, opt => opt.Ignore())
                .ForMember(dest => dest.LearningProgress, opt => opt.Ignore())
                .ForMember(dest => dest.Sections, opt => opt.MapFrom(src => src.Sections))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Section, CourseSectionDto>()
                .ForMember(dest => dest.Quiz, opt => opt.MapFrom(src => src.Quiz))
                .ForMember(dest => dest.Lessons, opt => opt.MapFrom(src => src.Lessons))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Quiz, CourseSectionQuizDto>()
                .ForMember(dest => dest.IsPassed, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Lesson, CourseSectionLessonDto>()
                .ForMember(dest => dest.IsCompleted, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<Tag, CourseTagDto>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Course, CourseProgressDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.TotalLesson, opt => opt.MapFrom(src => src.Sections.Sum(s => s.Lessons.Count)))
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Course, CourseAdminDto>()
                .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Category.Slug))
                .ForMember(dest => dest.TotalLesson, opt => opt.MapFrom(src => src.TotalLesson))
                .ForMember(dest => dest.TotalEnrolled, opt => opt.MapFrom(src => src.UserCourses.Count))
                .ForMember(dest => dest.IsEnrolled, opt => opt.Ignore())
                .ForMember(dest => dest.Tags, opt => opt.MapFrom(src => src.Tags))
                .ForMember(dest => dest.CreatedByName, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedByName, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Course, DashboardCourseRecord>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
