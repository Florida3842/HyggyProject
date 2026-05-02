using System.Text.RegularExpressions;

namespace HyggyProject.Utilities
{
    public static partial class SlugGenerator
    {
        public static string ToSlug(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Guid.NewGuid().ToString("N");
            }

            var normalized = value.Trim().ToLowerInvariant();
            normalized = WhitespaceRegex().Replace(normalized, "-");
            normalized = InvalidCharsRegex().Replace(normalized, string.Empty);
            normalized = MultiDashRegex().Replace(normalized, "-").Trim('-');

            return string.IsNullOrWhiteSpace(normalized)
                ? Guid.NewGuid().ToString("N")
                : normalized;
        }

        [GeneratedRegex(@"\s+")]
        private static partial Regex WhitespaceRegex();

        [GeneratedRegex(@"[^a-z0-9\-]")]
        private static partial Regex InvalidCharsRegex();

        [GeneratedRegex(@"\-+")]
        private static partial Regex MultiDashRegex();
    }
}
