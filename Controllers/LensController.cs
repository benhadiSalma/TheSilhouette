using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers;

// Silhouette Lens: laat een kledingfoto analyseren door een externe AI (Gemini).
// De pagina roept de actie Analyze aan via AJAX (wwwroot/js/lens.js).
[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LensController(
    LensVisionService vision,
    LensQuota quota,
    IStringLocalizer<SharedResource> localizer,
    ILogger<LensController> logger) : Controller
{
    // Maximale bestandsgrootte van de afbeelding (5 MB).
    private const int MaxImageBytes = 5 * 1024 * 1024;

    // GET: /Lens
    [HttpGet]
    public IActionResult Index() => View();

    // POST: /Lens/Analyze
    // Ontvangt een afbeelding en geeft de herkende kledingstukken terug als JSON.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<IActionResult> Analyze(
        IFormFile? image,
        bool consent,
        CancellationToken ct)
    {
        // Hulpfunctie: geeft een vertaalde foutmelding terug met de juiste HTTP-status.
        IActionResult Error(int status, string key) =>
            StatusCode(status, new { message = localizer[key].Value });

        // De AI-dienst moet geconfigureerd zijn (API-sleutel in User Secrets).
        if (!vision.IsConfigured)
        {
            return Error(503, "LensNotConfigured");
        }

        // De gebruiker moet toestemming geven om de foto door te sturen.
        if (!consent)
        {
            return Error(400, "LensConsentRequired");
        }

        // Controleert of er een bestand is en of de grootte aanvaardbaar is.
        if (image is null || image.Length < 8 || image.Length > MaxImageBytes)
        {
            return Error(400, "LensInvalidFile");
        }

        // Leest het bestand asynchroon in het geheugen.
        using var stream = new MemoryStream();
        await image.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();

        // Bepaalt het bestandstype op basis van de bestandssignatuur
        // (de eerste bytes), niet op basis van wat de browser opgeeft.
        string? mime = null;

        if (bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff)
        {
            mime = "image/jpeg";
        }
        else if (bytes.AsSpan(0, 8).SequenceEqual(
            new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            mime = "image/png";
        }

        if (mime is null)
        {
            return Error(400, "LensInvalidFile");
        }

        // Identificeert de gebruiker voor het quotum.
        var user = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(user))
        {
            return Unauthorized();
        }

        // Beperkt het aantal analyses per gebruiker en per uur.
        if (!quota.TryAcquire(user))
        {
            return Error(429, "LensQuota");
        }

        try
        {
            // De AI antwoordt in de taal die de gebruiker gekozen heeft.
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "fr" => "French",
                "en" => "English",
                _ => "Dutch"
            };

            var result = await vision.AnalyzeAsync(bytes, mime, language, ct);

            return Json(result);
        }
        catch (LensProviderException e)
        {
            // Fout van de externe AI-dienst (bv. quotum overschreden).
            return e.Status == 429
                ? Error(429, "LensQuota")
                : Error(502, "LensProviderError");
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Time-out van de HTTP-client (niet geannuleerd door de gebruiker).
            return Error(504, "LensTimeout");
        }
        catch (Exception e) when (
            e is HttpRequestException or JsonException or InvalidOperationException)
        {
            // Enkel het fouttype wordt gelogd, geen foto-inhoud of sleutels.
            logger.LogWarning("Lens-analyse mislukt: {Type}", e.GetType().Name);

            return Error(502, "LensProviderError");
        }
    }
}
