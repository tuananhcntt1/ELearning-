using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using WebApp.Controllers;
using WebApp.Interfaces;
using WebApp.ViewModels.Tag;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TagController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public TagController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index()
        {

            var resultList = new List<TagVm>();
            try
            {
                var tags = await _eLearningApiClient.GetTagList();
                foreach (var tag in tags)
                {
                    string? creatorName = null;
                    string? modifierName = null;

                    // Safely get creator
                    if (tag.CreatedBy != Guid.Empty)
                    {
                        try
                        {
                            var createUser = await _eLearningApiClient.GetUserById(tag.CreatedBy);
                            if (createUser?.FullName != null)
                                creatorName = createUser.FullName;
                        }
                        catch
                        {
                            creatorName = "Unknown";
                        }
                    }

                    if (tag.LastModifiedBy.HasValue && tag.LastModifiedBy.Value != Guid.Empty)
                    {
                        try
                        {
                            var modifyUser = await _eLearningApiClient.GetUserById(tag.LastModifiedBy.Value);
                            if (modifyUser?.FullName != null)
                                modifierName = modifyUser.FullName;
                        }
                        catch
                        {
                            modifierName = "Unknown";
                        }
                    }

                    resultList.Add(new TagVm
                    {
                        Id = tag.Id,
                        Name = tag.Name,
                        Slug = tag.Slug,
                        CreatedDate = tag.CreatedDate,
                        CreateName = creatorName ?? "Unknown",
                        LastModified = tag.LastModified,
                        ModifyName = modifierName ?? "N/A"
                    });
                }

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading tag list. Please try again.";
                NotifyError($"Error loading tag list. Please try again. {ex.Message}");
            }

            return View(resultList);
        }
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var tag = await _eLearningApiClient.GetTagByIdAsync(id);
                if (tag == null)
                {
                    NotifyError("Tag not found.");
                    return RedirectToAction(nameof(Index));
                }

                // Safely get user info
                string? creatorName = null;
                string? modifierName = null;

                if (tag.CreatedBy != Guid.Empty)
                {
                    try
                    {
                        var createUser = await _eLearningApiClient.GetUserById(tag.CreatedBy);
                        if (createUser?.FullName != null)
                            creatorName = createUser.FullName;
                    }
                    catch
                    {
                        creatorName = "Unknown";
                    }
                }

                if (tag.LastModifiedBy.HasValue && tag.LastModifiedBy.Value != Guid.Empty)
                {
                    try
                    {
                        var modifyUser = await _eLearningApiClient.GetUserById(tag.LastModifiedBy.Value);
                        if (modifyUser?.FullName != null)
                            modifierName = modifyUser.FullName;
                    }
                    catch
                    {
                        modifierName = "Unknown";
                    }
                }


                var newTag = new TagVm
                {
                    Id = tag.Id,
                    Name = tag.Name,
                    Slug = tag.Slug,
                    CreatedDate = tag.CreatedDate,
                    CreateName = creatorName ?? "Unknown",
                    LastModified = tag.LastModified,
                    ModifyName = modifierName ?? "N/A"
                };

                return View(newTag);
            }
            catch (Exception ex)
            {
                NotifyError($"Error loading tag details: {ex.Message}");
                return RedirectToAction(nameof(Index));

            }

        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTagVm model)
        {
            if (!ModelState.IsValid)
            {
                NotifyError("Invalid data submitted.");
                return View(model);
            }

            try
            {
                var tagId = await _eLearningApiClient.CreateTagAsync(model);
                if (tagId != Guid.Empty)
                {
                    NotifySuccess("Create Tag successfully.");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    NotifyError("Failed to create tag.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                NotifyError($"Error: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var tag = await _eLearningApiClient.GetTagByIdAsync(id);
                if (tag == null)
                {
                    NotifyError("Tag not found.");
                    return RedirectToAction(nameof(Index));
                }

                var tagVM = _mapper.Map<UpdateTagVm>(tag);
                tagVM.OriginalTitle = tag.Name;
                return View(tagVM);
            }
            catch (Exception ex)
            {
                NotifyError($"Failed to get tag's data: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateTagVm model)
        {
            if (!ModelState.IsValid)
            {
                NotifyError("Invalid input.");
                return View(model);
            }
            try
            {
                await _eLearningApiClient.UpdateTagAsync(id, model);
                NotifySuccess("Tag updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                NotifyError($"Update failed: {ex.Message}");
                return View(model);
            }
        }


        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
            {
                NotifyError("Invalid tag ID.");
                return RedirectToAction(nameof(Index));
            }
            bool isDeleted = await _eLearningApiClient.DeleteTagAsync(id);
            if (isDeleted)
            {
                NotifySuccess("Tag deleted successfully.");
            }
            else
            {
                NotifyError("Failed to delete tag.");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
