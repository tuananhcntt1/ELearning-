using System.Net;
using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningAPI.WebAPI.Controllers.AdminController
{
    [ApiController]
    [Route("api/admin/tags")]
    [Authorize(Roles = "Admin")]
    public class AdminTagController : ControllerBase
    {
        private readonly ITagService _tagService;
        private readonly ILogger<AdminTagController> _logger;
        public AdminTagController(ITagService tagService, ILogger<AdminTagController> logger)
        {
            _tagService = tagService ?? throw new ArgumentNullException(nameof(tagService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<TagAdminDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetAllTags([FromQuery] TagSearchDto searchModel)
        {
            _logger.LogInformation($"Action GetAllTags with DTO: {searchModel} ");
            var response = await _tagService.AdminGetSearchAsync(searchModel);
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<Guid>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateTagDto dto)
        {
            _logger.LogInformation($"Action Create called with DTO: {dto}");
            var response = await _tagService.CreateAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTagDto dto)
        {
            _logger.LogInformation($"Action Update called with ID: {id} and DTO: {dto}");
            var response = await _tagService.UpdateAsync(id, dto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation($"Action Delete called with ID: {id}");
            var response = await _tagService.DeleteAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
