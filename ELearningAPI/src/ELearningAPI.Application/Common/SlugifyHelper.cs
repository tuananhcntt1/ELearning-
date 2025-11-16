using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ELearningAPI.Application.Common
{
    public static class SlugifyHelper
    {
        private static readonly Regex WhiteSpaceRegex = new(@"\s+", RegexOptions.Compiled);
        private static readonly Regex InvalidCharsRegex = new(@"[^a-z0-9-]", RegexOptions.Compiled);
        private static readonly Regex DuplicateHyphensRegex = new(@"-{2,}", RegexOptions.Compiled);

        /// <summary>
        /// Generates a unique, URL-safe slug from source text using high-performance compiled regex.
        /// </summary>
        /// <param name="sourceText">The text to convert into a slug.</param>
        /// <returns>A formatted, unique slug string.</returns>
        public static string GenerateSlug(string sourceText)
        {
            if (string.IsNullOrWhiteSpace(sourceText))
            {
                throw new ArgumentException("Source text cannot be null or empty", nameof(sourceText));
            }

            var normalizedString = sourceText.Normalize(NormalizationForm.FormD);

            var stringBuilder = new StringBuilder();
            foreach (var c in normalizedString)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            var baseText = stringBuilder.ToString().Normalize(NormalizationForm.FormC);
            
            baseText = baseText.Replace("đ", "d").Replace("Đ", "d");

            baseText = baseText.ToLowerInvariant();

            baseText = WhiteSpaceRegex.Replace(baseText, "-");
            baseText = InvalidCharsRegex.Replace(baseText, "");
            baseText = DuplicateHyphensRegex.Replace(baseText, "-");

            baseText = baseText.Trim('-');
            
            if (string.IsNullOrEmpty(baseText))
            {
                baseText = "n-a";
            }

            var uniqueSuffix = Guid.NewGuid().ToString("N").Substring(0, 8);

            return $"{baseText}-{uniqueSuffix}";
        }
    }
}