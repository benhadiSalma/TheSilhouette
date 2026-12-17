using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers;

// "Match My Wardrobe": vergelijkt de kledingstukken die de AI herkende
// met de eigen digitale kledingkast van de gebruiker.
// Wordt via AJAX aangeroepen vanuit wwwroot/js/lens-wardrobe.js.
[Authorize(Roles = "Admin,Moderator,Member")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LensWardrobeController(ApplicationDbContext db) : Controller
{
    // Maximum aantal kledingstukken dat vergeleken wordt.
    private const int MaxWardrobeSize = 2000;

    // POST: /LensWardrobe/Compare
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(16384)]
    public async Task<IActionResult> Compare(
        [FromBody] List<WardrobeReference>? references,
        CancellationToken ct)
    {
        // Validatie van de invoer: 1 tot 8 referenties met beperkte lengtes.
        if (!ModelState.IsValid ||
            references is not { Count: > 0 and <= 8 } ||
            references.Any(r =>
                r is null ||
                string.IsNullOrWhiteSpace(r.Name) ||
                r.Name.Length > 100 ||
                (r.Color?.Length ?? 0) > 60 ||
                (r.SearchQuery?.Length ?? 0) > 160))
        {
            return BadRequest();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        // Filtert eerst op eigenaar: ook beheerders krijgen
        // uitsluitend hun eigen kleding te zien.
        // Met Select worden enkel de nodige velden opgehaald (projectie).
        var wardrobe = await db.ClothingItems
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Id)
            .Select(c => new WardrobePiece(
                c.Id,
                c.Name,
                c.Color,
                c.Category == null ? "" : c.Category.Name,
                c.ImageUrl != null && c.ImageUrl != ""))
            .Take(MaxWardrobeSize + 1)
            .ToListAsync(ct);

        // Te grote kledingkast: de vergelijking wordt niet uitgevoerd.
        if (wardrobe.Count > MaxWardrobeSize)
        {
            return StatusCode(422);
        }

        // Vergelijkt elke herkende referentie met de kledingkast
        // en zet het resultaat om naar een JSON-vriendelijk formaat.
        var groups = references
            .Select((reference, index) =>
                LensWardrobeMatcher.Compare(index, reference, wardrobe))
            .Select(group => new
            {
                group.Index,
                group.Status,
                candidates = group.Candidates.Select(candidate => new
                {
                    candidate.Piece.Name,
                    candidate.Piece.Color,
                    candidate.Similar,
                    detailsUrl = Url.Action(
                        "Details", "ClothingItems",
                        new { id = candidate.Piece.Id }),
                    photoUrl = candidate.Piece.HasPhoto
                        ? Url.Action(
                            "Photo", "ClothingItems",
                            new { id = candidate.Piece.Id })
                        : null
                })
            });

        return Json(new { wardrobeCount = wardrobe.Count, groups });
    }
}
