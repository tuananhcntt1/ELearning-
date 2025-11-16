using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using WebApp.Consts;
using WebApp.DTOs.Auth;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Auth;

namespace WebApp.Controllers
{
    public class AuthController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService, IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _authService = authService;
            _eLearningApiClient = eLearningApiClient;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null, string? msg = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;

            if (msg is not null)
                NotifyError(msg);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInputVm inputVm, string? returnUrl = null)
        {
            var inputDto = _mapper.Map<LoginDto>(inputVm);

            try
            {
                ClaimsPrincipal claimsPrincipal = await _authService.Login(inputDto);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    claimsPrincipal,
                    new AuthenticationProperties { IsPersistent = true }
                );
            }
            catch (ApiHttpException exception)
                when (exception is ApiBadRequestException || exception is ApiUnauthorizedException)
            {
                NotifyError(exception, "Failed to log in.");
                return View(inputVm);
            }

            if (returnUrl is not null && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            string? refreshToken = User.FindFirst(AuthConsts.RefreshTokenClaimName)?.Value;

            if (User.Identity == null || !User.Identity.IsAuthenticated || string.IsNullOrEmpty(refreshToken))
            {
                NotifyError("You are not logged in.");
                return RedirectToAction(nameof(Login));
            }

            try
            {
                await _authService.Logout(refreshToken);
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                NotifySuccess("You have been logged out.");
                return RedirectToAction(nameof(Login));
            }
            catch (ApiHttpException exception)
                when (exception is ApiBadRequestException || exception is ApiUnauthorizedException)
            {
                NotifyError(exception, "Failed to log out.");
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult CompleteRegistration()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterInputVm inputVm)
        {
            var inputDto = _mapper.Map<RegisterDto>(inputVm);
            try
            {
                await _eLearningApiClient.RegisterUser(inputDto);
                return RedirectToAction(nameof(CompleteRegistration));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to register user.");
                return View(inputVm);
            }
        }

        public IActionResult VerifyRegistration(Guid userId, string token)
        {
            var viewModel = new VerifyRegistrationInputVm { UserId = userId, Token = token };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyRegistration(VerifyRegistrationInputVm inputVm)
        {
            var inputDto = _mapper.Map<ConfirmEmailDto>(inputVm);
            try
            {
                await _authService.VerifyRegistration(inputDto);
                NotifySuccess("Your account has been verified. Please log in.");
                return RedirectToAction(nameof(Login));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to verify user.");
                return View(inputVm);
            }
        }

        public IActionResult ForgotPassword()
        {
            return View();
        }

        public IActionResult ResetPasswordEmailSent()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordInputVm inputVm)
        {
            try
            {
                await _authService.RequestResetPassword(inputVm.Email);
                return RedirectToAction(nameof(ResetPasswordEmailSent));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to reset password.");
                return View(inputVm);
            }
        }

        public IActionResult ResetPassword(Guid userId, string token)
        {
            var viewModel = new ResetPasswordInputVm { UserId = userId, Token = token };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordInputVm inputVm)
        {
            var inputDto = _mapper.Map<ResetPasswordDto>(inputVm);
            try
            {
                await _authService.ResetPassword(inputDto);
                NotifySuccess("Your password has been reset. Please log in.");
                return RedirectToAction(nameof(Login));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to reset password.");
                return RedirectToAction(nameof(ResetPassword), new { userId = inputVm.UserId, token = inputVm.Token });
            }
        }
    }
}
