using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ELearningAPI.WebAPI.Controllers.AdminControllers
{
    [ApiController]
    [Route("api/admin/user")]
    [Authorize(Roles = "Admin")]
    public class AdminUserController(IUserService userService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto, CancellationToken cancellationToken)
        {
            var result = await userService.CreateUserAsync(dto, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
        {
            var result = await userService.GetAllUsersAsync(cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
        {
            var result = await userService.GetUserByIdAsync(id, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateUser(
            Guid id,
            [FromBody] UpdateUserForAdminDto dto,
            CancellationToken cancellationToken)
        {
            var result = await userService.UpdateUserAsync(id, dto, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
        {
            var result = await userService.DeleteUserAsync(id, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }

        [HttpPost("ban")]
        public async Task<IActionResult> BanUser([FromBody] BanUserDto dto, CancellationToken cancellationToken)
        {
            var result = await userService.BanUserAsync(dto, cancellationToken);
            return StatusCode((int)result.StatusCode, result);
        }
    }
}
