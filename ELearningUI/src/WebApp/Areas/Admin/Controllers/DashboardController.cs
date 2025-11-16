using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs.Course;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;
using WebApp.ViewModels.Course;
using WebApp.ViewModels.Dashboard;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public DashboardController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }
        public async Task<IActionResult> Index()
        {
            var dashboardVm = new DashboardVm();
            try
            {
                var dashboardDto = await _eLearningApiClient.GetDashboard();

                dashboardVm = _mapper.Map<DashboardVm>(dashboardDto);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading dashboard. Please try again.";
                NotifyError($"Error loading dashboard. Please try again. {ex.Message}");
            }

            return View(dashboardVm);
        }
    }
}
