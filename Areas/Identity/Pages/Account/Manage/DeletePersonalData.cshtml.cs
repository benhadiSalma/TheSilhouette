using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Services;

namespace TheSilhouette.Areas.Identity.Pages.Account.Manage
{
    // Vervangt de standaardpagina van Identity om een account te verwijderen.
    // De standaardpagina faalt wanneer de gebruiker nog kleding of outfits heeft,
    // omdat de relaties met de gebruiker DeleteBehavior.Restrict gebruiken.
    // Deze pagina verwijdert daarom eerst de eigen gegevens en daarna het account.
    [Authorize]
    public class DeletePersonalDataModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly ClothingImageService _imageService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ILogger<DeletePersonalDataModel> _logger;

        // Dependency injection van de nodige services.
        public DeletePersonalDataModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            ClothingImageService imageService,
            IStringLocalizer<SharedResource> localizer,
            ILogger<DeletePersonalDataModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _imageService = imageService;
            _localizer = localizer;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // Geeft aan of de gebruiker een wachtwoord moet invoeren.
        public bool RequirePassword { get; set; }

        // Ter bevestiging moet de gebruiker zijn wachtwoord ingeven.
        public class InputModel
        {
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string? Password { get; set; }
        }

        // GET: toont de bevestigingspagina.
        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);

            return Page();
        }

        // POST: verwijdert de eigen gegevens en daarna het account.
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound();
            }

            RequirePassword = await _userManager.HasPasswordAsync(user);

            // Controleert het wachtwoord ter bevestiging.
            if (RequirePassword &&
                (string.IsNullOrEmpty(Input.Password) ||
                 !await _userManager.CheckPasswordAsync(user, Input.Password)))
            {
                ModelState.AddModelError(
                    nameof(Input.Password),
                    _localizer["AccountDeleteWrongPassword"].Value);

                return Page();
            }

            // Bewaart de namen van de foto's om ze na het verwijderen op te ruimen.
            var photos = await _context.ClothingItems
                .Where(c => c.UserId == user.Id && c.ImageUrl != null)
                .Select(c => c.ImageUrl)
                .ToListAsync();

            try
            {
                // Alles gebeurt in één transactie: ofwel alles, ofwel niets.
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                // Eerst de outfits (de koppelingen in OutfitItems volgen via cascade).
                var outfits = await _context.Outfits
                    .Where(o => o.UserId == user.Id)
                    .ToListAsync();

                _context.Outfits.RemoveRange(outfits);

                // Daarna de kledingstukken.
                var clothing = await _context.ClothingItems
                    .Where(c => c.UserId == user.Id)
                    .ToListAsync();

                _context.ClothingItems.RemoveRange(clothing);

                await _context.SaveChangesAsync();

                // Ten slotte het account zelf (inclusief rollen en logins).
                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    // Geen commit: de transactie wordt teruggedraaid.
                    _logger.LogError(
                        "Account {UserId} kon niet worden verwijderd.", user.Id);

                    ModelState.AddModelError(
                        string.Empty,
                        _localizer["AccountDeleteFailed"].Value);

                    return Page();
                }

                await transaction.CommitAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Fout bij het verwijderen van een account.");

                ModelState.AddModelError(
                    string.Empty,
                    _localizer["AccountDeleteFailed"].Value);

                return Page();
            }

            // De foto's worden pas verwijderd nadat de databank bijgewerkt is.
            foreach (var photo in photos)
            {
                _imageService.Delete(photo);
            }

            await _signInManager.SignOutAsync();

            _logger.LogInformation("Een gebruiker heeft zijn account verwijderd.");

            return Redirect("~/");
        }
    }
}
