using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.DTOs;
using WebApp.DTOs.Course;
using WebApp.DTOs.UserQuiz;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Course;
using WebApp.ViewModels.UserQuiz;

namespace WebApp.Controllers
{
    public class CoursesController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public CoursesController(IELearningApiClient eLearningApiClient, IMapper _mapper)
            : base(_mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        public async Task<IActionResult> Index([FromQuery] CourseListQueryDto query)
        {
            var response = await _eLearningApiClient.GetCourseList(query);
            var viewModel = _mapper.Map<PagedResult<CourseVm>>(response);
            return View(viewModel);
        }

        public async Task<IActionResult> Details(string slug)
        {
            CourseDetailDto dto = await _eLearningApiClient.GetCourseDetails(slug);
            var viewModel = _mapper.Map<CourseDetailVm>(dto);
            //viewModel.Sections = CourseService.GetOrderedSectionsOldestToNewest(viewModel.Sections);
            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(string slug, Guid id)
        {
            try
            {
                await _eLearningApiClient.EnrollCourse(id);
                NotifySuccess("Enrolled successfully.");
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception.Message);
            }

            return RedirectToAction(nameof(Details), new { slug });
        }

        [Authorize]
        public async Task<IActionResult> Learn(string slug)
        {
            CourseDetailDto dto = await _eLearningApiClient.GetCourseDetails(slug);
            var viewModel = _mapper.Map<CourseDetailVm>(dto);
            if (!viewModel.IsEnrolled)
            {
                NotifyError("Course not found or you are not enrolled in this course.");
                return RedirectToAction(nameof(Details), new { slug });
            }
            //viewModel.Sections = CourseService.GetOrderedSectionsOldestToNewest(viewModel.Sections);
            return View(viewModel);
        }

        public IActionResult HandleCourseLearnLesson(Guid lessonId)
        {
            return ViewComponent("CourseLearnLesson", new { lessonId });
        }

        public IActionResult HandleCourseLearnQuiz(Guid quizId)
        {
            return ViewComponent("CourseLearnQuiz", new { quizId });
        }

        public IActionResult HandleCourseLearnQuizTaking(Guid quizId, Guid userQuizId, string timeLimitMinute)
        {
            return ViewComponent(
                "CourseLearnQuizTaking",
                new QuizTakingVm
                {
                    QuizId = quizId,
                    UserQuizId = userQuizId,
                    TimeLimitMinute = int.Parse(timeLimitMinute),
                }
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitQuiz(UserQuizSubmissionVm quizSubmitVm)
        {
            var userQuizSubmissionDto = _mapper.Map<UserQuizSubmissionDto>(quizSubmitVm);
            var response = await _eLearningApiClient.SubmitQuiz(userQuizSubmissionDto);

            return Ok(response);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StartQuiz(CreateUserQuizDto userQuizStartDto)
        {
            try
            {
                var quiz = await _eLearningApiClient.StartTakingQuiz(userQuizStartDto);
                return Ok(quiz);
            }
            catch (HttpRequestException ex)
            {
                return BadRequest(
                    new { success = false, message = $"Some error happend in complete lesson course api! {ex.Message}" }
                );
            }
        }

        public IActionResult HandleCourseLearnQuizTakingSubmit(Guid userQuizId)
        {
            return ViewComponent("CourseLearnQuizTakingFinalResult", new { UserQuizId = userQuizId });
        }

        public async Task<IActionResult> OnGetDownloadFile(string fileUrl)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteLesson(Guid lessonId)
        {
            try
            {
                int learningProgress = await _eLearningApiClient.UserCompleteLesson(lessonId);
                return Ok(
                    new
                    {
                        success = true,
                        message = $"Complete Lesson successfully!",
                        lessonId,
                        learningProgress,
                    }
                );
            }
            catch (ApiBadRequestException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                return BadRequest(
                    new { success = false, message = $"Some error happend in complete lesson course api! {ex.Message}" }
                );
            }
        }

        public IActionResult HandleCourseLearnQuizTakingFinalResult(Guid userQuizId)
        {
            return ViewComponent("CourseLearnQuizTakingFinalResult", new { userQuizId = userQuizId });
        }

        public IActionResult HandleCourseLearnQuizAnswerResult(Guid userQuizId)
        {
            return ViewComponent("CourseLearnQuizAnswerResult", new { userQuizId = userQuizId });
        }

        [HttpGet]
        public async Task<IActionResult> GetCourseListPartial([FromQuery] CourseListQueryDto query)
        {
            var response = await _eLearningApiClient.GetCourseList(query);
            var viewModel = _mapper.Map<PagedResult<CourseVm>>(response);
            return PartialView("Partials/Grids/_CourseListPartial", viewModel);
        }
    }
}
