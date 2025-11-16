using System;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;

namespace ELearningAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>
        /// Register new user.
        /// </summary>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<Guid>), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var response = await _auth.RegisterAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Log in, return Access + Refresh token.
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<AuthResultDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var response = await _auth.LoginAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Refresh access and refresh tokens.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(ApiResponse<AuthResultDto>), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> Refresh(
            [FromHeader(Name = "Refresh-Token"), Required] string refreshToken
        )
        {
            var response = await _auth.RefreshTokenAsync(refreshToken);
            return StatusCode((int)response.StatusCode, response);
        }


        /// <summary>
        /// Logout: revoke refresh token. 
        /// Client must have header "Authorization" and "Refresh-Token".
        /// </summary>
        [HttpPost("logout")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> Logout(
            [FromHeader(Name = "Refresh-Token"), Required] string refreshToken
        )
        {
            var response = await _auth.LogoutAsync(refreshToken);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Create a token to confirm email address and return to the client.
        /// </summary>
        [HttpPost("confirm-email/token")]
        [ProducesResponseType(typeof(ApiResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GenerateConfirmEmailToken([FromBody] Guid userId)
        {
            var response = await _auth.GenerateEmailConfirmationTokenAsync(userId);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Confirm user's email address using the token received from the client.
        /// </summary>
        [HttpPost("confirm-email")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto dto)
        {
            var response = await _auth.ConfirmEmailAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Send password reset token to user's email.
        /// </summary>
        [HttpPost("password/forgot")]
        [ProducesResponseType(typeof(ApiResponse<string>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ForgotPassword([FromBody] string email)
        {
            var response = await _auth.GeneratePasswordResetTokenAsync(email);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Reset password using the token received from the client.
        /// </summary>
        [HttpPost("password/reset")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var response = await _auth.ResetPasswordAsync(dto);
            return StatusCode((int)response.StatusCode, response);
        }

        /// <summary>
        /// Change password (login user only).
        /// </summary>
        [Authorize]
        [HttpPost("password/change")]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ApiResponse), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? throw new UnauthorizedException("User not authenticated.");

            var response = await _auth.ChangePasswordAsync(userId, dto);
            return StatusCode((int)response.StatusCode, response);
        }

    }
}
