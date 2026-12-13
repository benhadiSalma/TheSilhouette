using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.ViewModels;

namespace TheSilhouette.Controllers
{
    [Authorize(Roles = "Admin,Moderator,Member")]
    public class OutfitsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<OutfitsController> _logger;

        public OutfitsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<OutfitsController> logger)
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
                .Where(o => userId != null && o.UserId == userId);
        }

        // Beperkt de kledingstukken tot de aangemelde gebruiker.
        private IQueryable<ClothingItem> OwnClothing()
        {
            string? userId = _userManager.GetUserId(User);

            return _context.ClothingItems
                .Where(c => userId != null && c.UserId == userId);
        }

        // READ: toont de persoonlijke outfits.
        [HttpGet]
        public async Task<IActionResult> Index(
            string? search, bool favoritesOnly = false)
        {
            var query = OwnOutfits()
                .AsNoTracking()
                .Include(o => o.OutfitItems)
                .ThenInclude(oi => oi.ClothingItem)
                .AsQueryable();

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

            ViewBag.Search = search;
            ViewBag.FavoritesOnly = favoritesOnly;

            var outfits = await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(outfits);
        }

        // READ: toont de details van een eigen outfit.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var outfit = await OwnOutfits()
                .AsNoTracking()
                .Include(o => o.OutfitItems)
                .ThenInclude(oi => oi.ClothingItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            return outfit == null
                ? NotFound()
                : View(outfit);
        }

        // CREATE: toont het formulier.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadClothingAsync();

            return View(new OutfitFormViewModel());
        }

        // CREATE: maakt een nieuwe outfit aan.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            OutfitFormViewModel input)
        {
            string? userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var outfit = new Outfit
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await SaveOutfitAsync(input, outfit, true);
        }

        // UPDATE: laadt een bestaande outfit.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var outfit = await OwnOutfits()
                .AsNoTracking()
                .Include(o => o.OutfitItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            var input = new OutfitFormViewModel
            {
                Id = outfit.Id,
                Name = outfit.Name,
                Description = outfit.Description,
                Occasion = outfit.Occasion,
                IsFavorite = outfit.IsFavorite,

                ClothingItemIds = outfit.OutfitItems
                    .Select(oi => oi.ClothingItemId)
                    .ToList()
            };

            await LoadClothingAsync();

            return View(input);
        }

        // UPDATE: past een bestaande outfit aan.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, OutfitFormViewModel input)
        {
            var outfit = await OwnOutfits()
                .Include(o => o.OutfitItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            return await SaveOutfitAsync(input, outfit, false);
        }

        // Wijzigt de favorietenstatus.
        // Wijzigt de favorietenstatus via AJAX of een gewone POST-aanvraag.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            bool isAjax =
                Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            var outfit = await OwnOutfits()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (outfit == null)
            {
                return NotFound();
            }

            outfit.IsFavorite = !outfit.IsFavorite;

            try
            {
                await _context.SaveChangesAsync();

                string message = outfit.IsFavorite
                    ? "Outfit toegevoegd aan favorieten."
                    : "Outfit verwijderd uit favorieten.";

                _logger.LogInformation(
                    "Favorietenstatus van outfit {OutfitId} gewijzigd.",
                    outfit.Id);

                // Geeft JSON terug bij een AJAX-aanvraag.
                if (isAjax)
                {
                    return Json(new
                    {
                        id = outfit.Id,
                        isFavorite = outfit.IsFavorite,
                        message
                    });
                }

                // Ondersteunt ook gebruikers zonder JavaScript.
                TempData["OutfitSuccess"] = message;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "De favorietenstatus kon niet worden aangepast.");

                if (isAjax)
                {
                    return StatusCode(500, new
                    {
                        message = "De favorietenstatus kon niet worden opgeslagen."
                    });
                }

                TempData["OutfitError"] =
                    "De favorietenstatus kon niet worden opgeslagen.";
            }

            return RedirectToAction(nameof(Index));
        }
        // DELETE: toont de bevestigingspagina.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var outfit = await OwnOutfits()
                .AsNoTracking()
                .Include(o => o.OutfitItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            return outfit == null
                ? NotFound()
                : View(outfit);
        }

        // DELETE: verwijdert enkel de eigen outfit.
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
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

                TempData["OutfitSuccess"] =
                    "De outfit werd verwijderd.";

                _logger.LogInformation(
                    "Outfit {OutfitId} werd verwijderd.", id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van een outfit.");

                TempData["OutfitError"] =
                    "De outfit kon niet worden verwijderd.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Gedeelde logica voor het opslaan van een outfit.
        private async Task<IActionResult> SaveOutfitAsync(
            OutfitFormViewModel input,
            Outfit outfit,
            bool isNew)
        {
            input.Id = outfit.Id;

            string viewName = isNew
                ? nameof(Create)
                : nameof(Edit);

            var availableItems = await OwnClothing()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.AvailableClothing = availableItems;

            var selectedIds = (input.ClothingItemIds ?? new List<int>())
                .Distinct()
                .ToList();

            input.ClothingItemIds = selectedIds;

            var allowedIds = availableItems
                .Select(c => c.Id)
                .ToHashSet();

            if (selectedIds.Count == 0)
            {
                ModelState.AddModelError(
                    nameof(input.ClothingItemIds),
                    "Selecteer minstens één kledingstuk.");
            }

            // Controleert of alle geselecteerde kledingstukken
            // werkelijk van de aangemelde gebruiker zijn.
            if (selectedIds.Any(id => !allowedIds.Contains(id)))
            {
                ModelState.AddModelError(
                    nameof(input.ClothingItemIds),
                    "Een geselecteerd kledingstuk is niet beschikbaar.");
            }

            if (!ModelState.IsValid)
            {
                return View(viewName, input);
            }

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

                // Bepaalt welke bestaande koppelingen behouden blijven.
                var existingIds = outfit.OutfitItems
                    .Select(oi => oi.ClothingItemId)
                    .ToHashSet();

                // Verwijdert enkel koppelingen die niet meer gekozen zijn.
                var removedItems = outfit.OutfitItems
                    .Where(oi => !selectedIds.Contains(oi.ClothingItemId))
                    .ToList();

                _context.OutfitItems.RemoveRange(removedItems);

                // Voegt de nieuwe koppelingen toe.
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

                // Slaat de outfit en de koppelingen samen op.
                await _context.SaveChangesAsync();

                TempData["OutfitSuccess"] = isNew
                    ? "De outfit werd toegevoegd."
                    : "De outfit werd gewijzigd.";

                _logger.LogInformation(
                    "Outfit {OutfitId} werd opgeslagen.",
                    outfit.Id);

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het opslaan van een outfit.");

                ModelState.AddModelError(
                    string.Empty,
                    "De outfit kon niet worden opgeslagen.");

                return View(viewName, input);
            }
        }

        // Laadt enkel de kleding uit de persoonlijke garderobe.
        private async Task LoadClothingAsync()
        {
            ViewBag.AvailableClothing = await OwnClothing()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}