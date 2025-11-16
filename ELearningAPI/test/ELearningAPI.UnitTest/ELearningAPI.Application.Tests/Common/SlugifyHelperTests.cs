using ELearningAPI.Application.Common;
using System.Text.RegularExpressions;
using Xunit;

namespace ELearningAPI.UnitTest.ELearningAPI.Application.Tests.Common;

public class SlugifyHelperTests
{
    [Theory]
    [InlineData("Hello World", "hello-world")]
    [InlineData("Tiếng Việt Đẹp", "tieng-viet-dep")]
    [InlineData("C# & .NET Core!", "c-net-core")]
    [InlineData("123 Number 456", "123-number-456")]
    [InlineData("Đồng hồ Đẹp", "dong-ho-dep")]
    public void GenerateSlug_ValidInput_ReturnsExpectedPrefix(string input, string expectedPrefix)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal(expectedPrefix, prefix);
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("Tiếng Việt Đẹp")]
    public void GenerateSlug_AppendsGuidSuffix(string input)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var match = Regex.Match(slug, @"^.+-[a-f0-9]{8}$");
        Assert.True(match.Success, $"Slug '{slug}' does not end with an 8-char GUID segment.");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    \t\r\n  ")]
    public void GenerateSlug_NullOrWhitespace_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(() => SlugifyHelper.GenerateSlug(input));
    }

    [Theory]
    [InlineData("!!!@@@###")]
    [InlineData("///:::***")]
    public void GenerateSlug_OnlySpecialCharacters_FallbacksToNA(string input)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var expectedPrefix = "n-a";
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal(expectedPrefix, prefix);
    }

    [Fact]
    public void GenerateSlug_ReplacesVietnameseCharacters()
    {
        var input = "Đường đến Đà Lạt";
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal("duong-den-da-lat", prefix);
    }

    [Fact]
    public void GenerateSlug_ComplexInput_IsNormalizedCorrectly()
    {
        var input = "   Đầm Sen 2024 - Lễ Hội!!!   ";
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal("dam-sen-2024-le-hoi", prefix);
    }

    [Theory]
    [InlineData("-hello-", "hello")]
    [InlineData("--hello--", "hello")]
    [InlineData("hello-", "hello")]
    [InlineData("-hello", "hello")]
    public void GenerateSlug_TrimsLeadingTrailingHyphens(string input, string expectedPrefix)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal(expectedPrefix, prefix);
    }

    [Theory]
    [InlineData("hello--world", "hello-world")]
    [InlineData("a---b---c", "a-b-c")]
    public void GenerateSlug_ReplacesMultipleHyphens(string input, string expectedPrefix)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal(expectedPrefix, prefix);
    }

    [Fact]
    public void GenerateSlug_SameInput_DifferentSlugs()
    {
        var input = "test";
        var slug1 = SlugifyHelper.GenerateSlug(input);
        var slug2 = SlugifyHelper.GenerateSlug(input);
        Assert.NotEqual(slug1, slug2);
    }

    [Theory]
    [InlineData("résumé", "resume")]
    [InlineData("naïve", "naive")]
    public void GenerateSlug_AccentedCharacters(string input, string expectedPrefix)
    {
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.Equal(expectedPrefix, prefix);
    }

    [Fact]
    public void GenerateSlug_NoInvalidCharacters()
    {
        var input = "Hello, World! 123 😊";
        var slug = SlugifyHelper.GenerateSlug(input);
        var prefix = slug[..slug.LastIndexOf('-')];
        Assert.True(Regex.IsMatch(prefix, @"^[a-z0-9-]+$"), $"Slug prefix '{prefix}' contains invalid characters.");
    }
}