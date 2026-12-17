using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.ViewModels;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers
{
    [Authorize(Roles = "Admin,Moderator,Member")]
    public class ClothingItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ClothingImageService _imageService;
        private readonly ILogger<ClothingItemsController> _logger;

        public ClothingItemsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ClothingImageService imageService,
            ILogger<ClothingItemsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _imageService = imageService;
            _logger = logger;
        }

        // Beperkt alle zoekopdrachten tot de aangemelde gebruiker.
        private IQueryable<ClothingItem> OwnItems()
        {
            string? userId = _userManager.GetUserId(User);

            return _context.ClothingItems
                .Where(c => userId != null && c.UserId == userId);
        }

        // READ: toont de persoonlijke kledingkast.
        // READ: toont de kledingkast en ondersteunt AJAX-filters.
[HttpGet]
[ResponseCache(
    NoStore = true,
    Location = ResponseCacheLocation.None)]
public async Task<IActionResult> Index(
    string? search, int? categoryId, bool favoritesOnly = false)
{
    var query = OwnItems()
        .AsNoTracking()
        .Include(c => c.Category)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        search = search.Trim();

        query = query.Where(c =>
            c.Name.Contains(search) ||
            c.Color.Contains(search) ||
            (c.Brand != null &&
             c.Brand.Contains(search)));
    }

    if (categoryId.HasValue)
    {
        query = query.Where(c =>
            c.CategoryId == categoryId.Value);
    }

    // Toont enkel favoriete kledingstukken indien gevraagd.
    if (favoritesOnly)
    {
        query = query.Where(c => c.IsFavorite);
    }

    var items = await query
        .OrderByDescending(c => c.CreatedAt)
        .ToListAsync();

    // Geeft enkel de resultaten terug bij een AJAX-aanvraag.
    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
    {
        return PartialView("_ClothingResults", items);
    }

    await LoadCategoriesAsync(categoryId);

    ViewBag.Search = search;
    ViewBag.FavoritesOnly = favoritesOnly;

    return View(items);
}

        // READ: toont één eigen kledingstuk.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var item = await OwnItems()
                .AsNoTracking()
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            return item == null ? NotFound() : View(item);
        }

        // Toont een privéafbeelding na controle van de eigenaar.
        [HttpGet]
        [ResponseCache(NoStore = true,
            Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Photo(int id)
        {
            var item = await OwnItems()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var path = _imageService.GetPath(item.ImageUrl);

            if (path == null)
            {
                return NotFound();
            }

            string contentType =
                Path.GetExtension(path) == ".png"
                ? "image/png"
                : "image/jpeg";

            Response.Headers["X-Content-Type-Options"] =
                "nosniff";

            return PhysicalFile(path, contentType);
        }

        // CREATE: toont het invoerformulier.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();

            return View(new ClothingItemFormViewModel());
        }

        // CREATE: bewaart een nieuw kledingstuk.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            ClothingItemFormViewModel input)
        {
            string? userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var item = new ClothingItem
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await SaveItemAsync(input, item, true);
        }

        // UPDATE: toont het wijzigingsformulier.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await OwnItems()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var input = new ClothingItemFormViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Color = item.Color,
                Brand = item.Brand,
                Size = item.Size,
                Season = item.Season,
                Style = item.Style,
                IsFavorite = item.IsFavorite,
                CategoryId = item.CategoryId
            };

            ViewBag.HasImage =
                !string.IsNullOrEmpty(item.ImageUrl);

            await LoadCategoriesAsync(item.CategoryId);

            return View(input);
        }

        // UPDATE: wijzigt enkel kleding van de eigenaar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Edit(
            int id, ClothingItemFormViewModel input)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return await SaveItemAsync(input, item, false);
        }

        // DELETE: vraagt bevestiging aan de gebruiker.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await OwnItems()
                .AsNoTracking()
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            return item == null ? NotFound() : View(item);
        }

        // DELETE: verwijdert het eigen kledingstuk.
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            string? oldImage = item.ImageUrl;

            try
            {
                _context.ClothingItems.Remove(item);

                await _context.SaveChangesAsync();

                _imageService.Delete(oldImage);

                TempData["ClothingSuccess"] =
                    "Het kledingstuk werd verwijderd.";

                _logger.LogInformation(
                    "Kledingstuk {ItemId} werd verwijderd.", id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen.");

                TempData["ClothingError"] =
                    "Het kledingstuk kon niet worden verwijderd.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Wijzigt de favorietenstatus via AJAX of een gewone POST-aanvraag.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(
            int id,
            [FromServices] IStringLocalizer<SharedResource> localizer)
        {
            bool isAjax =
                Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            // Enkel kleding van de aangemelde gebruiker.
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            item.IsFavorite = !item.IsFavorite;

            try
            {
                await _context.SaveChangesAsync();

                string message = item.IsFavorite
                    ? localizer["ClothingFavoriteAdded"].Value
                    : localizer["ClothingFavoriteRemoved"].Value;

                _logger.LogInformation(
                    "Favorietenstatus van kledingstuk {ItemId} gewijzigd.",
                    item.Id);

                if (isAjax)
                {
                    return Json(new
                    {
                        id = item.Id,
                        isFavorite = item.IsFavorite,
                        message
                    });
                }

                TempData["ClothingSuccess"] = message;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "De favorietenstatus kon niet worden aangepast.");

                string message = localizer["FavoriteError"].Value;

                if (isAjax)
                {
                    return StatusCode(500, new { message });
                }

                TempData["ClothingError"] = message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Gedeelde logica voor het aanmaken en wijzigen.
        private async Task<IActionResult> SaveItemAsync(
            ClothingItemFormViewModel input,
            ClothingItem item,
            bool isNew)
        {
            input.Id = item.Id;

            string viewName = isNew
                ? nameof(Create)
                : nameof(Edit);

            await LoadCategoriesAsync(input.CategoryId);

            ViewBag.HasImage =
                !string.IsNullOrEmpty(item.ImageUrl);

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == input.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(input.CategoryId),
                    "Deze categorie bestaat niet.");
            }

            if (!ModelState.IsValid)
            {
                return View(viewName, input);
            }

            string? oldImage = item.ImageUrl;
            string? newImage = null;

            try
            {
                if (input.Image != null)
                {
                    newImage = await _imageService
                        .SaveAsync(input.Image);
                }

                // Enkel toegestane gegevens worden gewijzigd.
                item.Name = input.Name.Trim();
                item.Description = input.Description?.Trim();
                item.Color = input.Color.Trim();
                item.Brand = input.Brand?.Trim();
                item.Size = input.Size?.Trim();
                item.Season = input.Season;
                item.Style = string.IsNullOrWhiteSpace(input.Style)
                    ? null
                    : input.Style;
                item.IsFavorite = input.IsFavorite;
                item.CategoryId = input.CategoryId;

                if (newImage != null)
                {
                    item.ImageUrl = newImage;
                }

                if (isNew)
                {
                    _context.ClothingItems.Add(item);
                }

                await _context.SaveChangesAsync();
            }
            catch (InvalidDataException ex)
            {
                ModelState.AddModelError(
                    nameof(input.Image), ex.Message);

                return View(viewName, input);
            }
            catch (Exception ex)
                when (ex is DbUpdateException
                    or IOException
                    or UnauthorizedAccessException)
            {
                _imageService.Delete(newImage);

                _logger.LogError(
                    ex, "Fout bij het opslaan van kleding.");

                ModelState.AddModelError(
                    string.Empty,
                    "Het kledingstuk kon niet worden opgeslagen.");

                return View(viewName, input);
            }

            // Verwijdert de oude foto pas na het opslaan.
            if (newImage != null)
            {
                _imageService.Delete(oldImage);
            }

            TempData["ClothingSuccess"] = isNew
                ? "Het kledingstuk werd toegevoegd."
                : "Het kledingstuk werd gewijzigd.";

            _logger.LogInformation(
                "Kledingstuk {ItemId} werd opgeslagen.",
                item.Id);

            return RedirectToAction(nameof(Index));
        }

        // Laadt de categorieën voor de selectielijst.
        private async Task LoadCategoriesAsync(
            int? selectedId = null)
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Categories = new SelectList(
                categories, "Id", "Name", selectedId);
        }
    }
}