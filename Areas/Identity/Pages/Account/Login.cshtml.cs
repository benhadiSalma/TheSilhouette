using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TheSilhouette.Models;

namespace TheSilhouette.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        // Ontvangt de nodige services via dependency injection.
        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "ValidationRequired")]
            [EmailAddress(ErrorMessage = "ValidationEmail")]
            [Display(Name = "E-mailadres")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "ValidationRequired")]
            [DataType(DataType.Password)]
            [Display(Name = "Wachtwoord")]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Onthoud mij")]
            public bool RememberMe { get; set; }
        }

        public void OnGet()
        {
        }

        // Controleert de aanmeldgegevens asynchroon.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Enkel lokale doorverwijzingen worden toegestaan.
            var destination = Url.IsLocalUrl(ReturnUrl)
                ? ReturnUrl!
                : Url.Content("~/");

            var user = await _userManager
                .FindByEmailAsync(Input.Email.Trim());

            if (user != null)
            {
                // Mislukte pogingen tellen mee voor de blokkering.
                var result = await _signInManager.PasswordSignInAsync(
                    user,
                    Input.Password,
                    Input.RememberMe,
                    lockoutOnFailure: true);

                if (result.Succeeded)
                {
                    _logger.LogInformation(
                        "Een gebruiker werd succesvol aangemeld.");

                    // Bewaart de voorkeurstaal van de gebruiker.
                    string language = user.PreferredLanguage
                        is "nl" or "fr" or "en"
                        ? user.PreferredLanguage
                        : "nl";

                    Response.Cookies.Append(
                        CookieRequestCultureProvider.DefaultCookieName,
                        CookieRequestCultureProvider.MakeCookieValue(
                            new RequestCulture(language)),
                        new CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddYears(1),
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Lax
                        });

                    TempData["WelcomeMessage"] =
                        $"Welkom, {user.FirstName}!";

                    return LocalRedirect(destination);
                }

                // Behoudt de ondersteuning voor tweestapsverificatie.
                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage(
                        "./LoginWith2fa",
                        new
                        {
                            ReturnUrl = destination,
                            RememberMe = Input.RememberMe
                        });
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning(
                        "Aanmeldpoging bij een geblokkeerd account.");
                }
                else if (result.IsNotAllowed)
                {
                    _logger.LogWarning(
                        "Aanmelding is niet toegestaan.");
                }
            }

            // Geeft geen informatie vrij over bestaande accounts.
            ModelState.AddModelError(
                string.Empty,
                "Aanmelden mislukt. Controleer je gegevens, " +
                "bevestig je e-mailadres of probeer later opnieuw.");

            return Page();
        }
    }
}