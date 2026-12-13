using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TheSilhouette.Models;

namespace TheSilhouette.Areas.Identity.Pages.Account.Manage
{
    // Alleen aangemelde gebruikers mogen hun profiel beheren.
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<IndexModel> _logger;

        // Dependency injection van de nodige Identity-services.
        public IndexModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<IndexModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        public string Email { get; set; } = string.Empty;

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Bevat de gegevens die de gebruiker mag aanpassen.
        public class InputModel
        {
            [Required(ErrorMessage = "ValidationRequired")]
            [StringLength(50, ErrorMessage = "ValidationLength")]
            [Display(Name = "Voornaam")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "ValidationRequired")]
            [StringLength(50, ErrorMessage = "ValidationLength")]
            [Display(Name = "Achternaam")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "ValidationRequired")]
            [RegularExpression("^(nl|fr|en)$", ErrorMessage = "ValidationPattern")]
            [Display(Name = "Voorkeurstaal")]
            public string PreferredLanguage { get; set; } = "nl";
        }

        // Laadt de gegevens van de aangemelde gebruiker.
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            Email = user.Email ?? string.Empty;

            Input = new InputModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PreferredLanguage = user.PreferredLanguage
            };

            return Page();
        }

        // Slaat de aangepaste profielgegevens op.
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            Email = user.Email ?? string.Empty;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            user.FirstName = Input.FirstName.Trim();
            user.LastName = Input.LastName.Trim();
            user.PreferredLanguage = Input.PreferredLanguage;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty, error.Description);
                }

                _logger.LogWarning(
                    "Het gebruikersprofiel kon niet worden bijgewerkt.");

                return Page();
            }

            // Vernieuwt de authenticatiecookie.
            await _signInManager.RefreshSignInAsync(user);

            // Past de opgeslagen taalvoorkeur aan.
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(user.PreferredLanguage)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax
                });

            _logger.LogInformation(
                "Een gebruikersprofiel werd bijgewerkt.");

            StatusMessage =
                "Je profiel werd succesvol bijgewerkt.";

            return RedirectToPage();
        }
    }
}