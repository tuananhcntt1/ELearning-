using System.Net;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningAPI.WebAPI.Controllers.AdminControllers
{
    [ApiController]
    [Route("api/admin/courses")]
    [Authorize(Roles = "Admin")]
    public class AdminCourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<AdminCourseController> _logger;
        public AdminCourseController(ICourseService courseService, ILogger<AdminCourseController> logger)
        {
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet()]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CourseAdminDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetAllCourses([FromQuery] CourseSearchDto searchModel)
        {
            _logger.LogInformation($"Action GetAllCourses with DTO: {searchModel} ");
            var response = await _courseService.AdminGetSearchAsync(searchModel);
            return Ok(response);
        }
    }
}
