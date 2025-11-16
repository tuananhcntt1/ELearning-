using System.Net;
using ELearningAPI.Application.DTOs.UserQuiz;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserQuizController : ControllerBase
    {
        private readonly IUserQuizService _userQuizService;

        public UserQuizController(IUserQuizService userQuizService)
        {
            _userQuizService = userQuizService;
        }

        /// <summary>
        /// Start a quiz and get quiz questions
        /// </summary>
        [HttpPost("start")]
        [ProducesResponseType(typeof(ApiResponse<UserQuizStartDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> StartQuiz([FromBody] CreateUserQuizDto dto)
        {
            var result = await _userQuizService.StartQuizAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// Submit quiz answers and get results
        /// </summary>
        [HttpPost("submit")]
        [ProducesResponseType(typeof(ApiResponse<UserQuizResultDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.Forbidden)]
        public async Task<IActionResult> SubmitQuiz([FromBody] UserQuizSubmissionDto dto)
        {
            var result = await _userQuizService.SubmitQuizAsync(dto);
            return Ok(result);
        }

        /// <summary>
        /// Get user quiz by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserQuizDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _userQuizService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// Get all user quizzes with optional filtering
        /// </summary>
        [HttpGet]
        [ProducesResponseType(
            typeof(ApiResponse<IEnumerable<UserQuizDto>>),
            (int)HttpStatusCode.OK
        )]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? quizId = null,
            [FromQuery] Boolean? isCompleted = null,
            [FromQuery] Boolean? isPassed = null,
            [FromQuery] Boolean? latestAttempt = null
        )
        {
            var result = await _userQuizService.GetAllAsync(
                quizId,
                isCompleted,
                isPassed,
                latestAttempt
            );
            return Ok(result);
        }
    }
}
