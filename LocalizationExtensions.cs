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

        // Vertaalt de beschrijving van een standaardwaarde (bv. een
        // standaardcategorie) op basis van haar naam. Zonder vertaling
        // wordt de beschrijving uit de databank getoond.
        public static string? TranslateDescription(
            this IStringLocalizer localizer,
            string prefix,
            string? name,
            string? description)
        {
            if (string.IsNullOrEmpty(name))
            {
                return description;
            }

            var translation = localizer[$"{prefix}.{name}"];

            return translation.ResourceNotFound
                ? description
                : translation.Value;
        }
    }
}