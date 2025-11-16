using ELearningAPI.Application.DTOs.Dashboard;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardDto>> GetDashboard();
    }
}
