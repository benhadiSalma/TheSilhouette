using System.Text.Json;
using Microsoft.Maui.Storage;
using SQLite;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

// Eén rij per account bevat de laatst opgehaalde kledinglijst.
public sealed class WardrobeSnapshot
{
    [PrimaryKey]
    public string Account { get; set; } = string.Empty;

    public string ItemsJson { get; set; } = "[]";
}

public static class WardrobeCache
{
    private static readonly SQLiteAsyncConnection Database = new(
        Path.Combine(FileSystem.AppDataDirectory, "wardrobe.db3"));

    public static async Task SaveAsync(string email, List<ClothingDto> items)
    {
        await Database.CreateTableAsync<WardrobeSnapshot>();

        var snapshot = new WardrobeSnapshot
        {
            // Dezelfde e-mail met andere hoofdletters hoort bij hetzelfde account.
            Account = email.Trim().ToUpperInvariant(),
            ItemsJson = JsonSerializer.Serialize(items)
        };

        // Vervangt de vorige lijst pas nadat de nieuwe lijst volledig is ontvangen.
        await Database.InsertOrReplaceAsync(snapshot);
    }
// Leest de laatste lokale kopie voor dit account.
// null betekent dat er nog geen kopie is. Een lege lijst is een geldig kledingoverzicht.
public static async Task<List<ClothingDto>?> LoadAsync(string email)
{
    await Database.CreateTableAsync<WardrobeSnapshot>();

    var account = email.Trim().ToUpperInvariant();
    var snapshot = await Database.FindAsync<WardrobeSnapshot>(account);

    if (snapshot is null)
        return null;

    return JsonSerializer.Deserialize<List<ClothingDto>>(snapshot.ItemsJson);
}
}