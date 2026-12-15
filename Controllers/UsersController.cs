using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.ViewModels;

namespace TheSilhouette.Controllers
{
    [Authorize(Roles = "Admin,Moderator")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsersController> _logger;

        private static readonly string[] AllowedRoles =
        {
            "Admin",
            "Moderator",
            "Member"
        };

        // Dependency injection.
        public UsersController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<UsersController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        // Haalt alle gebruikers op met LINQ method syntax.
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserAdminViewModel
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email ?? string.Empty,
                    EmailConfirmed = u.EmailConfirmed,
                    LockoutEnd = u.LockoutEnabled
                        ? u.LockoutEnd
                        : null
                })
                .ToListAsync();

            // Haalt de rollen op met LINQ query syntax.
            var userRoles = await (
                from ur in _context.UserRoles
                join role in _context.Roles
                    on ur.RoleId equals role.Id
                select new
                {
                    ur.UserId,
                    RoleName = role.Name
                })
                .ToListAsync();

            var rolesByUser = userRoles.ToLookup(r => r.UserId);

            foreach (var user in users)
            {
                user.Roles = rolesByUser[user.Id]
                    .Select(r => r.RoleName ?? string.Empty)
                    .ToList();
            }

            ViewBag.CurrentUserId =
                _userManager.GetUserId(User);

            return View(users);
        }

        // Alleen een administrator mag rollen aanpassen.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> ChangeRole(
            string id, string role)
        {
            if (!AllowedRoles.Contains(role))
            {
                return Task.FromResult<IActionResult>(
                    BadRequest());
            }

            return ExecuteChangeAsync(id, async user =>
            {
                var currentRoles =
                    await _userManager.GetRolesAsync(user);

                // Voegt de nieuwe rol toe indien nodig.
                if (!currentRoles.Contains(role))
                {
                    var addResult =
                        await _userManager.AddToRoleAsync(
                            user, role);

                    if (!addResult.Succeeded)
                    {
                        return addResult;
                    }
                }

                // Verwijdert de vorige rollen.
                var oldRoles = currentRoles
                    .Where(r => r != role)
                    .ToList();

                if (oldRoles.Count > 0)
                {
                    return await _userManager
                        .RemoveFromRolesAsync(user, oldRoles);
                }

                return IdentityResult.Success;

            }, "De gebruikersrol werd aangepast.");
        }

        // Blokkeert een account tot een administrator het vrijgeeft.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Block(string id)
        {
            return ExecuteChangeAsync(id, async user =>
            {
                if (!user.LockoutEnabled)
                {
                    var enableResult = await _userManager
                        .SetLockoutEnabledAsync(user, true);

                    if (!enableResult.Succeeded)
                    {
                        return enableResult;
                    }
                }

                return await _userManager
                    .SetLockoutEndDateAsync(
                        user, DateTimeOffset.MaxValue);

            }, "De gebruiker werd geblokkeerd.");
        }

        // Deblokkeert het account en reset mislukte pogingen.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Unblock(string id)
        {
            return ExecuteChangeAsync(id, async user =>
            {
                var result = await _userManager
                    .SetLockoutEndDateAsync(user, null);

                if (!result.Succeeded)
                {
                    return result;
                }

                return await _userManager
                    .ResetAccessFailedCountAsync(user);

            }, "De gebruiker werd gedeblokkeerd.");
        }

        // Voert gevoelige wijzigingen uit binnen een transactie.
        private async Task<IActionResult> ExecuteChangeAsync(
            string id,
            Func<ApplicationUser, Task<IdentityResult>> operation,
            string successMessage)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest();
            }

            var currentUserId = _userManager.GetUserId(User);

            // Een administrator mag zichzelf niet blokkeren
            // of zijn eigen rol wijzigen.
            if (id == currentUserId)
            {
                TempData["ErrorMessage"] =
                    "Je kan je eigen rechten niet aanpassen.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                // Controleert de actuele rechten in de databank.
                var administrator =
                    await _userManager.GetUserAsync(User);

                if (administrator == null ||
                    !await _userManager.IsInRoleAsync(
                        administrator, "Admin") ||
                    await _userManager.IsLockedOutAsync(
                        administrator))
                {
                    return Forbid();
                }

                var user = await _userManager.FindByIdAsync(id);

                if (user == null)
                {
                    return NotFound();
                }

                var result = await operation(user);

                if (!result.Succeeded)
                {
                    TempData["ErrorMessage"] =
                        "De wijziging kon niet worden opgeslagen.";

                    return RedirectToAction(nameof(Index));
                }

                // Maakt bestaande authenticatiecookies ongeldig.
                var stampResult = await _userManager
                    .UpdateSecurityStampAsync(user);

                if (!stampResult.Succeeded)
                {
                    TempData["ErrorMessage"] =
                        "De beveiligingsgegevens konden niet worden bijgewerkt.";

                    return RedirectToAction(nameof(Index));
                }

                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Gebruikersbeheer: {AdministratorId} " +
                    "heeft gebruiker {UserId} aangepast.",
                    currentUserId,
                    id);

                TempData["SuccessMessage"] = successMessage;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, "Fout tijdens het gebruikersbeheer.");

                TempData["ErrorMessage"] =
                    "Er is een fout opgetreden. Probeer opnieuw.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}