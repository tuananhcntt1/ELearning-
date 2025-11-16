using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _categoryService.GetByIdAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet("slug/{slug}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var response = await _categoryService.GetBySlugAsync(slug);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpGet]
        [ProducesResponseType(
            typeof(ApiResponse<IEnumerable<CategoryDto>>),
            (int)HttpStatusCode.OK
        )]
        public async Task<IActionResult> GetAll()
        {
            var response = await _categoryService.GetAllAsync();
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
