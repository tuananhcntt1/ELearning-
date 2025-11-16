using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/user")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.Unauthorized)]
    public class UserController(
        ILogger<UserController> logger,
        IUserService userService,
        ICurrentUserService currentUser,
        ICourseService courseService,
        IContactService contactService) : ControllerBase
    {
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
        {
            var userId = currentUser.UserId
                ?? throw new UnauthorizedAccessException("User not authenticated");
            var result = await userService.GetUserByIdAsync(userId, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpGet("me/learning-progress")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CourseProgressDto>>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetMyLearningProgressAsync([FromQuery] LearningProgressFilter status = LearningProgressFilter.All)
        {
            logger.LogInformation("Action GetMyLearningProgressAsync called");
            var userId = currentUser.UserId
                ?? throw new UnauthorizedAccessException("User not authenticated");
            var response = await courseService.GetMyLearningProgressAsync(userId, status);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Update the profile of the currently authenticated user.
        /// </summary>
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileDto dto, CancellationToken cancellationToken)
        {

            var result = await userService.UpdateUserProfileAsync(dto, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost("contact")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> SendContact([FromBody] ContactFormDto dto, CancellationToken cancellationToken)
        {
            logger.LogInformation("User contact form submitted: {@ContactForm}", dto);
            var response = await contactService.SendContactFormAsync(dto, cancellationToken);
            return StatusCode((int)response.StatusCode, response);
        }
    }
}
