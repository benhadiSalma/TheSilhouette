using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace TheSilhouette.Services;

// Eén online zoekresultaat (product) uit Google Lens.
public sealed record LensMatch(
    string Title,
    string Source,
    string Link,
    string? Thumbnail,
    string? Price,
    decimal? EuroPrice,
    bool? InStock,
    bool ExactImage);

// Uitzondering voor een mislukte zoekopdracht bij de externe dienst.
public sealed class LensShoppingException(int status)
    : Exception("Visuele zoekopdracht mislukt.")
{
    // HTTP-statuscode van de externe dienst.
    public int Status { get; } = status;
}

// Zoekt vergelijkbare producten online via Google Lens (aangeboden door SerpApi).
// De HttpClient wordt geïnjecteerd als getypeerde client (zie Program.cs).
public sealed class LensShoppingService(HttpClient client, IConfiguration config)
{
    // Maximum aantal resultaten dat teruggegeven wordt.
    private const int MaxResults = 60;

    // De dienst werkt enkel als er een API-sleutel in de configuratie staat.
    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(config["Lens:SearchApiKey"]);

    // Zoekt producten die lijken op de meegegeven JPEG-afbeelding.
    public async Task<List<LensMatch>> SearchAsync(
        byte[] jpeg,
        string language,
        string type,
        CancellationToken ct)
    {
        var key = config["Lens:SearchApiKey"]
            ?? throw new LensShoppingException(503);

        // Stap 1: het lokale, verkleinde beeld uploaden.
        // Zo is er geen openbare opslag van de foto nodig.
        using var form = new MultipartFormDataContent();
        using var image = new ByteArrayContent(jpeg);

        image.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(image, "image", "selection.jpg");
        form.Add(new StringContent(key), "api_key");

        using var upload = await client.PostAsync(
            "https://serpapi.com/image", form, ct);

        using var uploaded = await ReadAsync(upload, ct);

        var imageId = Text(uploaded.RootElement, "image_id");

        if (string.IsNullOrWhiteSpace(imageId))
        {
            throw new LensShoppingException(502);
        }

        // Stap 2: de Google Lens-zoekopdracht uitvoeren met het image_id.
        // De sleutel blijft uitsluitend op de server. Log deze URL nooit.
        var url = QueryHelpers.AddQueryString(
            "https://serpapi.com/search.json",
            new Dictionary<string, string?>
            {
                ["engine"] = "google_lens",
                ["image_id"] = imageId,
                ["api_key"] = key,
                ["type"] = type,
                ["hl"] = language,
                ["country"] = "be",
                ["safe"] = "active",
                ["auto_crop"] = "false"
            });

        using var response = await client.GetAsync(url, ct);
        using var result = await ReadAsync(response, ct);

        return Parse(result.RootElement, type);
    }

    // Leest een HTTP-antwoord in als JSON en controleert op fouten.
    private static async Task<JsonDocument> ReadAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw new LensShoppingException((int)response.StatusCode);
        }

        await using var stream = await response.Content.ReadAsStreamAsync(ct);

        var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        // Het antwoord moet een object zijn zonder "error"-veld.
        if (json.RootElement.ValueKind != JsonValueKind.Object ||
            json.RootElement.TryGetProperty("error", out _))
        {
            json.Dispose();
            throw new LensShoppingException(502);
        }

        return json;
    }

    // Zet de zoekresultaten om naar LensMatch-objecten.
    // Enkel velden uit de echte zoekresultaten worden gebruikt:
    // er worden geen prijzen of links verzonnen.
    public static List<LensMatch> Parse(JsonElement root, string type)
    {
        var output = new List<LensMatch>();

        // Houdt bij welke links al toegevoegd zijn (geen dubbels).
        var seen = new HashSet<string>(StringComparer.Ordinal);

        var field = type == "exact_matches"
            ? "exact_matches"
            : "visual_matches";

        if (!root.TryGetProperty(field, out var matches) ||
            matches.ValueKind != JsonValueKind.Array)
        {
            return output;
        }

        foreach (var item in matches.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            // Enkel veilige HTTPS-links met een titel worden behouden.
            var link = SafeUrl(Text(item, "link"));
            var title = Text(item, "title");

            if (link is null ||
                string.IsNullOrWhiteSpace(title) ||
                !seen.Add(link))
            {
                continue;
            }

            var source = Text(item, "source") ?? new Uri(link).Host;

            // De prijs kan als object of als tekst voorkomen.
            string? price = null;
            decimal? amount = null;
            string? currency = null;

            if (item.TryGetProperty("price", out var p))
            {
                if (p.ValueKind == JsonValueKind.Object)
                {
                    price = Text(p, "value");
                    amount = Number(p, "extracted_value");
                    currency = Text(p, "currency");
                }
                else if (p.ValueKind == JsonValueKind.String)
                {
                    price = p.GetString();
                    amount = Number(item, "extracted_price");
                }
            }

            // Alleen expliciet herkenbare europrijzen zijn onderling vergelijkbaar.
            var euro =
                string.Equals(currency, "EUR", StringComparison.OrdinalIgnoreCase) ||
                (price?.Contains('€') ?? false);

            // Voorraadstatus, indien gekend.
            bool? stock = Boolean(item, "in_stock");

            if (Boolean(item, "out_of_stock") == true)
            {
                stock = false;
            }

            output.Add(new LensMatch(
                title,
                source,
                link,
                SafeUrl(Text(item, "thumbnail")) ?? SafeUrl(Text(item, "image")),
                price,
                euro && amount >= 0 ? amount : null,
                stock,
                type == "exact_matches"));

            if (output.Count >= MaxResults)
            {
                break;
            }
        }

        return output;
    }

    // Leest een tekstveld uit een JSON-object (of null).
    private static string? Text(JsonElement item, string key) =>
        item.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String
            ? v.GetString()
            : null;

    // Leest een getal uit een JSON-object (of null).
    private static decimal? Number(JsonElement item, string key) =>
        item.TryGetProperty(key, out var v) &&
        v.ValueKind == JsonValueKind.Number &&
        v.TryGetDecimal(out var n)
            ? n
            : null;

    // Leest een booleaanse waarde uit een JSON-object (of null).
    private static bool? Boolean(JsonElement item, string key) =>
        item.TryGetProperty(key, out var v)
            ? v.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null
            }
            : null;

    // Aanvaardt enkel absolute HTTPS-URL's zonder gebruikersgegevens.
    private static string? SafeUrl(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps &&
        string.IsNullOrEmpty(uri.UserInfo)
            ? uri.AbsoluteUri
            : null;
}

// Eenvoudig dagquotum voor de online zoekopdrachten.
// Wordt in het geheugen bijgehouden en reset bij een herstart.
// Het quotum van de aanbieder blijft de harde grens.
public sealed class LensShoppingQuota
{
    // Maximum aantal zoekopdrachten per 24 uur voor alle gebruikers samen.
    private const int MaxRequestsTotal = 8;

    // Maximum aantal zoekopdrachten per 24 uur voor één gebruiker.
    private const int MaxRequestsPerUser = 5;

    // Slot om gelijktijdige aanvragen veilig te verwerken.
    private readonly object gate = new();

    private readonly List<(string User, DateTimeOffset Time)> requests = [];

    // Geeft true terug als de gebruiker nog een zoekopdracht mag uitvoeren.
    public bool TryAcquire(string user)
    {
        lock (gate)
        {
            var now = DateTimeOffset.UtcNow;

            // Verwijdert aanvragen die ouder zijn dan 24 uur.
            requests.RemoveAll(x => now - x.Time >= TimeSpan.FromHours(24));

            if (requests.Count >= MaxRequestsTotal ||
                requests.Count(x => x.User == user) >= MaxRequestsPerUser)
            {
                return false;
            }

            requests.Add((user, now));

            return true;
        }
    }
}
