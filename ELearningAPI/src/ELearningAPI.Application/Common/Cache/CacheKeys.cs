using ELearningAPI.Application.DTOs;
using ELearningAPI.Application.DTOs.Category;
using ELearningAPI.Application.DTOs.Course;
using ELearningAPI.Application.DTOs.Tag;
using ELearningAPI.Domain.Enums;

namespace ELearningAPI.Application.Common.Cache
{
    public static class CacheKeys
    {
        #region Category

        public const string AllCategories = "category:all";
        public static string CategoryPaged(CategorySearchDto query) => $"category:paged:{CacheHelper.ToQueryCacheKey(query)}";
        public static string CategoryById(Guid id) => $"category:detail:{id}";
        public static string CategoryBySlug(string slug) => $"category:slug:{slug}";

        #endregion


        #region Tag

        public const string AllTags = "tag:all";
        public static string TagPaged(TagSearchDto query) => $"tag:paged:{CacheHelper.ToQueryCacheKey(query)}";
        public static string TagById(Guid id) => $"tag:detail:{id}";
        public static string TagBySlug(string slug) => $"tag:slug:{slug}";

        #endregion


        #region Course

        public const string AllCourses = "course:all";
        public static string CoursePaged(CourseSearchDto query) => $"course:paged:{CacheHelper.ToQueryCacheKey(query)}";
        public static string CourseById(Guid id) => $"course:detail:{id}";
        public static string CourseBySlug(string slug) => $"course:slug:{slug}";
        
        #endregion
    }
}