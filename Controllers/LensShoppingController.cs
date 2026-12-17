using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers;

// Zoekt online winkellinks voor een kledingstuk via Google Lens (SerpApi).
// Wordt via AJAX aangeroepen vanuit wwwroot/js/lens-shopping.js.
[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LensShoppingController(
    LensShoppingService shopping,
    LensShoppingQuota quota,
    IStringLocalizer<SharedResource> localizer,
    ILogger<LensShoppingController> logger) : Controller
{
    // Maximale grootte van het (verkleinde) uitsnedebeeld.
    private const int MaxImageBytes = 480_000;

    // POST: /LensShopping/Search
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(600_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 600_000)]
    public async Task<IActionResult> Search(
        IFormFile? image,
        bool consent,
        string? type,
        CancellationToken ct)
    {
        // Hulpfunctie: geeft een vertaalde foutmelding terug met de juiste HTTP-status.
        IActionResult Error(int status, string key) =>
            StatusCode(status, new { message = localizer[key].Value });

        // De zoekdienst moet geconfigureerd zijn (API-sleutel in User Secrets).
        if (!shopping.IsConfigured)
        {
            return Error(503, "ShopNotConfigured");
        }

        // De gebruiker moet toestemming geven om de afbeelding door te sturen.
        if (!consent)
        {
            return Error(400, "ShopConsentRequired");
        }

        // Enkel deze twee zoektypes zijn toegestaan.
        if (type is not ("visual_matches" or "exact_matches"))
        {
            return Error(400, "ShopInvalid");
        }

        if (image is null || image.Length < 4 || image.Length > MaxImageBytes)
        {
            return Error(400, "ShopInvalid");
        }

        // Leest het bestand asynchroon in het geheugen.
        using var stream = new MemoryStream();
        await image.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();

        // Controleert dat het een volledig JPEG-bestand is:
        // begin (FF D8 FF) en einde (FF D9) van de bestandssignatuur.
        if (bytes[0] != 0xff || bytes[1] != 0xd8 || bytes[2] != 0xff ||
            bytes[^2] != 0xff || bytes[^1] != 0xd9)
        {
            return Error(400, "ShopInvalid");
        }

        var user = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(user))
        {
            return Unauthorized();
        }

        // Beperkt het aantal zoekopdrachten per gebruiker en per dag.
        if (!quota.TryAcquire(user))
        {
            return Error(429, "ShopQuota");
        }

        try
        {
            // Zoekresultaten in de taal van de gebruiker.
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "fr" => "fr",
                "en" => "en",
                _ => "nl"
            };

            var matches = await shopping.SearchAsync(bytes, language, type, ct);

            return Json(new { matches });
        }
        catch (LensShoppingException e)
        {
            logger.LogWarning(
                "Visuele zoekopdracht mislukt: status {Status}", e.Status);

            // Vertaalt de status van de externe dienst naar een melding.
            return e.Status switch
            {
                401 or 403 => Error(502, "ShopKeyError"),
                429 => Error(429, "ShopQuota"),
                _ => Error(502, "ShopError")
            };
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Time-out van de HTTP-client.
            return Error(504, "LensTimeout");
        }
        catch (Exception e) when (
            e is HttpRequestException or JsonException or InvalidOperationException)
        {
            logger.LogWarning(
                "Visuele zoekopdracht mislukt: {Type}", e.GetType().Name);

            return Error(502, "ShopError");
        }
    }
}
