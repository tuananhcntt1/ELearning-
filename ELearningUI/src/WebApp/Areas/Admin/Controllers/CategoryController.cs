using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Controllers;
using WebApp.DTOs.Category;
using WebApp.Interfaces;
using WebApp.ViewModels.Category;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public CategoryController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!ModelState.IsValid)
            {
                NotifyError("Invalid input.");
                return View();
            }
            try
            {
                await _eLearningApiClient.DeleteCategory(id);
                NotifySuccess("Delete Category successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                NotifyError($"Delete failed: {ex.Message}");
                return View();
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var category = await _eLearningApiClient.GetCategoryAdminById(id);
                if (category == null)
                {
                    NotifyError("Category not found.");
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = new UpdateCategoryVm
                {
                    Name = category.Name,
                    OriginalTitle = category.Name
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                NotifyError($"Error loading category: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateCategoryVm model)
        {
            if (!ModelState.IsValid)
            {
                NotifyError("Invalid input.");
                return View(model);
            }
            try
            {
                var dto = new UpdateCategoryDto
                {
                    Name = model.Name
                };
                await _eLearningApiClient.UpdateCategory(id, dto);
                NotifySuccess("Category updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                NotifyError($"Update failed: {ex.Message}");
                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Detail(Guid id)
        {
            try
            {
                var category = await _eLearningApiClient.GetCategoryAdminById(id);
                if (category == null)
                {
                    NotifyError("Category not found.");
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = _mapper.Map<CategoryAdminVm>(category);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                NotifyError($"Error loading category detail: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] CategorySearchDto query)
        {
            var resultList = new List<CategoryAdminVm>();
            try
            {
                query.PageSize = 1000;
                var response = await _eLearningApiClient.GetCategoryAdminList(query);

                resultList = _mapper.Map<List<CategoryAdminVm>>(response.Items);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading category list. Please try again.";
                NotifyError($"Error loading category list. Please try again. {ex.Message}");
            }

            return View(resultList);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryVm model)
        {
            if (!ModelState.IsValid)
            {
                NotifyError("Invalid data submitted.");
                return View(model);
            }

            try
            {
                var dto = new CreateCategoryDto
                {
                    Name = model.Name
                };
                var categoryId = await _eLearningApiClient.CreateCategory(dto);
                if (categoryId != Guid.Empty)
                {
                    NotifySuccess("Create Category successful.");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    NotifyError("Failed to create category.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                NotifyError($"Error: {ex.Message}");
                return View(model);
            }
        }
    }
}
