using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.DTOs;
using IEmailSender =
    Microsoft.AspNetCore.Identity.UI.Services.IEmailSender;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.Extensions.Options;

namespace TheSilhouette.Controllers.Api
{
    [ApiController]
    [Route("api/auth")]
    [Authorize(Policy = "ApiAccess")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context,
            IEmailSender emailSender,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _emailSender = emailSender;
            _logger = logger;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            ApiRegisterDto input)
        {
            var user = new ApplicationUser
            {
                FirstName = input.FirstName.Trim(),
                LastName = input.LastName.Trim(),
                Email = input.Email.Trim(),
                UserName = input.Email.Trim(),
                PreferredLanguage = input.PreferredLanguage,
                EmailConfirmed = false,
                LockoutEnabled = true,
                CreatedAt = DateTime.UtcNow
            };

            // Maakt de gebruiker en zijn rol aan binnen één transactie.
            await using (
                var transaction =
                    await _context.Database.BeginTransactionAsync())
            {
                var createResult = await _userManager
                    .CreateAsync(user, input.Password);

                if (!createResult.Succeeded)
                {
                    return IdentityErrors(createResult);
                }

                // Iedere nieuwe gebruiker krijgt automatisch de rol Member.
                var roleResult = await _userManager
                    .AddToRoleAsync(user, "Member");

                if (!roleResult.Succeeded)
                {
                    _logger.LogError(
                        "De standaardrol kon niet worden toegekend.");

                    return Problem(
                        title: "Registratie mislukt.",
                        statusCode: 500);
                }

                await transaction.CommitAsync();
            }

            try
            {
                // Genereert een token voor de e-mailbevestiging.
                string code = await _userManager
                    .GenerateEmailConfirmationTokenAsync(user);

                code = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(code));

                // Hergebruikt de bestaande Identity-bevestigingspagina.
                var confirmationUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new
                    {
                        area = "Identity",
                        userId = user.Id,
                        code
                    },
                    protocol: Request.Scheme);

                if (string.IsNullOrEmpty(confirmationUrl))
                {
                    throw new InvalidOperationException(
                        "De bevestigingslink kon niet worden gegenereerd.");
                }

                string safeUrl =
                    HtmlEncoder.Default.Encode(confirmationUrl);

                await _emailSender.SendEmailAsync(
                    user.Email!,
                    "Bevestig je TheSilhouette-account",
                    $"Bevestig je account via " +
                    $"<a href=\"{safeUrl}\">deze link</a>.");

                _logger.LogInformation(
                    "Nieuwe API-gebruiker geregistreerd: {UserId}",
                    user.Id);

                return StatusCode(201, new
                {
                    message = "Registratie geslaagd. Bevestig je e-mailadres.",
                    emailConfirmationRequired = true,
                    confirmationEmailSent = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Verificatiemail niet verzonden voor {UserId}. " +
                    "Fouttype: {ErrorType}",
                    user.Id,
                    ex.GetType().Name);

                // Het account bestaat, maar de e-mail moet opnieuw verzonden worden.
                return StatusCode(201, new
                {
                    message = "Account aangemaakt, maar de verificatiemail kon niet worden verzonden.",
                    emailConfirmationRequired = true,
                    confirmationEmailSent = false
                });
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            ApiLoginDto input)
        {
            var user = await _userManager
                .FindByEmailAsync(input.Email.Trim());

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Ongeldige inloggegevens."
                });
            }

            // Controleert het wachtwoord en respecteert accountblokkering.
            var result = await _signInManager
                .CheckPasswordSignInAsync(
                    user,
                    input.Password,
                    lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "Aanmelden mislukt. Controleer je gegevens en accountstatus."
                });
            }

            // Voorkomt dat tweestapsverificatie wordt omzeild.
            if (await _userManager.GetTwoFactorEnabledAsync(user))
            {
                return StatusCode(403, new
                {
                    message = "Tweestapsverificatie wordt nog niet ondersteund via de API."
                });
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Any(r =>
                r == "Admin" ||
                r == "Moderator" ||
                r == "Member"))
            {
                return StatusCode(403, new
                {
                    message = "Je hebt geen toegang tot deze applicatie."
                });
            }

            // Genereert een identiteit met gebruikersgegevens en rollen.
            var principal = await _signInManager
                .CreateUserPrincipalAsync(user);

            _logger.LogInformation(
                "API-aanmelding geslaagd voor {UserId}",
                user.Id);

            // Geeft een Bearer Token terug in plaats van een cookie.
            return SignIn(
                principal,
                IdentityConstants.BearerScheme);
        }
        // POST: api/auth/refresh
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(
            ApiRefreshDto input,
            [FromServices]
    IOptionsMonitor<BearerTokenOptions> bearerOptions)
        {
            var options = bearerOptions.Get(
                IdentityConstants.BearerScheme);

            // Ontsleutelt en valideert het refresh token.
            var refreshTicket = options.RefreshTokenProtector
                .Unprotect(input.RefreshToken);

            if (refreshTicket == null ||
                refreshTicket.Properties.ExpiresUtc == null ||
                refreshTicket.Properties.ExpiresUtc.Value
                    <= DateTimeOffset.UtcNow)
            {
                return Unauthorized(new
                {
                    message = "Het refresh token is ongeldig of verlopen."
                });
            }

            // Controleert of de beveiligingsgegevens nog geldig zijn.
            var user = await _signInManager
                .ValidateSecurityStampAsync(
                    refreshTicket.Principal);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Je sessie is niet meer geldig."
                });
            }

            // Geblokkeerde gebruikers mogen geen nieuwe tokens ontvangen.
            if (await _userManager.IsLockedOutAsync(user))
            {
                return Unauthorized(new
                {
                    message = "Je sessie is niet meer geldig."
                });
            }

            // Controleert onder andere de e-mailbevestiging.
            if (!await _signInManager.CanSignInAsync(user))
            {
                return Unauthorized(new
                {
                    message = "Je account heeft geen toegang."
                });
            }

            // Tweestapsverificatie wordt nog niet ondersteund via de API.
            if (await _userManager.GetTwoFactorEnabledAsync(user))
            {
                return Unauthorized(new
                {
                    message = "Je moet opnieuw aanmelden via de website."
                });
            }

            // Controleert de actuele gebruikersrollen.
            var roles = await _userManager.GetRolesAsync(user);

            if (!roles.Any(r =>
                r == "Admin" ||
                r == "Moderator" ||
                r == "Member"))
            {
                return Unauthorized(new
                {
                    message = "Je hebt geen toegang tot deze applicatie."
                });
            }

            // Maakt een nieuwe identiteit met actuele rechten.
            var principal = await _signInManager
                .CreateUserPrincipalAsync(user);

            _logger.LogInformation(
                "API-tokens vernieuwd voor gebruiker {UserId}",
                user.Id);

            // Genereert een nieuw access token en refresh token.
            return SignIn(
                principal,
                IdentityConstants.BearerScheme);
        }

        // GET: api/auth/me
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new ApiUserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PreferredLanguage = user.PreferredLanguage,
                EmailConfirmed = user.EmailConfirmed,
                Roles = roles
            });
        }

        // Zet Identity-fouten om naar een geldig API-antwoord.
        private IActionResult IdentityErrors(
            IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    error.Code,
                    error.Description);
            }

            return ValidationProblem(ModelState);
        }
    }
}