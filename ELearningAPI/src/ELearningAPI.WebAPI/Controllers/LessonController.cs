using ELearningAPI.Application.DTOs.Lesson;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        private readonly ILogger<LessonController> _logger;

        public LessonController(
            ILessonService lessonService,
            ILogger<LessonController> logger)
        {
            _lessonService = lessonService ?? throw new ArgumentNullException(nameof(lessonService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("lesson/id/{id}")]
        [ProducesResponseType(typeof(ApiResponse<LessonDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            _logger.LogInformation("Getting lesson by ID: {LessonId}", id);
            var response = await _lessonService.GetByIdAsync(id);
            _logger.LogInformation("Get lesson by ID {LessonId} completed with status: {StatusCode}", id, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("lesson/{slug}")]
        [ProducesResponseType(typeof(ApiResponse<LessonDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            _logger.LogInformation("Getting lesson by slug: {Slug}", slug);
            var response = await _lessonService.GetBySlugAsync(slug);
            _logger.LogInformation("Get lesson by slug {Slug} completed with status: {StatusCode}", slug, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("lesson")]
        [ProducesResponseType(typeof(ApiResponse<LessonDto>), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateLessonDto dto)
        {
            _logger.LogInformation("Creating new lesson for section: {SectionId}", dto.SectionId);
            var response = await _lessonService.CreateAsync(dto);
            _logger.LogInformation("Create lesson completed with status: {StatusCode}, Lesson ID: {LessonId}",
                response.StatusCode, response.Data?.Id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("lesson/update/{id}")]
        [ProducesResponseType(typeof(ApiResponse<LessonDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLessonDto dto)
        {
            _logger.LogInformation("Updating lesson: {LessonId}", id);
            var response = await _lessonService.UpdateAsync(id, dto);
            _logger.LogInformation("Update lesson {LessonId} completed with status: {StatusCode}", id, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("lesson/delete/{id}")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Deleting lesson: {LessonId}", id);
            var response = await _lessonService.DeleteAsync(id);
            _logger.LogInformation("Delete lesson {LessonId} completed with status: {StatusCode}", id, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPost("lesson/{lessonId}/complete")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MarkLessonAsCompleted(Guid lessonId)
        {
            _logger.LogInformation("Marking lesson as completed: {LessonId}", lessonId);
            var response = await _lessonService.MarkLessonAsCompleted(lessonId);
            _logger.LogInformation("Mark lesson {LessonId} as completed with status: {StatusCode}", lessonId, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}