using System.Net;
using ELearningAPI.Application.DTOs.QuizQuestion;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuizQuestionController : ControllerBase
    {
        private readonly IQuizQuestionService _quizQuestionService;

        public QuizQuestionController(IQuizQuestionService quizQuestionService)
        {
            _quizQuestionService = quizQuestionService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<QuizQuestionDto>), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateQuizQuestionDto dto)
        {
            var response = await _quizQuestionService.CreateAsync(dto);
            return StatusCode((int)HttpStatusCode.Created, response);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<QuizQuestionDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _quizQuestionService.GetByIdWithDetailsAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }

        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(
            typeof(ApiResponse<IEnumerable<QuizQuestionDto>>),
            (int)HttpStatusCode.OK
        )]
        public async Task<IActionResult> GetAll([FromQuery] Guid? quizId = null)
        {
            var response = await _quizQuestionService.GetAllWithDetailsAsync(quizId);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<QuizQuestionDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateQuizQuestionDto dto)
        {
            var response = await _quizQuestionService.UpdateAsync(id, dto);
            return StatusCode((int)response.StatusCode, response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _quizQuestionService.DeleteAsync(id);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
