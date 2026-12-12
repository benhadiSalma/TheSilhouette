using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Controllers.Api
{
    [ApiController]
    [Route("api/outfits")]
    [Authorize(Policy = "ApiAccess")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public class OutfitsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OutfitsApiController> _logger;

        public OutfitsApiController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<OutfitsApiController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Beperkt de outfits tot de aangemelde gebruiker.
        private IQueryable<Outfit> OwnOutfits()
        {
            string? userId = _userManager.GetUserId(User);

            return _context.Outfits
                .Where(o => userId != null &&
                            o.UserId == userId);
        }

        // Beperkt de kledingstukken tot de aangemelde gebruiker.
        private IQueryable<ClothingItem> OwnClothing()
        {
            string? userId = _userManager.GetUserId(User);

            return _context.ClothingItems
                .Where(c => userId != null &&
                            c.UserId == userId);
        }

        // Laadt outfits met hun gekoppelde kledingstukken.
        private IQueryable<Outfit> OutfitQuery()
        {
            return OwnOutfits()
                .AsNoTracking()
                .Include(o => o.OutfitItems)
                .ThenInclude(oi => oi.ClothingItem)
                .ThenInclude(c => c!.Category);
        }

        // Zet een outfit om naar een veilig DTO.
        private OutfitDto ToDto(Outfit outfit)
        {
            return new OutfitDto
            {
                Id = outfit.Id,
                Name = outfit.Name,
                Description = outfit.Description,
                Occasion = outfit.Occasion,
                IsFavorite = outfit.IsFavorite,
                CreatedAt = outfit.CreatedAt,

                ClothingItems = outfit.OutfitItems
                    .Where(oi => oi.ClothingItem != null &&
                        oi.ClothingItem.UserId == outfit.UserId)
                    .OrderBy(oi => oi.ClothingItemId)
                    .Select(oi => new OutfitClothingDto
                    {
                        Id = oi.ClothingItemId,
                        Name = oi.ClothingItem!.Name,
                        Color = oi.ClothingItem.Color,
                        CategoryName =
                            oi.ClothingItem.Category?.Name,

                        PhotoUrl = string.IsNullOrEmpty(
                            oi.ClothingItem.ImageUrl)
                            ? null
                            : $"{Request.PathBase}/api/clothing/{oi.ClothingItemId}/photo"
                    })
                    .ToList()
            };
        }

        // GET: api/outfits
        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? search,
            bool favoritesOnly = false)
        {
            var query = OutfitQuery();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(o =>
                    o.Name.Contains(search) ||
                    (o.Occasion != null &&
                     o.Occasion.Contains(search)));
            }

            if (favoritesOnly)
            {
                query = query.Where(o => o.IsFavorite);
            }

            var outfits = await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return Ok(outfits.Select(ToDto).ToList());
        }

        // GET: api/outfits/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var outfit = await OutfitQuery()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            return Ok(ToDto(outfit));
        }

        // POST: api/outfits
        [HttpPost]
        public async Task<IActionResult> Create(
            OutfitInputDto input)
        {
            string? userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized();
            }

            var outfit = new Outfit
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await SaveOutfitAsync(
                outfit, input, true);
        }

        // PUT: api/outfits/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, OutfitInputDto input)
        {
            var outfit = await OwnOutfits()
                .Include(o => o.OutfitItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            return await SaveOutfitAsync(
                outfit, input, false);
        }

        // PATCH: api/outfits/1/favorite
        [HttpPatch("{id:int}/favorite")]
        public async Task<IActionResult> SetFavorite(
            int id, FavoriteInputDto input)
        {
            var outfit = await OwnOutfits()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            if (!input.IsFavorite.HasValue)
            {
                return BadRequest(new
                {
                    message = "Geef een geldige favorietenstatus op."
                });
            }

            outfit.IsFavorite = input.IsFavorite.Value;

            try
            {
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    id = outfit.Id,
                    isFavorite = outfit.IsFavorite
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het aanpassen van favorieten.");

                return Problem(
                    title: "De favorietenstatus kon niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // DELETE: api/outfits/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var outfit = await OwnOutfits()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            try
            {
                _context.Outfits.Remove(outfit);

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Outfit {OutfitId} verwijderd via API.",
                    id);

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van een outfit.");

                return Problem(
                    title: "De outfit kon niet worden verwijderd.",
                    statusCode: 500);
            }
        }

        // Gedeelde logica voor het aanmaken en wijzigen.
        private async Task<IActionResult> SaveOutfitAsync(
            Outfit outfit,
            OutfitInputDto input,
            bool isNew)
        {
            var selectedIds = input.ClothingItemIds
                .Distinct()
                .ToList();

            if (selectedIds.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Selecteer minstens één kledingstuk."
                });
            }

            // Controleert of alle kledingstukken eigendom
            // zijn van de aangemelde gebruiker.
            var allowedIds = await OwnClothing()
                .Where(c => selectedIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            if (allowedIds.Count != selectedIds.Count)
            {
                return BadRequest(new
                {
                    message = "Een geselecteerd kledingstuk is niet beschikbaar."
                });
            }

            // Past enkel de toegestane eigenschappen aan.
            outfit.Name = input.Name.Trim();
            outfit.Description = input.Description?.Trim();
            outfit.Occasion = input.Occasion?.Trim();
            outfit.IsFavorite = input.IsFavorite;

            try
            {
                if (isNew)
                {
                    _context.Outfits.Add(outfit);
                }

                var existingIds = outfit.OutfitItems
                    .Select(oi => oi.ClothingItemId)
                    .ToHashSet();

                // Verwijdert overbodige koppelingen.
                var removedItems = outfit.OutfitItems
                    .Where(oi =>
                        !selectedIds.Contains(oi.ClothingItemId))
                    .ToList();

                _context.OutfitItems.RemoveRange(removedItems);

                // Voegt nieuwe koppelingen toe.
                foreach (int clothingId in selectedIds)
                {
                    if (!existingIds.Contains(clothingId))
                    {
                        _context.OutfitItems.Add(new OutfitItem
                        {
                            Outfit = outfit,
                            ClothingItemId = clothingId
                        });
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Outfit {OutfitId} opgeslagen via API.",
                    outfit.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het opslaan van een outfit.");

                return Problem(
                    title: "De outfit kon niet worden opgeslagen.",
                    statusCode: 500);
            }

            // Haalt de opgeslagen outfit met alle kleding op.
            var savedOutfit = await OutfitQuery()
                .FirstOrDefaultAsync(o => o.Id == outfit.Id);

            if (savedOutfit == null)
            {
                return NotFound();
            }

            var result = ToDto(savedOutfit);

            if (isNew)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = outfit.Id },
                    result);
            }

            return Ok(result);
        }
    }
}