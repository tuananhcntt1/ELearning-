using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApp.Controllers;
using WebApp.DTOs.Course;
using WebApp.DTOs.Section;
using WebApp.Interfaces;
using WebApp.ViewModels.Section;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SectionController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public SectionController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Create(Guid courseId, string courseSlug)
        {
            var createSection = new CreateSectionVm();
            createSection.CourseId = courseId;
            CourseDetailDto courseDetailDto = await _eLearningApiClient.GetCourseDetails(courseSlug);
            ViewBag.courseTitle = courseDetailDto.Title;
            return View(createSection);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guid courseId, string courseSlug, CreateSectionVm createSection)
        {
            try
            {
                CourseDetailDto courseDetailDto = await _eLearningApiClient.GetCourseDetails(courseSlug);
                ViewBag.courseTitle = courseDetailDto.Title;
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
                    return View(createSection);
                }
                var createSectionDto = _mapper.Map<CreateSectionDto>(createSection);

                await _eLearningApiClient.CreateSectionAsync(createSectionDto);
                NotifySuccess("Create Section Successfully!");
                return RedirectToAction("Edit", "Course", new { slug = courseSlug });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(createSection);
            }
        }

        [Route("{area}/{controller}/{sectionId}/Edit")]
        public async Task<IActionResult> Edit(Guid sectionId, string courseSlug)
        {
            // Section
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            var updateSectionVm = _mapper.Map<UpdateSectionVm>(sectionDto);

            // Lesson and Quiz Partial
            var sectionVm = _mapper.Map<SectionVm>(sectionDto);
            //sectionVm.Lessons = CourseService.OrderLessonsOldestToNewest(sectionVm.Lessons);
            updateSectionVm.JsonSectionVm = JsonConvert.SerializeObject(sectionVm);
            updateSectionVm.OriginalName = updateSectionVm.Name;
            CourseDetailDto courseDetailDto = await _eLearningApiClient.GetCourseDetails(courseSlug);
            ViewBag.courseTitle = courseDetailDto.Title;
            return View(updateSectionVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("{area}/{controller}/{sectionId}/Edit")]
        public async Task<IActionResult> Edit(Guid sectionId, string courseSlug, UpdateSectionVm updateSection)
        {
            CourseDetailDto courseDetailDto = await _eLearningApiClient.GetCourseDetails(courseSlug);
            ViewBag.courseTitle = courseDetailDto.Title;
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
                return View(updateSection);
            }
            try
            {
                // Update Section
                var updateSectionDto = _mapper.Map<UpdateSectionDto>(updateSection);
                await _eLearningApiClient.UpdateSectionAsync(updateSection.Id, updateSectionDto);
                NotifySuccess("Update Section Successfully!");
                return RedirectToAction("Edit", "Course", new { slug = courseSlug });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(updateSection);
            }
        }

        public async Task<IActionResult> Delete(Guid sectionId, string courseSlug)
        {
            try
            {
                await _eLearningApiClient.DeleteSectionAsync(sectionId);
                NotifySuccess("Delete Section Successfully!");
                return RedirectToAction("Edit", "Course", new { slug = courseSlug });
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return RedirectToAction("Edit", "Course", new { slug = courseSlug });
            }
        }
    }
}
