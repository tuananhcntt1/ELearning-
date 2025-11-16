using WebApp.DTOs;
using WebApp.DTOs.Auth;
using WebApp.DTOs.Category;
using WebApp.DTOs.Contact;
using WebApp.DTOs.Course;
using WebApp.DTOs.Dashboard;
using WebApp.DTOs.Lesson;
using WebApp.DTOs.LessonMaterial;
using WebApp.DTOs.Quiz;
using WebApp.DTOs.Section;
using WebApp.DTOs.Tag;
using WebApp.DTOs.User;
using WebApp.DTOs.UserQuiz;
using WebApp.Interfaces;

namespace WebApp.ApiClients
{
    public class ELearningApiClient : BaseApiClient, IELearningApiClient
    {
        public ELearningApiClient(HttpClient httpClient, IConfiguration config)
            : base(httpClient, config) { }



        #region Auth

        public async Task<Guid> RegisterUser(RegisterDto userInput)
        {
            return await PostAsync<RegisterDto, Guid>("auth/register", userInput);
        }

        public async Task ChangePassword(ChangePasswordDto inputDto)
        {
            await PostWithNoResultDataAsync("auth/password/change", inputDto);
        }

        #endregion

        #region Category

        public async Task<List<CategoryDto>> GetCategoryList()
        {
            return await GetAsync<List<CategoryDto>>("Categories");
        }
        public async Task<CategoryDto> GetCategoryById(Guid categoryId)
        {
            return await GetAsync<CategoryDto>($"Categories/{categoryId}");
        }

        public async Task<CategoryDto> GetCategoryBySlug(string slug)
        {
            return await GetAsync<CategoryDto>($"Categories/slug/{slug}");
        }
        public async Task<PagedResult<CategoryAdminDto>> GetCategoryAdminList(CategorySearchDto query)
        {
            var queryParams = query
                .GetType()
                .GetProperties()
                .Where(p => p.GetValue(query) != null)
                .ToDictionary(p => p.Name, p => p.GetValue(query)?.ToString());

            return await GetAsync<PagedResult<CategoryAdminDto>>("admin/Categories", queryParams);
        }
        public async Task<CategoryAdminDto> GetCategoryAdminById(Guid categoryId)
        {
            return await GetAsync<CategoryAdminDto>($"admin/Categories/{categoryId}");
        }
        public async Task<Guid> CreateCategory(CreateCategoryDto model)
        {
            return await PostAsync<CreateCategoryDto, Guid>("admin/Categories", model);
        }

        public async Task UpdateCategory(Guid id, UpdateCategoryDto model)
        {
            await PutWithNoResultDataAsync($"admin/Categories/{id}", model);
        }

        public async Task DeleteCategory(Guid id)
        {
            await DeleteAsync($"admin/Categories/{id}");
        }

        #endregion

        #region Tag

        public async Task<List<TagDto>> GetTagList()
        {
            return await GetAsync<List<TagDto>>("Tags");
        }

        #endregion

        #region Course

        public async Task<PagedResult<CourseDto>> GetCourseList(CourseListQueryDto query)
        {
            var queryParams = query
                .GetType()
                .GetProperties()
                .Where(p => p.GetValue(query) != null)
                .ToDictionary(p => p.Name, p => p.GetValue(query)?.ToString());

            return await GetAsync<PagedResult<CourseDto>>("Course", queryParams);
        }

        public async Task<CourseDetailDto> GetCourseDetails(string slug)
        {
            return await GetAsync<CourseDetailDto>($"Course/slug/{slug}");
        }

        public async Task<CourseDetailDto> GetCourseDetails(Guid id)
        {
            return await GetAsync<CourseDetailDto>($"Course/{id}");
        }

        public async Task EnrollCourse(Guid id)
        {
            await PostWithNoResultDataAsync($"Course/{id}/enroll", new { });
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourse)
        {
            return await PostAsync<CreateCourseDto, CourseDto>($"Course", createCourse);
        }

        public async Task<CourseDto> UpdateCourseAsync(Guid courseId, UpdateCourseDto updatedCourse)
        {
            return await PutAsync<UpdateCourseDto, CourseDto>($"Course/{courseId}", updatedCourse);
        }

        public async Task DeleteCourseAsync(Guid courseId)
        {
            await DeleteAsync($"Course/{courseId}");
        }
        #endregion

        #region Section

        public async Task<SectionDto> GetSectionByIdAsync(Guid sectionId)
        {
            return await GetAsync<SectionDto>($"Section/{sectionId}");
        }

        public async Task CreateSectionAsync(CreateSectionDto createSection)
        {
            await PostWithNoResultDataAsync($"Section", createSection);
        }

        public async Task UpdateSectionAsync(Guid sectionId, UpdateSectionDto updateSection)
        {
            await PutWithNoResultDataAsync($"Section/{sectionId}", updateSection);
        }

        public async Task DeleteSectionAsync(Guid sectionId)
        {
            await DeleteAsync($"Section/{sectionId}");
        }
        #endregion

        #region Lesson

        public async Task<LessonDto> GetLessonById(Guid lessonId)
        {
            return await GetAsync<LessonDto>($"Lesson/id/{lessonId}");
        }

        public async Task<int> UserCompleteLesson(Guid lessonId)
        {
            return await PostAsync<object, int>($"Lesson/{lessonId}/complete", new { });
        }

        public async Task<LessonDto> CreateLessonAsync(CreateLessonDto createLessonDto)
        {
            return await PostAsync<CreateLessonDto, LessonDto>("Lesson", createLessonDto);
        }

        public async Task<LessonDto> UpdateLessonAsync(Guid lessonId, UpdateLessonDto updateLessonDto)
        {
            return await PutAsync<UpdateLessonDto, LessonDto>($"Lesson/update/{lessonId}", updateLessonDto);
        }

        public async Task DeleteLessonAsync(Guid lessonId)
        {
            await DeleteAsync($"Lesson/delete/{lessonId}");
        }

        public async Task<TagDto> GetTagByIdAsync(Guid id)
        {
            return await GetAsync<TagDto>($"Tags/{id}");
        }

        public async Task<Guid> CreateTagAsync(CreateTagDto model)
        {
            return await PostAsync<CreateTagDto, Guid>("admin/Tags", model);
        }

        public async Task UpdateTagAsync(Guid id, UpdateTagDto model)
        {
            await PutWithNoResultDataAsync<UpdateTagDto>($"admin/Tags/{id}", model);
        }

        public async Task<bool> DeleteTagAsync(Guid id)
        {
            try
            {
                await DeleteAsync($"admin/Tags/{id}");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region Quiz
        public async Task<QuizDto> GetQuiz(Guid quizId)
        {
            return await GetAsync<QuizDto>($"Quiz/{quizId}");
        }

        public async Task<QuizDto> CreateQuiz(CreateQuizWithDetailsDto inputDto)
        {
            return await PostAsync<CreateQuizWithDetailsDto, QuizDto>("Quiz", inputDto);
        }

        public async Task DeleteQuiz(Guid quizId)
        {
            await DeleteAsync($"Quiz/{quizId}");
        }

        public Task<QuizDto> UpdateQuiz(Guid quizId, UpdateQuizWithDetailsDto inputDto)
        {
            return PutAsync<UpdateQuizWithDetailsDto, QuizDto>($"Quiz/{quizId}", inputDto);
        }
        #endregion

        #region UserQuiz

        public async Task<UserQuizResultDto> GetUserQuizResult(Guid userQuizId)
        {
            return await GetAsync<UserQuizResultDto>($"UserQuiz/{userQuizId}");
        }

        public Task<UserQuizStartDto> StartTakingQuiz(CreateUserQuizDto createUserQuizDto)
        {
            return PostAsync<CreateUserQuizDto, UserQuizStartDto>($"UserQuiz/start", createUserQuizDto);
        }

        public Task<UserQuizResultDto> SubmitQuiz(UserQuizSubmissionDto inputDto)
        {
            return PostAsync<UserQuizSubmissionDto, UserQuizResultDto>($"UserQuiz/submit", inputDto);
        }

        public Task<List<UserQuizDto>> GetLatestUserQuiz(Guid quizId)
        {
            return GetAsync<List<UserQuizDto>>($"UserQuiz/?quizId={quizId}&latestAttempt=true");
        }

        #endregion

        #region LessonMaterial

        public async Task<LessonMaterialDto> CreateLessonMaterialAsync(CreateLessonMaterialDto createLessonMaterialDto)
        {
            return await PostMultipartAsync<CreateLessonMaterialDto, LessonMaterialDto>(
                "lesson-materials",
                createLessonMaterialDto
            );
        }

        public async Task DeleteLessonMaterialAsync(Guid lessonMaterialId)
        {
            await DeleteAsync($"lesson-materials/{lessonMaterialId}");
        }

        #endregion

        #region My profile
        public async Task<UserDto> GetMyProfile()
        {
            return await GetAsync<UserDto>("user/me");
        }

        public async Task<List<CourseProgressDto>> GetMyIncompleteCourses()
        {
            return await GetAsync<List<CourseProgressDto>>("user/me/learning-progress?status=incompleted");
        }

        public async Task<List<CourseProgressDto>> GetMyCompletedCourses()
        {
            return await GetAsync<List<CourseProgressDto>>("user/me/learning-progress?status=completed");
        }

        public async Task UpdateMyProfile(UpdateProfileDto inputDto)
        {
            await PutWithNoResultDataAsync("user/me", inputDto);
        }

        public async Task SubmitContact(ContactDto contact)
        {
            await PostWithNoResultDataAsync($"user/contact", contact);
        }

        #endregion

        #region Admin

        public async Task<DashboardDto> GetDashboard()
        {
            return await GetAsync<DashboardDto>("admin/dashboards");
        }

        public async Task<UserDto> GetUserById(Guid id)
        {
            return await GetAsync<UserDto>($"admin/user/{id}");
        }

        public async Task<List<UserDto>> GetUserList()
        {
            return await GetAsync<List<UserDto>>("admin/user");
        }

        public async Task<UserDto> CreateUser(CreateUserDto createUserDto)
        {
            return await PostAsync<CreateUserDto, UserDto>("admin/user", createUserDto);
        }

        public async Task<UserDto> UpdateUser(Guid id, UpdateUserForAdminDto updateUserDto)
        {
            return await PutAsync<UpdateUserForAdminDto, UserDto>($"admin/user/{id}", updateUserDto);
        }

        public async Task DeleteUser(Guid id)
        {
            await DeleteAsync($"admin/user/{id}");
        }

        #endregion
    }
}
