using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace TheSilhouette.Services;

public sealed record LensMatch(string Title, string Source, string Link, string? Thumbnail, string? Price, decimal? EuroPrice, bool? InStock, bool ExactImage);
public sealed class LensShoppingException(int status) : Exception("Visuele zoekopdracht mislukt.") { public int Status { get; } = status; }

public sealed class LensShoppingService(HttpClient client, IConfiguration config)
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(config["Lens:SearchApiKey"]);

    public async Task<List<LensMatch>> SearchAsync(byte[] jpeg, string language, string type, CancellationToken ct)
    {
        var key = config["Lens:SearchApiKey"] ?? throw new LensShoppingException(503);
        // Eerst het lokale, verkleinde beeld uploaden. Geen openbare opslag nodig.
        using var form = new MultipartFormDataContent();
        using var image = new ByteArrayContent(jpeg);
        image.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(image, "image", "selection.jpg");
        form.Add(new StringContent(key), "api_key");
        using var upload = await client.PostAsync("https://serpapi.com/image", form, ct);
        using var uploaded = await ReadAsync(upload, ct);
        var imageId = Text(uploaded.RootElement, "image_id");
        if (string.IsNullOrWhiteSpace(imageId)) throw new LensShoppingException(502);
        // De sleutel blijft uitsluitend op de server. Log deze URL nooit.
        var url = QueryHelpers.AddQueryString("https://serpapi.com/search.json", new Dictionary<string, string?>
        {
            ["engine"] = "google_lens", ["image_id"] = imageId, ["api_key"] = key,
            ["type"] = type, ["hl"] = language, ["country"] = "be", ["safe"] = "active", ["auto_crop"] = "false"
        });
        using var response = await client.GetAsync(url, ct);
        using var result = await ReadAsync(response, ct);
        return Parse(result.RootElement, type);
    }

    private static async Task<JsonDocument> ReadAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode) throw new LensShoppingException((int)response.StatusCode);
        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        if (json.RootElement.ValueKind != JsonValueKind.Object || json.RootElement.TryGetProperty("error", out _))
        { json.Dispose(); throw new LensShoppingException(502); }
        return json;
    }

    // Alleen velden uit de echte zoekresultaten gebruiken; geen prijzen of links verzinnen.
    public static List<LensMatch> Parse(JsonElement root, string type)
    {
        var output = new List<LensMatch>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var field = type == "exact_matches" ? "exact_matches" : "visual_matches";
        if (!root.TryGetProperty(field, out var matches) || matches.ValueKind != JsonValueKind.Array) return output;
        foreach (var item in matches.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) continue;
            var link = SafeUrl(Text(item, "link"));
            var title = Text(item, "title");
            if (link is null || string.IsNullOrWhiteSpace(title) || !seen.Add(link)) continue;
            var source = Text(item, "source") ?? new Uri(link).Host;
            string? price = null; decimal? amount = null; string? currency = null;
            if (item.TryGetProperty("price", out var p))
            {
                if (p.ValueKind == JsonValueKind.Object)
                { price = Text(p, "value"); amount = Number(p, "extracted_value"); currency = Text(p, "currency"); }
                else if (p.ValueKind == JsonValueKind.String)
                { price = p.GetString(); amount = Number(item, "extracted_price"); }
            }
            // Alleen expliciet herkenbare europrijzen zijn onderling vergelijkbaar.
            var euro = string.Equals(currency, "EUR", StringComparison.OrdinalIgnoreCase) || (price?.Contains('€') ?? false);
            bool? stock = Boolean(item, "in_stock");
            if (Boolean(item, "out_of_stock") == true) stock = false;
            output.Add(new LensMatch(title, source, link, SafeUrl(Text(item, "thumbnail")) ?? SafeUrl(Text(item, "image")), price,
                euro && amount >= 0 ? amount : null, stock, type == "exact_matches"));
            if (output.Count >= 60) break;
        }
        return output;
    }
    private static string? Text(JsonElement item, string key) => item.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
    private static decimal? Number(JsonElement item, string key) => item.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var n) ? n : null;
    private static bool? Boolean(JsonElement item, string key) => item.TryGetProperty(key, out var v) ? v.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => null } : null;
    private static string? SafeUrl(string? value) => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo) ? uri.AbsoluteUri : null;
}

// Procesgebonden demoquotum, reset bij herstart. Providerquotum blijft de harde grens.
public sealed class LensShoppingQuota
{
    private readonly object gate = new();
    private readonly List<(string User, DateTimeOffset Time)> requests = [];
    public bool TryAcquire(string user)
    {
        lock (gate)
        {
            var now = DateTimeOffset.UtcNow;
            requests.RemoveAll(x => now - x.Time >= TimeSpan.FromHours(24));
            if (requests.Count >= 8 || requests.Count(x => x.User == user) >= 5) return false;
            requests.Add((user, now));
            return true;
        }
    }
}
