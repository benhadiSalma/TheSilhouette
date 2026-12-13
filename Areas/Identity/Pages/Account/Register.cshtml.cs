using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using TheSilhouette.Data;
using TheSilhouette.Models;

namespace TheSilhouette.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<RegisterModel> _logger;

        // De nodige services worden via dependency injection ontvangen.
        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            IEmailSender emailSender,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Bevat uitsluitend de gegevens die de gebruiker mag invoeren.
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
            [EmailAddress(ErrorMessage = "ValidationEmail")]
            [Display(Name = "E-mailadres")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "ValidationRequired")]
            [RegularExpression("^(nl|fr|en)$", ErrorMessage = "ValidationPattern")]
            [Display(Name = "Voorkeurstaal")]
            public string PreferredLanguage { get; set; } = "nl";

            [Required(ErrorMessage = "ValidationRequired")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "ValidationLength")]
            [DataType(DataType.Password)]
            [Display(Name = "Wachtwoord")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "ValidationRequired")]
            [DataType(DataType.Password)]
            [Display(Name = "Bevestig wachtwoord")]
            [Compare(nameof(Password),
                ErrorMessage = "De wachtwoorden komen niet overeen.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        // Verwerkt het registratieformulier asynchroon.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new ApplicationUser
            {
                UserName = Input.Email.Trim(),
                Email = Input.Email.Trim(),
                FirstName = Input.FirstName.Trim(),
                LastName = Input.LastName.Trim(),
                PreferredLanguage = Input.PreferredLanguage,
                EmailConfirmed = false,
                LockoutEnabled = true
            };

            // De gebruiker en zijn rol worden samen opgeslagen.
            await using (var transaction =
                await _context.Database.BeginTransactionAsync())
            {
                var result = await _userManager
                    .CreateAsync(user, Input.Password);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(
                            string.Empty, error.Description);
                    }

                    return Page();
                }

                // Elke nieuwe gebruiker krijgt standaard de rol Member.
                var roleResult = await _userManager
                    .AddToRoleAsync(user, "Member");

                if (!roleResult.Succeeded)
                {
                    _logger.LogError(
                        "De standaardrol kon niet worden toegekend.");

                    ModelState.AddModelError(
                        string.Empty,
                        "Registratie mislukt. Probeer opnieuw.");

                    return Page();
                }

                await transaction.CommitAsync();
            }

            _logger.LogInformation(
                "Een nieuwe gebruiker werd geregistreerd.");

            // Genereert een beveiligd token voor e-mailverificatie.
            try
            {
                var token = await _userManager
                    .GenerateEmailConfirmationTokenAsync(user);

                var code = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(token));

                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new
                    {
                        area = "Identity",
                        userId = user.Id,
                        code
                    },
                    protocol: Request.Scheme);

                if (callbackUrl == null)
                {
                    throw new InvalidOperationException(
                        "De bevestigingslink kon niet worden aangemaakt.");
                }

                await _emailSender.SendEmailAsync(
                    user.Email!,
                    "Bevestig je TheSilhouette-account",
                    $"Bevestig je account via " +
                    $"<a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>" +
                    "deze link</a>.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "De bevestigingsmail kon niet worden verzonden.");

                TempData["EmailError"] =
                    "De bevestigingsmail kon niet worden verzonden. " +
                    "Vraag een nieuwe bevestigingsmail aan.";
            }

            // De gebruiker wordt nog niet automatisch aangemeld.
            return RedirectToPage("./RegisterConfirmation");
        }
    }
}