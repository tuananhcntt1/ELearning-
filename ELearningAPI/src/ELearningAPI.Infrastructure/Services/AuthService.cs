using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace ELearningAPI.Infrastructure.Services
{
    public class AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signIn,
        IUnitOfWork unitOfWork,
        IConfiguration config,
        IOptions<FrontendSettings> frontendSettings,
        IEmailService emailService,
        IEmailTemplateService templateService
        ) : IAuthService
    {
        private const string REFRESH_LOGIN_PROVIDER = "MyApp";
        private const string REFRESH_TOKEN_NAME = "RefreshToken";

        public async Task<ApiResponse<Guid>> RegisterAsync(
            RegisterDto dto,
            CancellationToken ct = default
        )
        {
            await unitOfWork.BeginTransactionAsync(ct);
            try
            {
                var user = new ApplicationUser { UserName = dto.Username, Email = dto.Email };

                var resCreate = await userManager.CreateAsync(user, dto.Password);
                if (!resCreate.Succeeded)
                {
                    var err = string.Join("; ", resCreate.Errors.Select(e => e.Description));
                    throw new ValidationException($"Failed to create user: {err}");
                }

                var resRole = await userManager.AddToRoleAsync(user, Roles.Default);
                if (!resRole.Succeeded)
                {
                    await userManager.DeleteAsync(user);
                    var err = string.Join("; ", resRole.Errors.Select(e => e.Description));
                    throw new ApplicationException($"Failed to assign default role: {err}");
                }

                await unitOfWork.GetRepository<DomainUser, Guid>().AddAsync(new DomainUser { Id = user.Id });
                await unitOfWork.SaveChangesAsync(ct);
                await unitOfWork.CommitTransactionAsync(ct);
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = HttpUtility.UrlEncode(token);
                var baseUri = new Uri(frontendSettings.Value.BaseUrl);
                var callbackUrl = new Uri(baseUri, $"Auth/VerifyRegistration?userId={user.Id}&token={encodedToken}").ToString();
                await SendEmailConfirmationAsync(user.Email!, callbackUrl);

                return ApiResponse<Guid>.SuccessResponse(
                    user.Id,
                    $"User {user.UserName} registered successfully",
                    HttpStatusCode.Created
                );
            }
            catch
            {
                await unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }

        public async Task<ApiResponse<AuthResultDto>> LoginAsync(
            LoginDto dto,
            CancellationToken ct = default
        )
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                throw new ValidationException("Username and Password must be provided.");

            var user = await userManager.FindByNameAsync(dto.Username)
                     ?? throw new UnauthorizedException("Invalid username or password.");

            await userManager.IsEmailConfirmedAsync(user)
                .ContinueWith(t =>
                {
                    if (!t.Result)
                        throw new UnauthorizedException($"Email {user.Email} not confirmed.");
                }, ct);

            var signInRes = await signIn.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
            if (!signInRes.Succeeded)
                throw new UnauthorizedException("Invalid username or password.");

            var roles = await userManager.GetRolesAsync(user);
            var accessToken = CreateAccessToken(user, roles, out var expiresIn);
            var refreshToken = CreateRefreshToken(user, out _);

            await userManager.RemoveAuthenticationTokenAsync(user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME);
            await userManager.SetAuthenticationTokenAsync(user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME, refreshToken);
            var updateUser = await userManager.UpdateAsync(user);
            if (!updateUser.Succeeded)
            {
                var err = string.Join("; ", updateUser.Errors.Select(e => e.Description));
                throw new ApplicationException($"Failed to save refresh token: {err}");
            }

            var data = new AuthResultDto(accessToken, refreshToken, expiresIn);
            return ApiResponse<AuthResultDto>.SuccessResponse(
                data,
                $"User {user.UserName} logged in successfully",
                HttpStatusCode.OK
            );
        }

        public async Task<ApiResponse<AuthResultDto>> RefreshTokenAsync(
            string refreshToken,
            CancellationToken ct = default
        )
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new BadRequestException("RefreshToken must be provided.");

            var principal =
                GetPrincipalFromRefreshToken(refreshToken)
                ?? throw new UnauthorizedException("Invalid refresh token.");
            var userId =
                principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new UnauthorizedException("Invalid refresh token.");

            var user = await userManager.FindByIdAsync(userId)
                      ?? throw new NotFoundException("User not found.");

            var stored = await userManager.GetAuthenticationTokenAsync(
                             user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME);
            if (stored != refreshToken)
                throw new BadRequestException("Invalid refresh token.");

            var roles = await userManager.GetRolesAsync(user);
            var newAccessToken = CreateAccessToken(user, roles, out var expiresIn);
            var newRefreshToken = CreateRefreshToken(user, out _);

            await userManager.RemoveAuthenticationTokenAsync(user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME);
            await userManager.SetAuthenticationTokenAsync(user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME, newRefreshToken);
            await userManager.UpdateAsync(user);

            var data = new AuthResultDto(newAccessToken, newRefreshToken, expiresIn);
            return ApiResponse<AuthResultDto>.SuccessResponse(
                data,
                $"Tokens refreshed for user {user.UserName}",
                HttpStatusCode.Created
            );
        }

        public async Task<ApiResponse> LogoutAsync(
            string refreshToken,
            CancellationToken ct = default
        )
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return ApiResponse.SuccessResponse("Logged out", HttpStatusCode.OK);

            ClaimsPrincipal? principal = null;
            try
            {
                principal = GetPrincipalFromRefreshToken(refreshToken);
            }
            catch { }

            if (principal is not null)
            {
                var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await userManager.FindByIdAsync(userId);
                    if (user is not null)
                    {
                        // get stored token (may be null or different)
                        var stored = await userManager.GetAuthenticationTokenAsync(
                            user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME);

                        if (stored == refreshToken)
                        {
                            await userManager.RemoveAuthenticationTokenAsync(
                                user, REFRESH_LOGIN_PROVIDER, REFRESH_TOKEN_NAME);

                            var upd = await userManager.UpdateAsync(user);
                            if (!upd.Succeeded)
                            {
                                var err = string.Join("; ", upd.Errors.Select(e => e.Description));
                                //  _logger.LogError("Failed to revoke refresh token on logout: {Errors}", err);
                            }
                        }
                    }
                }
            }

            return ApiResponse.SuccessResponse("Logged out", HttpStatusCode.OK);
        }

        public async Task<ApiResponse<string>> GenerateEmailConfirmationTokenAsync(
            Guid userId,
            CancellationToken ct = default
        )
        {
            var user = await userManager.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException("User not found.");
            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = HttpUtility.UrlEncode(token);
            var baseUri = new Uri(frontendSettings.Value.BaseUrl);
            var callbackUrl = new Uri(baseUri, $"Auth/VerifyRegistration?userId={user.Id}&token={encodedToken}").ToString();
            await SendEmailConfirmationAsync(user.Email!, callbackUrl);
            return ApiResponse<string>.SuccessResponse(
                token,
                "Email confirmation token generated successfully",
                HttpStatusCode.OK
            );
        }

        public async Task<ApiResponse> ConfirmEmailAsync(
            ConfirmEmailDto dto,
            CancellationToken ct = default
        )
        {
            var user = await userManager.FindByIdAsync(dto.UserId.ToString());
            if (user == null)
                throw new NotFoundException("User not found.");

            var result = await userManager.ConfirmEmailAsync(user, dto.Token);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new ApplicationException($"Failed to confirm email: {errors}");
            }

            return ApiResponse.SuccessResponse("Email confirmed successfully", HttpStatusCode.OK);
        }

        public async Task<ApiResponse<string>> GeneratePasswordResetTokenAsync(
            string email,
            CancellationToken ct = default
        )
        {
            var user = await userManager.FindByEmailAsync(email) ?? throw new NotFoundException("User not found.");
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = HttpUtility.UrlEncode(token);
            var baseUri = new Uri(frontendSettings.Value.BaseUrl);
            var callbackUrl = new Uri(baseUri, $"Auth/ResetPassword?userId={user.Id}&token={encodedToken}").ToString();
            await SendPasswordResetAsync(
                user.Email!,
                callbackUrl
            );
            return ApiResponse<string>.SuccessResponse(
                token,
                "Password reset token generated successfully",
                HttpStatusCode.OK
            );
        }

        public async Task<ApiResponse> ResetPasswordAsync(
            ResetPasswordDto dto,
            CancellationToken ct = default
        )
        {
            var user = await userManager.FindByIdAsync(dto.UserId) ?? throw new NotFoundException("User not found.");
            var result = await userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new ApplicationException($"Failed to reset password: {errors}");
            }

            return ApiResponse.SuccessResponse("Password reset successfully", HttpStatusCode.OK);
        }

        public async Task<ApiResponse> ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto,
            CancellationToken ct = default
        )
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new NotFoundException("User not found.");

            var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errorMsg =
                    result.Errors.FirstOrDefault()?.Description ?? "Failed to change password.";
                throw new ValidationException(errorMsg);
            }

            return ApiResponse.SuccessResponse("Password changed successfully", HttpStatusCode.OK);
        }

        private string CreateAccessToken(ApplicationUser user, IList<string> roles, out int expiresInSeconds)
        {
            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim> {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            int minutes = int.Parse(config["Jwt:AccessTokenExpiryMinutes"] ?? "15");
            var now = DateTime.UtcNow;
            var exp = now.AddMinutes(minutes);
            expiresInSeconds = (int)TimeSpan.FromMinutes(minutes).TotalSeconds;

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: exp,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string CreateRefreshToken(ApplicationUser user, out DateTime expires)
        {
            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            int days = int.Parse(config["Jwt:RefreshTokenExpiryDays"] ?? "7");
            var now = DateTime.UtcNow;
            expires = now.AddDays(days);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private ClaimsPrincipal GetPrincipalFromRefreshToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);

            var vp = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = bool.Parse(config["Jwt:ValidateIssuer"] ?? "true"),
                ValidIssuer = config["Jwt:Issuer"],
                ValidateAudience = bool.Parse(config["Jwt:ValidateAudience"] ?? "true"),
                ValidAudience = config["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(int.Parse(config["Jwt:ClockSkewMinutes"] ?? "1"))
            };

            try
            {
                var principal = handler.ValidateToken(token, vp, out var secToken);
                if (
                    !(secToken is JwtSecurityToken jwt)
                    || !jwt.Header.Alg.Equals(
                        SecurityAlgorithms.HmacSha256,
                        StringComparison.InvariantCultureIgnoreCase
                    )
                )
                {
                    return null;
                }

                return principal;
            }
            catch (Exception ex)
                when (ex is SecurityTokenException
                    || ex is ArgumentException
                    || ex is FormatException
                )
            {
                return null;
            }
        }

        public async Task SendPasswordResetAsync(string email, string callbackUrl)
        {
            var template = await templateService.GetPasswordResetTemplate(callbackUrl);
            await emailService.SendEmailAsync(email, "Reset Your Password", template);
        }

        public async Task SendEmailConfirmationAsync(string email, string callbackUrl)
        {
            var template = await templateService.GetConfirmationEmailTemplate(callbackUrl);
            await emailService.SendEmailAsync(email, "Confirm your email", template);
        }
    }
}
