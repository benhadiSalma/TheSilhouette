using System.Text.Json;
using Microsoft.Maui.Storage;
using SQLite;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

// Eén rij per account bewaart de outfits en hun kledingstukken.
public sealed class OutfitSnapshot
{
    [PrimaryKey]
    public string Account { get; set; } = string.Empty;

    public string OutfitsJson { get; set; } = "[]";
}

public static class OutfitCache
{
    private static readonly SQLiteAsyncConnection Database = new(
        Path.Combine(FileSystem.AppDataDirectory, "wardrobe.db3"));

    // Vervangt de vorige lokale kopie na een geslaagde API-aanvraag.
    public static async Task SaveAsync(string email, List<OutfitDto> outfits)
    {
        await Database.CreateTableAsync<OutfitSnapshot>();

        await Database.InsertOrReplaceAsync(new OutfitSnapshot
        {
            Account = email.Trim().ToUpperInvariant(),
            OutfitsJson = JsonSerializer.Serialize(outfits)
        });
    }

    // Leest de outfits van hetzelfde account wanneer de app offline is.
    public static async Task<List<OutfitDto>?> LoadAsync(string email)
    {
        await Database.CreateTableAsync<OutfitSnapshot>();

        var account = email.Trim().ToUpperInvariant();
        var snapshot = await Database.FindAsync<OutfitSnapshot>(account);

        // Geen rij betekent dat dit account nog geen lokale kopie heeft.
        if (snapshot is null)
            return null;

        return JsonSerializer.Deserialize<List<OutfitDto>>(snapshot.OutfitsJson);
    }
}