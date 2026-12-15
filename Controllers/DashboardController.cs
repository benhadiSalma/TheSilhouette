using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.ViewModels;

namespace TheSilhouette.Controllers;

[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        // Filter iedere query op eigenaar. Voer EF-query's achtereenvolgens uit op dezelfde DbContext.
        var clothing = db.ClothingItems.AsNoTracking().Where(item => item.UserId == user.Id);
        var outfits = db.Outfits.AsNoTracking().Where(outfit => outfit.UserId == user.Id);
        var favorites = outfits.Where(outfit => outfit.IsFavorite);
        var model = new DashboardViewModel
        {
            FirstName = user.FirstName,
            ClothingCount = await clothing.CountAsync(cancellationToken),
            OutfitCount = await outfits.CountAsync(cancellationToken),
            FavoriteCount = await favorites.CountAsync(cancellationToken),
            RecentClothing = await clothing.Include(item => item.Category)
                .OrderByDescending(item => item.CreatedAt).ThenByDescending(item => item.Id)
                .Take(4).ToListAsync(cancellationToken),
            FavoriteOutfits = await favorites.OrderByDescending(outfit => outfit.CreatedAt).ThenByDescending(outfit => outfit.Id)
                .Take(2).Include(outfit => outfit.OutfitItems.Where(link => link.ClothingItem != null && link.ClothingItem.UserId == user.Id))
                .ThenInclude(link => link.ClothingItem).ToListAsync(cancellationToken)
        };
        return View(model);
    }
}
