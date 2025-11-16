using System.Net.Http;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Scriban;
using WebApp.Controllers;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.LessonMaterial;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.Lesson;
using WebApp.ViewModels.LessonMaterial;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LessonMaterialController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public LessonMaterialController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        [Route("{area}/{controller}/Create")]
        public async Task<IActionResult> Create(Guid lessonId, Guid sectionId, string courseSlug)
        {
            LessonDto lessonDto = await _eLearningApiClient.GetLessonById(lessonId);
            ViewBag.lessonTitle = lessonDto.Title;
            var createLessonMaterialVm = new CreateLessonMaterialVm
            {
                LessonId = lessonId
            };
            return View(createLessonMaterialVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("{area}/{controller}/Create")]
        public async Task<IActionResult> Create(Guid lessonId, Guid sectionId, string courseSlug, CreateLessonMaterialVm createLessonMaterial)
        {
            LessonDto lessonDto = await _eLearningApiClient.GetLessonById(lessonId);
            ViewBag.lessonTitle = lessonDto.Title;
            if (!ModelState.IsValid)
            {
                List<string> errors = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                string errorMessage = string.Join("\n", errors);
                NotifyError($"ModelState Invalid! {errorMessage}");
                return View(createLessonMaterial);
            }
            try
            {
                // Create Lesson Material
                var createLessonMaterialDto = _mapper.Map<CreateLessonMaterialDto>(createLessonMaterial);
                LessonMaterialDto lessonMaterialDataResponse = await _eLearningApiClient.CreateLessonMaterialAsync(createLessonMaterialDto);
                NotifySuccess("Create Lesson Material Successfully!");
                return RedirectToAction("Edit", "Lesson", new { courseSlug = courseSlug, sectionId = sectionId, lessonId = lessonId });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(createLessonMaterial);
            }
        }

        public virtual async Task<IActionResult> OnGetDownloadFile(string fileUrl)
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(fileUrl);
            response.EnsureSuccessStatusCode();

            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
            // Extract filename from URL
            //var fileName = "DownloadedFile1.pdf"; // Extract filename if needed
            var fileName = Path.GetFileName(new Uri(fileUrl).AbsolutePath);

            return File(fileBytes, contentType, fileName);
        }

        public async Task<IActionResult> Delete(Guid lessonMaterialId, Guid lessonId, Guid sectionId, string courseSlug)
        {
            try
            {
                // Delete Lesson Material
                await _eLearningApiClient.DeleteLessonMaterialAsync(lessonMaterialId);
                NotifySuccess("Delete Lesson Material Successfully!");
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
            }
            return RedirectToAction("Edit", "Lesson", new { courseSlug = courseSlug, sectionId = sectionId, lessonId = lessonId });
        }
    }
}
