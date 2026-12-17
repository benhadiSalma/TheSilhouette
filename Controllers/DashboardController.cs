using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.ViewModels;

namespace TheSilhouette.Controllers;

// Toont het persoonlijke overzicht (dashboard) van de aangemelde gebruiker.
// De services worden via een primaire constructor geïnjecteerd (dependency injection).
[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DashboardController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users) : Controller
{
    // GET: /Dashboard
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // Haalt de aangemelde gebruiker op.
        var user = await users.GetUserAsync(User);

        if (user is null)
        {
            return Challenge();
        }

        // Elke query wordt gefilterd op de eigenaar, zodat een gebruiker
        // enkel zijn eigen gegevens ziet.
        // De queries worden na elkaar uitgevoerd, omdat één DbContext
        // geen parallelle queries ondersteunt.
        var clothing = db.ClothingItems
            .AsNoTracking()
            .Where(item => item.UserId == user.Id);

        var outfits = db.Outfits
            .AsNoTracking()
            .Where(outfit => outfit.UserId == user.Id);

        var favorites = outfits
            .Where(outfit => outfit.IsFavorite);

        var model = new DashboardViewModel
        {
            FirstName = user.FirstName,

            // Tellers voor de overzichtskaarten.
            ClothingCount = await clothing.CountAsync(cancellationToken),
            OutfitCount = await outfits.CountAsync(cancellationToken),
            FavoriteCount = await favorites.CountAsync(cancellationToken),

            // De vier recentst toegevoegde kledingstukken.
            RecentClothing = await clothing
                .Include(item => item.Category)
                .OrderByDescending(item => item.CreatedAt)
                .ThenByDescending(item => item.Id)
                .Take(4)
                .ToListAsync(cancellationToken),

            // De twee recentste favoriete outfits, met enkel
            // de eigen kledingstukken van de gebruiker.
            FavoriteOutfits = await favorites
                .OrderByDescending(outfit => outfit.CreatedAt)
                .ThenByDescending(outfit => outfit.Id)
                .Take(2)
                .Include(outfit => outfit.OutfitItems
                    .Where(link => link.ClothingItem != null &&
                                   link.ClothingItem.UserId == user.Id))
                .ThenInclude(link => link.ClothingItem)
                .ToListAsync(cancellationToken)
        };

        return View(model);
    }
}
