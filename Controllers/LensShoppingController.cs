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
public sealed class LensShoppingController(LensShoppingService shopping, LensShoppingQuota quota, IStringLocalizer<SharedResource> localizer, ILogger<LensShoppingController> logger) : Controller
{
    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(600_000), RequestFormLimits(MultipartBodyLengthLimit = 600_000)]
    public async Task<IActionResult> Search(IFormFile? image, bool consent, string? type, CancellationToken ct)
    {
        IActionResult Error(int status, string key) => StatusCode(status, new { message = localizer[key].Value });
        if (!shopping.IsConfigured) return Error(503, "ShopNotConfigured");
        if (!consent) return Error(400, "ShopConsentRequired");
        if (type is not ("visual_matches" or "exact_matches")) return Error(400, "ShopInvalid");
        if (image is null || image.Length < 4 || image.Length > 480_000) return Error(400, "ShopInvalid");
        using var stream = new MemoryStream();
        await image.CopyToAsync(stream, ct);
        var bytes = stream.ToArray();
        if (bytes[0] != 0xff || bytes[1] != 0xd8 || bytes[2] != 0xff || bytes[^2] != 0xff || bytes[^1] != 0xd9) return Error(400, "ShopInvalid");
        var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(user)) return Unauthorized();
        if (!quota.TryAcquire(user)) return Error(429, "ShopQuota");
        try
        {
            var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch { "fr" => "fr", "en" => "en", _ => "nl" };
            return Json(new { matches = await shopping.SearchAsync(bytes, language, type, ct) });
        }
        catch (LensShoppingException e)
        {
            logger.LogWarning("Visuele zoekopdracht mislukt: status {Status}", e.Status);
            return e.Status switch { 401 or 403 => Error(502, "ShopKeyError"), 429 => Error(429, "ShopQuota"), _ => Error(502, "ShopError") };
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return Error(504, "LensTimeout"); }
        catch (Exception e) when (e is HttpRequestException or JsonException or InvalidOperationException)
        { logger.LogWarning("Visuele zoekopdracht mislukt: {Type}", e.GetType().Name); return Error(502, "ShopError"); }
    }
}
