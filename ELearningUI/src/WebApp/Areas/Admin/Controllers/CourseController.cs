using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using WebApp.Controllers;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.DTOs.Enums;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CourseController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public CourseController(IELearningApiClient eLearningApiClient, IMapper mapper)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index([FromQuery] CourseListQueryDto query)
        {
            query.PageSize = int.MaxValue;
            var response = await _eLearningApiClient.GetCourseList(query);
            var viewModel = _mapper.Map<PagedResult<CourseVm>>(response);
            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            // Level Data
            var levels = from CourseLevel cl in Enum.GetValues(typeof(CourseLevel))
                         select new { ID = (int)cl, Name = cl.ToString() };
            ViewBag.Level = new SelectList(levels, "ID", "Name");

            // Categories Data
            ViewBag.Categories = new SelectList(await _eLearningApiClient.GetCategoryList(), "Id", "Name");

            // Tags Data
            ViewBag.TagIds = new SelectList(await _eLearningApiClient.GetTagList(), "Id", "Name");

            var createCourse = new CreateCourseVm();
            return View(createCourse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCourseVm createCourse)
        {
            try
            {
                // Level Data
                var levels = from CourseLevel cl in Enum.GetValues(typeof(CourseLevel))
                             select new { ID = (int)cl, Name = cl.ToString() };
                ViewBag.Level = new SelectList(levels, "ID", "Name", (int)createCourse.Level);

                // Categories Data
                ViewBag.Categories = new SelectList(await _eLearningApiClient.GetCategoryList(), "Id", "Name", createCourse.CategoryId);

                // Tags Data
                ViewBag.TagIds = new SelectList(await _eLearningApiClient.GetTagList(), "Id", "Name", createCourse!.TagIds.ToList());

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
                    return View(createCourse);
                }

                var createCourseDto = _mapper.Map<CreateCourseDto>(createCourse);

                CourseDto courseDataResponse = await _eLearningApiClient.CreateCourseAsync(createCourseDto);
                NotifySuccess("Create Course Successfully!");
                return RedirectToAction("Index");

            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(createCourse);
            }

        }

        [Route("{area}/{controller}/{slug}/Edit")]
        public async Task<IActionResult> Edit(string slug)
        {
            CourseDetailDto courseDetailDto = await _eLearningApiClient.GetCourseDetails(slug);
            var updateCourseVm = _mapper.Map<UpdateCourseVm>(courseDetailDto);

            // Level Data
            var levels = from CourseLevel cl in Enum.GetValues(typeof(CourseLevel))
                         select new { ID = (int)cl, Name = cl.ToString() };
            ViewBag.Level = new SelectList(levels, "ID", "Name", (int)courseDetailDto.Level);

            // Categories Data
            ViewBag.Categories = new SelectList(await _eLearningApiClient.GetCategoryList(), "Id", "Name", courseDetailDto.CategoryId);

            // Tags Data
            updateCourseVm!.TagIds = courseDetailDto?.Tags.Select(t => t.Id).ToHashSet() ?? new HashSet<Guid>();
            ViewBag.TagIds = new SelectList(await _eLearningApiClient.GetTagList(), "Id", "Name", updateCourseVm!.TagIds.ToList());

            // Course Section Partial
            var courseDetailVm = _mapper.Map<CourseDetailVm>(courseDetailDto);
            //courseDetailVm.Sections = CourseService.GetOrderedSectionsOldestToNewest(courseDetailVm.Sections);
            updateCourseVm.JsonCourseDetailVm = JsonConvert.SerializeObject(courseDetailVm);
            updateCourseVm.OriginalTitle = updateCourseVm.Title;
            return View(updateCourseVm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("{area}/{controller}/{slug}/Edit")]
        public async Task<IActionResult> Edit(string slug, UpdateCourseVm updatedCourse)
        {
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
                return View(updatedCourse);
            }
            try
            {
                // Level Data
                var levels = from CourseLevel cl in Enum.GetValues(typeof(CourseLevel))
                             select new { ID = (int)cl, Name = cl.ToString() };
                ViewBag.Level = new SelectList(levels, "ID", "Name", (int)updatedCourse.Level);

                // Categories Data
                ViewBag.Categories = new SelectList(await _eLearningApiClient.GetCategoryList(), "Id", "Name", updatedCourse.CategoryId);

                // Tags Data
                ViewBag.TagIds = new SelectList(await _eLearningApiClient.GetTagList(), "Id", "Name", updatedCourse.TagIds!.ToList());

                // Update Course
                var updateCourseDto = _mapper.Map<UpdateCourseDto>(updatedCourse);
                CourseDto courseDataResponse = await _eLearningApiClient.UpdateCourseAsync(updatedCourse.Id, updateCourseDto);
                NotifySuccess("Update Course Successfully!");
                return RedirectToAction("Index");
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return View(updatedCourse);
            }
        }

        public async Task<IActionResult> Delete(Guid courseId)
        {
            try
            {
                await _eLearningApiClient.DeleteCourseAsync(courseId);
                NotifySuccess("Delete Course Successfully!");
                return RedirectToAction("Index", "Course");
            }
            catch (Exception exception)
            {
                NotifyError(exception.Message);
                return RedirectToAction("Index", "Course");
            }
        }
    }
}
