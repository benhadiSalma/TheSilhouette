using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers;

[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LensWardrobeController(ApplicationDbContext db) : Controller
{
    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(16384)]
    public async Task<IActionResult> Compare([FromBody] List<WardrobeReference>? references, CancellationToken ct)
    {
        if (!ModelState.IsValid || references is not { Count: > 0 and <= 8 } || references.Any(r => r is null ||
            string.IsNullOrWhiteSpace(r.Name) || r.Name.Length > 100 || (r.Color?.Length ?? 0) > 60 || (r.SearchQuery?.Length ?? 0) > 160))
            return BadRequest();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Unauthorized();
        // Eigenaarsfilter vóór de query: ook beheerders krijgen uitsluitend hun eigen kleding.
        var wardrobe = await db.ClothingItems.AsNoTracking().Where(c => c.UserId == userId)
            .OrderBy(c => c.Id).Select(c => new WardrobePiece(c.Id, c.Name, c.Color,
                c.Category == null ? "" : c.Category.Name, c.ImageUrl != null && c.ImageUrl != ""))
            .Take(2001).ToListAsync(ct);
        if (wardrobe.Count > 2000) return StatusCode(422);
        var groups = references.Select((r, i) => LensWardrobeMatcher.Compare(i, r, wardrobe)).Select(g => new
        {
            g.Index, g.Status,
            candidates = g.Candidates.Select(c => new
            {
                c.Piece.Name, c.Piece.Color, c.Similar,
                detailsUrl = Url.Action("Details", "ClothingItems", new { id = c.Piece.Id }),
                photoUrl = c.Piece.HasPhoto ? Url.Action("Photo", "ClothingItems", new { id = c.Piece.Id }) : null
            })
        });
        return Json(new { wardrobeCount = wardrobe.Count, groups });
    }
}
