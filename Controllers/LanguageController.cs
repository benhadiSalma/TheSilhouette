using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using TheSilhouette.Models;

namespace TheSilhouette.Controllers
{
    [AllowAnonymous]
    public class LanguageController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LanguageController> _logger;

        private static readonly string[] SupportedLanguages =
        {
            "nl", "fr", "en"
        };

        public LanguageController(
            UserManager<ApplicationUser> userManager,
            ILogger<LanguageController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        // Wijzigt de taal van de applicatie.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetLanguage(
            string culture,
            string? returnUrl)
        {
            // Weigert talen die niet worden ondersteund.
            if (!SupportedLanguages.Contains(culture))
            {
                return BadRequest();
            }

            // Bewaart de voorkeur in het gebruikersaccount.
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    return Challenge();
                }

                if (user.PreferredLanguage != culture)
                {
                    user.PreferredLanguage = culture;

                    var result = await _userManager.UpdateAsync(user);

                    if (!result.Succeeded)
                    {
                        _logger.LogWarning(
                            "De taalvoorkeur kon niet worden opgeslagen.");

                        return StatusCode(500);
                    }
                }
            }

            // Bewaart de gekozen taal in een cookie.
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/"
                });

            _logger.LogInformation(
                "De applicatietaal werd gewijzigd naar {Culture}.",
                culture);

            // Voorkomt doorverwijzingen naar externe websites.
            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}