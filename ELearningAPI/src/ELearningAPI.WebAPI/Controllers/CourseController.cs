using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ELearningAPI.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ILogger<CourseController> _logger;
        private readonly ICourseService _courseService;

        public CourseController(
            ILogger<CourseController> logger,
            ICourseService courseService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _courseService = courseService ?? throw new ArgumentNullException(nameof(courseService));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto dto)
        {
            _logger.LogInformation($"Action Create called with DTO: {dto}");
            var response = await _courseService.CreateAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<CourseDetailDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetCourseByIdAsync(Guid id)
        {
            _logger.LogInformation($"Action GetCourseByIdAsync called with ID: {id}");
            var response = await _courseService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("slug/{slug}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<CourseDetailDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetCourseBySlugAsync(string slug)
        {
            _logger.LogInformation($"Action GetCourseBySlugAsync called with slug: {slug}");
            var response = await _courseService.GetBySlugAsync(slug);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseDto dto)
        {
            _logger.LogInformation($"Action Update called with ID: {id} and DTO: {dto}");
            var response = await _courseService.UpdateAsync(id, dto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation($"Action Delete called with ID: {id}");
            var response = await _courseService.DeleteAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CourseDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetCoursesWithSearchModelAsync([FromQuery] CourseSearchDto searchModel)
        {
            _logger.LogInformation($"Action GetCoursesWithSearchModelAsync with DTO: {searchModel} ");
            var response = await _courseService.GetListCourseWithSearchModelAsync(searchModel);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("{id:guid}/enroll")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> EnrollCourseAsync(Guid id)
        {
            _logger.LogInformation($"Action EnrollCourseAsync called with ID: {id}");
            var response = await _courseService.EnrollCourseAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
