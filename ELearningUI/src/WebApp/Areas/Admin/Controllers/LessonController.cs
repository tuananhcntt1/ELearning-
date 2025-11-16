using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApp.Controllers;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.Lesson;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LessonController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public LessonController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        [Route("{area}/{controller}/Create")]
        public async Task<IActionResult> Create(Guid sectionId, string courseSlug)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;
            var createLessonVm = new CreateLessonVm
            {
                SectionId = sectionId
            };
            return View(createLessonVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("{area}/{controller}/Create")]
        public async Task<IActionResult> Create(Guid sectionId, string courseSlug, CreateLessonVm createLesson)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;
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
                return View(createLesson);
            }
            try
            {
                // Create Lesson
                var createLessonDto = _mapper.Map<CreateLessonDto>(createLesson);
                LessonDto lessonDataResponse = await _eLearningApiClient.CreateLessonAsync(createLessonDto);
                NotifySuccess("Create Lesson Successfully!");
                return RedirectToAction("Edit", "Section", new { courseSlug = courseSlug, sectionId = createLesson.SectionId });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(createLesson);
            }
        }

        [Route("{area}/{controller}/{lessonId}/Edit")]
        public async Task<IActionResult> Edit(Guid lessonId, Guid sectionId, string courseSlug)
        {
            // Lesson
            LessonDto lessonDto = await _eLearningApiClient.GetLessonById(lessonId);
            var updateLessonVm = _mapper.Map<UpdateLessonVm>(lessonDto);

            // Lesson LessonMaterial Partial
            var lessonVm = _mapper.Map<LessonVm>(lessonDto);
            updateLessonVm.JsonLessonVm = JsonConvert.SerializeObject(lessonVm);
            updateLessonVm.OriginalTitle = updateLessonVm.Title;
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;

            return View(updateLessonVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("{area}/{controller}/{lessonId}/Edit")]
        public async Task<IActionResult> Edit(Guid lessonId, Guid sectionId, string courseSlug, UpdateLessonVm updateLesson)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;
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
                return View(updateLesson);
            }
            try
            {
                // Update Lesson
                var updateLessonDto = _mapper.Map<UpdateLessonDto>(updateLesson);
                LessonDto lessonDataResponse = await _eLearningApiClient.UpdateLessonAsync(lessonId, updateLessonDto);
                NotifySuccess("Update Lesson Successfully!");
                return RedirectToAction("Edit", "Section", new { courseSlug = courseSlug, sectionId = sectionId });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(updateLesson);
            }
        }

        public async Task<IActionResult> Delete(Guid lessonId, Guid sectionId, string courseSlug)
        {
            try
            {
                await _eLearningApiClient.DeleteLessonAsync(lessonId);
                NotifySuccess("Delete Lesson Successfully!");
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
            }
            return RedirectToAction("Edit", "Section", new { courseSlug = courseSlug, sectionId = sectionId });
        }
    }
}
