using AutoMapper;
using WebApp.DTOs.Dashboard;
using WebApp.ViewModels.Dashboard;

namespace WebApp.MappingProfiles
{
    public class DashboardProfile : Profile
    {
        public DashboardProfile()
        {
            CreateMap<DashboardDto, DashboardVm>().ReverseMap();
            CreateMap<DashboardCourseRecord, DashboardCourseRecordVm>();
            CreateMap<DashboardCourseChart, DashboardCourseChartVm>();
            CreateMap<DashboardMonthlyUserCountDto, DashboardMonthlyUserCountVm>();
            CreateMap<DashboardCourseLevelPieDto, DashboardCourseLevelPieVm>();

        }
    }
}
