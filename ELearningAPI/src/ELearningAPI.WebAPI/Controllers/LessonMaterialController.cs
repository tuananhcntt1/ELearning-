using ELearningAPI.Application.DTOs.LessonMaterial;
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
    public class LessonMaterialController : ControllerBase
    {
        private readonly ILessonMaterialService _lessonMaterialService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly ILogger<LessonMaterialController> _logger;

        public LessonMaterialController(
            ILessonMaterialService lessonMaterialService,
            ICloudinaryService cloudinaryService,
            ILogger<LessonMaterialController> logger)
        {
            _lessonMaterialService = lessonMaterialService ?? throw new ArgumentNullException(nameof(lessonMaterialService));
            _cloudinaryService = cloudinaryService ?? throw new ArgumentNullException(nameof(cloudinaryService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpPost("lesson-materials")]
        public async Task<IActionResult> Create([FromForm] CreateLessonMaterialDto dto)
        {
            _logger.LogInformation("Creating lesson material for lesson: {LessonId}, File: {FileName}",
                dto.LessonId, dto.File?.FileName);
            var response = await _lessonMaterialService.CreateAsync(dto);
            _logger.LogInformation("Create lesson material completed with status: {StatusCode}, Material ID: {MaterialId}",
                response.StatusCode, response.Data?.Id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("lesson-materials/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Deleting lesson material: {MaterialId}", id);
            var response = await _lessonMaterialService.DeleteAsync(id);
            _logger.LogInformation("Delete lesson material {MaterialId} completed with status: {StatusCode}",
                id, response.StatusCode);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("lesson-materials/download/{id}")]
        public async Task<IActionResult> Download(Guid id)
        {
            _logger.LogInformation("Downloading lesson material: {MaterialId}", id);
            var material = await _lessonMaterialService.GetByIdAsync(id);

            if (material.Data == null)
            {
                _logger.LogError("Lesson material not found: {MaterialId}", id);
                return NotFound(new ApiResponse
                {
                    StatusCode = HttpStatusCode.NotFound,
                    Message = "Material not found."
                });
            }

            var fileUrl = _cloudinaryService.GetFileUrl("raw", material.Data.FileUrl);
            _logger.LogInformation("Download lesson material {MaterialId} redirecting to: {FileUrl}", id, fileUrl);
            return Redirect(fileUrl);
        }
    }
}