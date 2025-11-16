using WebApp.Interfaces;
using WebApp.ViewModels.Course;

namespace WebApp.Services
{
    public static class CourseService
    {
        public static List<CourseSectionVm> GetOrderedSectionsNewestToOldest(IEnumerable<CourseSectionVm> sections)
        {
            var sectionMap = sections.ToDictionary(s => s.Id, s => s);
            var newest = sections.FirstOrDefault(s => s.NextId == null);
            var result = new List<CourseSectionVm>();
            var current = newest;

            while (current != null)
            {
                result.Add(current);
                current = current.PreviousId != null && sectionMap.TryGetValue(current.PreviousId.Value, out var prev)
                    ? prev
                    : null;
            }

            return result;
        }

        public static List<CourseSectionVm> GetOrderedSectionsOldestToNewest(IEnumerable<CourseSectionVm> sections)
        {
            var sectionMap = sections.ToDictionary(s => s.Id, s => s);
            var oldest = sections.FirstOrDefault(s => s.PreviousId == null);
            var result = new List<CourseSectionVm>();
            var current = oldest;

            while (current != null)
            {
                current.Lessons = OrderLessonsOldestToNewest(current.Lessons);
                result.Add(current);
                current = current.NextId != null && sectionMap.TryGetValue(current.NextId.Value, out var next)
                    ? next
                    : null;
            }
            return result;
        }

        public static List<T> OrderLessonsOldestToNewest<T>(IEnumerable<T> lessons) where T : ILinkableLesson
        {
            var lessonMap = lessons.ToDictionary(l => l.Id);
            var oldest = lessons.FirstOrDefault(l => l.PreviousId == null);
            var result = new List<T>();
            var current = oldest;

            while (current != null)
            {
                result.Add(current);
                current = current.NextId != null && lessonMap.TryGetValue(current.NextId.Value, out var next)
                    ? next
                    : default;
            }

            return result;
        }

        public static string? SanitizeYouTubeEmbedUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            try
            {
                var uri = new Uri(url);

                if (uri.Host.Contains("youtube.com"))
                {
                    // watch?v=VIDEO_ID
                    if (uri.AbsolutePath == "/watch")
                    {
                        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                        var videoId = query.Get("v");
                        return videoId != null ? $"https://www.youtube.com/embed/{videoId}" : null;
                    }

                    // /embed/VIDEO_ID
                    if (uri.AbsolutePath.StartsWith("/embed/"))
                    {
                        return url;
                    }

                    // /shorts/VIDEO_ID
                    if (uri.AbsolutePath.StartsWith("/shorts/"))
                    {
                        var videoId = uri.AbsolutePath.Split("/").Last();
                        return $"https://www.youtube.com/embed/{videoId}";
                    }
                }

                // youtu.be/VIDEO_ID
                if (uri.Host == "youtu.be")
                {
                    var videoId = uri.AbsolutePath.Trim('/');
                    return $"https://www.youtube.com/embed/{videoId}";
                }
            }
            catch
            {
                return null;
            }

            return null;
        }

    }
}
