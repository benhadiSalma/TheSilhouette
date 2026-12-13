using Microsoft.Extensions.Localization;

namespace TheSilhouette
{
    public static class LocalizationExtensions
    {
        // Vertaalt een vaste waarde indien een resource beschikbaar is.
        public static string TranslateValue(
            this IStringLocalizer localizer,
            string prefix,
            string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var translation = localizer[$"{prefix}.{value}"];

            return translation.ResourceNotFound
                ? value
                : translation.Value;
        }
    }
}