using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers;

[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LensController(LensVisionService vision, LensQuota quota, IStringLocalizer<SharedResource> localizer, ILogger<LensController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(6 * 1024 * 1024), RequestFormLimits(MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<IActionResult> Analyze(IFormFile? image, bool consent, CancellationToken ct)
    {
        IActionResult Error(int status, string key) => StatusCode(status, new { message = localizer[key].Value });
        if (!vision.IsConfigured) return Error(503, "LensNotConfigured");
        if (!consent) return Error(400, "LensConsentRequired");
        if (image is null || image.Length < 8 || image.Length > 5 * 1024 * 1024) return Error(400, "LensInvalidFile");
        using var stream = new MemoryStream();
        await image.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();
        // Controleer de bestandssignatuur, vertrouw niet op de browser-MIME.
        var mime = bytes[0] == 0xff && bytes[1] == 0xd8 && bytes[2] == 0xff ? "image/jpeg" :
            bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137,80,78,71,13,10,26,10 }) ? "image/png" : null;
        if (mime is null) return Error(400, "LensInvalidFile");
        var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(user)) return Unauthorized();
        if (!quota.TryAcquire(user)) return Error(429, "LensQuota");
        try
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch { "fr" => "French", "en" => "English", _ => "Dutch" };
            var result = await vision.AnalyzeAsync(bytes, mime, language, ct);
            return Json(result);
        }
        catch (LensProviderException e) { return Error(e.Status == 429 ? 429 : 502, e.Status == 429 ? "LensQuota" : "LensProviderError"); }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Error(504, "LensTimeout"); }
        catch (Exception e) when (e is HttpRequestException or JsonException or InvalidOperationException)
        {
            logger.LogWarning("Lens-analyse mislukt: {Type}", e.GetType().Name);
            return Error(502, "LensProviderError");
        }
    }
}
