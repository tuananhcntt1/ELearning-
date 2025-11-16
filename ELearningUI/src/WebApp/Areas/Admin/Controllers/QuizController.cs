using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApp.Controllers;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.Section;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;
using WebApp.ViewModels.Quiz;
using WebApp.ViewModels.QuizQuestion;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuizController : CustomController
    {
        private readonly IELearningApiClient _eLearningApiClient;

        public QuizController(IMapper mapper, IELearningApiClient eLearningApiClient)
            : base(mapper)
        {
            _eLearningApiClient = eLearningApiClient;
        }

        [Route("{area}/{controller}/Create")]
        public async Task<IActionResult> Create(Guid sectionId, string courseSlug)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;
            if (TempData["QuizModel"] is string raw && !string.IsNullOrWhiteSpace(raw))
            {
                var model = JsonConvert.DeserializeObject<CreateQuizWithDetailsVm>(raw);
                return View(model);
            }
            return View(new CreateQuizWithDetailsVm { SectionId = sectionId, CourseSlug = courseSlug });
        }

        [HttpPost]
        [Route("{area}/{controller}/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQuizWithDetailsVm model)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(model.SectionId);
            ViewBag.sectionTitle = sectionDto.Name;
            try
            {
                foreach (var question in model.QuizQuestions)
                {
                    for (int i = 0; i < question.QuizAnswers.Count; i++)
                    {
                        question.QuizAnswers[i].IsCorrect = (i == question.CorrectAnswerIndex);
                    }
                }
                var dto = _mapper.Map<CreateQuizWithDetailsDto>(model);

                var result = await _eLearningApiClient.CreateQuiz(dto);
                NotifySuccess("Quiz created successfully.");
                return RedirectToEditSection(model.SectionId, model.CourseSlug!);
            }
            catch (ApiBadRequestException exception)
            {
                string errorMessage;
                if (exception.Errors != null && exception.Errors.Any())
                {
                    errorMessage = string.Join("\n ", exception.Errors.SelectMany(e => e.Value));
                }
                else
                {
                    errorMessage = exception.Message;
                }
                NotifyError(errorMessage);
                TempData["QuizModel"] = JsonConvert.SerializeObject(model);
                return RedirectToAction(
                    "Create",
                    "Quiz",
                    new
                    {
                        area = "Admin",
                        sectionId = model.SectionId,
                        courseSlug = model.CourseSlug,
                    }
                );
            }
        }

        [Route("{area}/{controller}/Edit")]
        public async Task<IActionResult> Edit(Guid quizId, Guid sectionId, string courseSlug)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(sectionId);
            ViewBag.sectionTitle = sectionDto.Name;
            try
            {
                var quiz = await _eLearningApiClient.GetQuiz(quizId);

                var model = _mapper.Map<QuizEditVm>(quiz);
                //map correct answer index from answers
                foreach (var question in model.QuizQuestions)
                {
                    question.CorrectAnswerIndex = question.QuizAnswers.FindIndex(a => a.IsCorrect);
                }
                model.CourseSlug = courseSlug;
                return View(model);
            }
            catch (ApiNotFoundException)
            {
                NotifyError("Quiz not found.");
                return RedirectToEditSection(sectionId, courseSlug);
            }
        }

        [HttpPost]
        [Route("{area}/{controller}/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(QuizEditVm model)
        {
            SectionDto sectionDto = await _eLearningApiClient.GetSectionByIdAsync(model.SectionId);
            ViewBag.sectionTitle = sectionDto.Name;
            try
            {
                // Set IsCorrect based on CorrectAnswerIndex
                foreach (var question in model.QuizQuestions)
                {
                    for (int i = 0; i < question.QuizAnswers.Count; i++)
                    {
                        question.QuizAnswers[i].IsCorrect = (i == question.CorrectAnswerIndex);
                    }
                }

                var dto = _mapper.Map<UpdateQuizWithDetailsDto>(model);
                await _eLearningApiClient.UpdateQuiz(model.Id, dto);

                NotifySuccess("Quiz updated successfully.");
                return RedirectToEditSection(model.SectionId, model.CourseSlug);
            }
            catch (ApiBadRequestException exception)
            {
                string errorMessage =
                    exception.Errors != null && exception.Errors.Any()
                        ? string.Join("\n ", exception.Errors.SelectMany(e => e.Value))
                        : exception.Message;
                NotifyError(errorMessage);
                return RedirectToEditSection(model.SectionId, model.CourseSlug);
            }
            catch (Exception)
            {
                NotifyError("An unexpected error occurred while updating the quiz.");
                return RedirectToEditSection(model.SectionId, model.CourseSlug);
            }
        }

        [HttpGet]
        [Route("{area}/{controller}/Delete")]
        public async Task<IActionResult> Delete(Guid quizId, Guid sectionId, string courseSlug)
        {
            try
            {
                await _eLearningApiClient.DeleteQuiz(quizId);
                NotifySuccess("Quiz deleted successfully.");
                return RedirectToEditSection(sectionId, courseSlug);
            }
            catch (ApiBadRequestException exception)
            {
                NotifyError(exception.Message);
                return RedirectToEditSection(sectionId, courseSlug);
            }
        }

        private IActionResult RedirectToEditSection(Guid sectionId, string courseSlug)
        {
            return RedirectToAction(
                "Edit",
                "Section",
                new
                {
                    area = "Admin",
                    sectionId,
                    courseSlug,
                }
            );
        }
    }
}
