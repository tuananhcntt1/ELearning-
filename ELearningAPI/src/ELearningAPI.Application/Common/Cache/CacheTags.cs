namespace ELearningAPI.Application.Common.Cache
{
    public static class CacheTags
    {
        public const string Tag = "tag";
        public const string Course = "course";
        public const string Category = "category";
        public const string Section = "section";
        public const string Lesson = "lesson";
        public const string Quiz = "quiz";
        public const string User = "user";


        /// <summary>
        /// Returns all defined cache tags.
        /// </summary>
        public static IReadOnlyList<string> All =>
        [
            Tag,
            Course,
            Category,
            Section,
            // Add newly defined constants here
        ];
    }
}
