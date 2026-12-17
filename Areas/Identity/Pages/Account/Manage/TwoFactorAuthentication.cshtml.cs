using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TheSilhouette.Models;

namespace TheSilhouette.Areas.Identity.Pages.Account.Manage;

// Toont de beveiligingsstatus van de aangemelde gebruiker.
// De Identity-pagina's blijven verantwoordelijk voor sleutels en herstelcodes.
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountSecurityModel(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    public bool IsEnabled { get; private set; }
    public bool HasAuthenticator { get; private set; }
    public bool IsBrowserRemembered { get; private set; }
    public int RecoveryCodesLeft { get; private set; }

    [TempData]
    public bool BrowserForgotten { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        IsEnabled = await users.GetTwoFactorEnabledAsync(user);
        HasAuthenticator = await users.GetAuthenticatorKeyAsync(user) is not null;
        IsBrowserRemembered = await signInManager.IsTwoFactorClientRememberedAsync(user);
        RecoveryCodesLeft = await users.CountRecoveryCodesAsync(user);
        return Page();
    }

    // Vergeet uitsluitend de huidige vertrouwde browser, niet de 2FA-instelling.
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        await signInManager.ForgetTwoFactorClientAsync();
        BrowserForgotten = true;
        return RedirectToPage();
    }
}
