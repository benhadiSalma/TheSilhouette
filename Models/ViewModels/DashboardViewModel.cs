using System.Collections.Generic;
using TheSilhouette.Models;

namespace TheSilhouette.Models.ViewModels;

// De weergave bevat uitsluitend gegevens van de aangemelde gebruiker.
public sealed class DashboardViewModel
{
    public string FirstName { get; init; } = string.Empty;
    public int ClothingCount { get; init; }
    public int OutfitCount { get; init; }
    public int FavoriteCount { get; init; }
    public List<ClothingItem> RecentClothing { get; init; } = new();
    public List<Outfit> FavoriteOutfits { get; init; } = new();
}
