using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs.Enums;
using WebApp.DTOs.User;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.User;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public UserController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _eLearningApiClient.GetUserList();
            var viewModel = _mapper.Map<List<UserVm>>(response);
            return View(viewModel);
        }

        public IActionResult Create()
        {
            var viewModel = new CreateUserVm
            {
                AvailableRoles = new Dictionary<string, string>
                {
                    { UserRole.User.ToString(), "User" },
                    { UserRole.Admin.ToString(), "Admin" }
                }
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserDto createUserDto)
        {
            var viewModel = _mapper.Map<CreateUserVm>(createUserDto);
            try
            {
                UserDto resultDto = await _eLearningApiClient.CreateUser(createUserDto);
                NotifySuccess("Created user successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception, "Failed to create.");
                return View(viewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _eLearningApiClient.GetUserById(id);
            if (user == null) return NotFound();

            var viewModel = _mapper.Map<UpdateUserForAdminVm>(user);

            viewModel.Roles = user.Roles?.ToList() ?? new();
            viewModel.AvailableRoles = GetAvailableRoles();
            viewModel.OriginalTitle = user.FullName;

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateUserForAdminVm vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableRoles = GetAvailableRoles();
                return View(vm);
            }

            var updateDto = _mapper.Map<UpdateUserForAdminDto>(vm);

            try
            {
                await _eLearningApiClient.UpdateUser(id, updateDto);
                NotifySuccess("User updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (ApiBadRequestException ex)
            {
                NotifyError(ex, "Failed to update user.");
                vm.AvailableRoles = GetAvailableRoles();
                return View(vm);
            }
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _eLearningApiClient.DeleteUser(id);
                NotifySuccess("User deleted successfully.");
            }
            catch (ApiBadRequestException ex)
            {
                NotifyError(ex, "Failed to delete user.");
            }
            return RedirectToAction(nameof(Index));
        }

        private Dictionary<string, string> GetAvailableRoles()
        {
            return new()
                {
                    { UserRole.User.ToString(), "User" },
                    { UserRole.Admin.ToString(), "Admin" }
                };
        }

    }
}

