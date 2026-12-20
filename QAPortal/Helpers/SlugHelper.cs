// Dosya: Helpers/SlugHelper.cs
using System.Text.RegularExpressions;

namespace QAPortal.Helpers
{
    public static class SlugHelper
    {
        public static string QuestionSlug(string text)
        {
            var slug = GenerateSlug(text);
            if (slug.Length == 0) slug = "soru";
            return slug[..Math.Min(200, slug.Length)] + "-" + Guid.NewGuid().ToString("N")[..12];
        }

        public static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var slug = text.Trim().ToLowerInvariant()
                .Replace("ç", "c")
                .Replace("ğ", "g")
                .Replace("ı", "i")
                .Replace("İ", "i")
                .Replace("ö", "o")
                .Replace("ş", "s")
                .Replace("ü", "u")
                .Replace("#", "sharp")
                .Replace("+", "plus");

            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');
            slug = Regex.Replace(slug, @"-+", "-");

            return slug;
        }
    }
}
