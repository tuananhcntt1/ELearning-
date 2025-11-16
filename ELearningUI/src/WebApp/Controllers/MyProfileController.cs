using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs.Auth;
using WebApp.DTOs.Course;
using WebApp.DTOs.User;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Auth;
using WebApp.ViewModels.Course;
using WebApp.ViewModels.MyProfile;

namespace WebApp.Controllers
{
    [Authorize]
    public class MyProfileController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public MyProfileController(IELearningApiClient eLearningApiClient, IMapper _mapper)
            : base(_mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index()
        {
            UserDto userDto = await _eLearningApiClient.GetMyProfile();
            List<CourseProgressDto> incompleteCourseDtos = await _eLearningApiClient.GetMyIncompleteCourses();
            List<CourseProgressDto> completedCourseDtos = await _eLearningApiClient.GetMyCompletedCourses();

            var viewModel = new MyProfileVm
            {
                Id = userDto.Id,
                Username = userDto.UserName!,
                Email = userDto.Email!,
                FullName = userDto.FullName,
                DateOfBirth = userDto.DateOfBirth,
                Address = userDto.Address,
                IncompleteCourses = _mapper.Map<List<CourseProgressVm>>(incompleteCourseDtos),
                CompletedCourses = _mapper.Map<List<CourseProgressVm>>(completedCourseDtos),
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Update()
        {
            UserDto userDto = await _eLearningApiClient.GetMyProfile();

            var viewModel = new MyProfileInputVm
            {
                Username = userDto.UserName!,
                Email = userDto.Email!,
                FullName = userDto.FullName,
                DateOfBirth = userDto.DateOfBirth,
                Address = userDto.Address,
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(MyProfileInputVm inputVm)
        {
            var inputDto = _mapper.Map<UpdateProfileDto>(inputVm);

            try
            {
                await _eLearningApiClient.UpdateMyProfile(inputDto);
                NotifySuccess("Your profile has been updated.");
                return RedirectToAction(nameof(Index));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to update your profile.");
                return View(inputVm);
            }
        }

        public async Task<IActionResult> ChangePassword()
        {
            UserDto userDto = await _eLearningApiClient.GetMyProfile();
            var viewModel = new ChangePasswordInputVm { Username = userDto.UserName! };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordInputVm inputVm)
        {
            var inputDto = _mapper.Map<ChangePasswordDto>(inputVm);

            try
            {
                await _eLearningApiClient.ChangePassword(inputDto);
                NotifySuccess("Password changed successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (ApiBadRequestException)
            {
                // API doesn't return error message when password change fails
                NotifyError("Failed to change your password.");
                DisplayModelFieldError("CurrentPassword", new List<string> { "Current password is incorrect" });
                return View(inputVm);
            }
        }
    }
}
