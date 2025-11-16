using WebApp.Services;
using WebApp.ViewModels.Course;

namespace ELearningUI.UnitTest.Services
{
    public class CourseServiceTests
    {
        [Fact]
        public void GetOrderedSectionsNewestToOldest_ReturnsCorrectOrder()
        {
            var s1 = new CourseSectionVm { Id = Guid.NewGuid(), Name = "S1" };
            var s2 = new CourseSectionVm { Id = Guid.NewGuid(), Name = "S2" };
            var s3 = new CourseSectionVm { Id = Guid.NewGuid(), Name = "S3" };

            s1.PreviousId = s2.Id;
            s2.PreviousId = s3.Id;
            s2.NextId = s1.Id;
            s3.NextId = s2.Id;

            var input = new List<CourseSectionVm> { s1, s2, s3 };

            var result = CourseService.GetOrderedSectionsNewestToOldest(input);

            Assert.Equal(new[] { "S1", "S2", "S3" }, result.Select(s => s.Name));
        }

        [Fact]
        public void GetOrderedSectionsOldestToNewest_ReturnsCorrectOrderAndOrdersLessons()
        {
            var l1 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L1" };
            var l2 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L2", PreviousId = l1.Id };
            l1.NextId = l2.Id;

            var s1 = new CourseSectionVm
            {
                Id = Guid.NewGuid(),
                Name = "S1",
                Lessons = new List<CourseSectionLessonVm> { l2, l1 }
            };

            var s2 = new CourseSectionVm { Id = Guid.NewGuid(), Name = "S2", PreviousId = s1.Id };
            s1.NextId = s2.Id;

            var input = new List<CourseSectionVm> { s2, s1 };

            var result = CourseService.GetOrderedSectionsOldestToNewest(input);

            Assert.Equal(new[] { "S1", "S2" }, result.Select(s => s.Name));
            Assert.Equal(new[] { "L1", "L2" }, result[0].Lessons.Select(l => l.Title));
        }

        [Fact]
        public void OrderLessonsOldestToNewest_ReturnsCorrectOrder()
        {
            var l1 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L1" };
            var l2 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L2", PreviousId = l1.Id };
            var l3 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L3", PreviousId = l2.Id };

            l1.NextId = l2.Id;
            l2.NextId = l3.Id;

            var input = new List<CourseSectionLessonVm> { l3, l1, l2 };

            var result = CourseService.OrderLessonsOldestToNewest(input);

            Assert.Equal(new[] { "L1", "L2", "L3" }, result.Select(l => l.Title));
        }

        [Fact]
        public void GetOrderedSectionsNewestToOldest_WithEmptyList_ReturnsEmpty()
        {
            var result = CourseService.GetOrderedSectionsNewestToOldest([]);
            Assert.Empty(result);
        }

        [Fact]
        public void GetOrderedSectionsOldestToNewest_WithEmptyList_ReturnsEmpty()
        {
            var result = CourseService.GetOrderedSectionsOldestToNewest([]);
            Assert.Empty(result);
        }

        [Fact]
        public void OrderLessonsOldestToNewest_WithEmptyList_ReturnsEmpty()
        {
            var result = CourseService.OrderLessonsOldestToNewest<CourseSectionLessonVm>([]);
            Assert.Empty(result);
        }

        [Fact]
        public void OrderLessonsOldestToNewest_WithBrokenChain_StopsAtBreak()
        {
            var l1 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L1" };
            var l2 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L2", PreviousId = l1.Id };
            var l3 = new CourseSectionLessonVm { Id = Guid.NewGuid(), Title = "L3", PreviousId = l2.Id };

            l1.NextId = l2.Id;
            l2.NextId = Guid.NewGuid(); 

            var input = new List<CourseSectionLessonVm> { l1, l2, l3 };

            var result = CourseService.OrderLessonsOldestToNewest(input);

            // The walk stops at l2, because l2.NextId is not found in the map
            Assert.Equal(new[] { "L1", "L2" }, result.Select(l => l.Title));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("    ")]
        public void SanitizeYouTubeEmbedUrl_NullOrWhitespace_ReturnsNull(string input)
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl(input);
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_InvalidUrl_ReturnsNull()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("ht^tp://@@broken-url");
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_ValidWatchUrl_ReturnsEmbed()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://www.youtube.com/watch?v=dQw4w9WgXcQ");
            Assert.Equal("https://www.youtube.com/embed/dQw4w9WgXcQ", result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_ValidWatchUrl_MissingVParam_ReturnsNull()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://www.youtube.com/watch?list=xyz");
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_AlreadyEmbedUrl_ReturnsSame()
        {
            var url = "https://www.youtube.com/embed/dQw4w9WgXcQ";
            var result = CourseService.SanitizeYouTubeEmbedUrl(url);
            Assert.Equal(url, result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_ShortsUrl_ReturnsEmbed()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://www.youtube.com/shorts/abc123XYZ");
            Assert.Equal("https://www.youtube.com/embed/abc123XYZ", result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_ShortUrl_ReturnsEmbed()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://youtu.be/abc123XYZ");
            Assert.Equal("https://www.youtube.com/embed/abc123XYZ", result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_UnsupportedYoutubePath_ReturnsNull()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://www.youtube.com/user/channelname");
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_NonYoutubeUrl_ReturnsNull()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://vimeo.com/12345678");
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeYouTubeEmbedUrl_YouTubeHostSubdomain_ReturnsExpected()
        {
            var result = CourseService.SanitizeYouTubeEmbedUrl("https://m.youtube.com/watch?v=dQw4w9WgXcQ");
            Assert.Equal("https://www.youtube.com/embed/dQw4w9WgXcQ", result);
        }
    }
}
