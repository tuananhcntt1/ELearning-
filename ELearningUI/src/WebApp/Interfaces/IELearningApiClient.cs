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

namespace WebApp.Interfaces
{
    public interface IELearningApiClient
    {
        #region Dashboard
        Task<DashboardDto> GetDashboard();
        #endregion
        
        #region Auth

        Task<Guid> RegisterUser(RegisterDto userInput);

        Task ChangePassword(ChangePasswordDto inputDto);

        #endregion

        #region Category
        Task<List<CategoryDto>> GetCategoryList();
        Task<CategoryDto> GetCategoryById(Guid categoryId);
        Task<CategoryDto> GetCategoryBySlug(string slug);
        Task<PagedResult<CategoryAdminDto>> GetCategoryAdminList(CategorySearchDto query);
        Task<CategoryAdminDto> GetCategoryAdminById(Guid categoryId);
        Task<Guid> CreateCategory(CreateCategoryDto model);
        Task UpdateCategory(Guid id, UpdateCategoryDto model);
        Task DeleteCategory(Guid id);

        #endregion

        #region Tag

        Task<List<TagDto>> GetTagList();
        Task<TagDto> GetTagByIdAsync(Guid id);
        Task<Guid> CreateTagAsync(CreateTagDto model);
        Task UpdateTagAsync(Guid id, UpdateTagDto model);
        Task<bool> DeleteTagAsync(Guid id);
        #endregion

        #region Course

        Task<PagedResult<CourseDto>> GetCourseList(CourseListQueryDto query);

        Task<CourseDetailDto> GetCourseDetails(string slug);

        Task<CourseDetailDto> GetCourseDetails(Guid id);

        Task EnrollCourse(Guid id);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourse);
        Task<CourseDto> UpdateCourseAsync(Guid courseId, UpdateCourseDto updatedCourse);
        Task DeleteCourseAsync(Guid courseId);
        #endregion

        #region Section

        Task<SectionDto> GetSectionByIdAsync(Guid sectionId);

        Task CreateSectionAsync(CreateSectionDto createSection);

        Task UpdateSectionAsync(Guid sectionId, UpdateSectionDto updateSection);

        Task DeleteSectionAsync(Guid sectionId);

        #endregion

        #region Lesson

        Task<LessonDto> GetLessonById(Guid lessonId);

        Task<int> UserCompleteLesson(Guid lessonId);

        Task<LessonDto> CreateLessonAsync(CreateLessonDto createLessonDto);

        Task<LessonDto> UpdateLessonAsync(Guid lessonId, UpdateLessonDto updateLessonDto);

        Task DeleteLessonAsync(Guid lessonId);

        #endregion

        #region LessonMaterial
        Task<LessonMaterialDto> CreateLessonMaterialAsync(CreateLessonMaterialDto createLessonMaterialDto);

        Task DeleteLessonMaterialAsync(Guid lessonMaterialId);

        #endregion

        #region Quiz
        Task<QuizDto> GetQuiz(Guid quizId);
        Task<QuizDto> CreateQuiz(CreateQuizWithDetailsDto inputDto);
        Task DeleteQuiz(Guid quizId);
        Task<QuizDto> UpdateQuiz(Guid quizId, UpdateQuizWithDetailsDto inputDto);
        #endregion

        #region UserQuiz

        Task<UserQuizResultDto> GetUserQuizResult(Guid userQuizId);

        Task<UserQuizStartDto> StartTakingQuiz(CreateUserQuizDto quizId);

        Task<UserQuizResultDto> SubmitQuiz(UserQuizSubmissionDto inputDto);

        Task<List<UserQuizDto>> GetLatestUserQuiz(Guid quizId);
        #endregion

        #region My profile

        Task<UserDto> GetMyProfile();

        Task<List<CourseProgressDto>> GetMyIncompleteCourses();

        Task<List<CourseProgressDto>> GetMyCompletedCourses();

        Task UpdateMyProfile(UpdateProfileDto inputDto);

        Task SubmitContact(ContactDto contact);

        #endregion

        #region AdminUser

        Task<UserDto> GetUserById(Guid id);

        Task<List<UserDto>> GetUserList();

        Task<UserDto> CreateUser(CreateUserDto createUserDto);

        Task<UserDto> UpdateUser(Guid id, UpdateUserForAdminDto updateUserDto);

        Task DeleteUser(Guid id);

        #endregion
    }
}
