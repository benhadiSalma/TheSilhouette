using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;

namespace TheSilhouette.Controllers
{
    [Authorize(Roles = "Admin,Moderator,Member")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CategoriesController> _logger;

        // Beschermt de standaardcategorieën uit de databankseeding.
        // Internal zodat de API dezelfde regels kan gebruiken.
        internal static readonly HashSet<string> DefaultCategories =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "Tops",
                "Broeken",
                "Jurken",
                "Rokken",
                "Jassen",
                "Truien",
                "Schoenen",
                "Tassen",
                "Accessoires",
                "Sportkleding",
                "Formele kleding",
                "Hoofddeksels"
            };

        // Dependency injection.
        public CategoriesController(
            ApplicationDbContext context,
            ILogger<CategoriesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // READ: haalt alle categorieën alfabetisch op.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        // READ: toont de details van één categorie.
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // CREATE: toont het formulier.
        [HttpGet]
        [Authorize(Roles = "Admin,Moderator")]
        public IActionResult Create()
        {
            return View(new Category());
        }

        // CREATE: voegt een nieuwe categorie toe.
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Description")] Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            if (await NameExistsAsync(category.Name))
            {
                ModelState.AddModelError(
                    nameof(Category.Name),
                    "Deze categorie bestaat al.");

                return View(category);
            }

            try
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} werd aangemaakt.",
                    category.Id);

                TempData["CategorySuccess"] =
                    "De categorie werd toegevoegd.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het toevoegen van een categorie.");

                ModelState.AddModelError(
                    string.Empty,
                    "De categorie kon niet worden opgeslagen.");

                return View(category);
            }
        }

        // UPDATE: toont het wijzigingsformulier.
        [HttpGet]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            ViewData["IsDefaultCategory"] =
                DefaultCategories.Contains(category.Name);

            return View(category);
        }

        // UPDATE: slaat de wijzigingen op.
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Name,Description")] Category input)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            input.Id = id;

            bool isDefault =
                DefaultCategories.Contains(category.Name);

            ViewData["IsDefaultCategory"] = isDefault;

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            input.Name = input.Name.Trim();
            input.Description = input.Description?.Trim();

            // De naam van een standaardcategorie blijft behouden.
            if (isDefault && input.Name != category.Name)
            {
                ModelState.AddModelError(
                    nameof(Category.Name),
                    "De naam van een standaardcategorie kan niet worden gewijzigd.");

                return View(input);
            }

            if (await NameExistsAsync(input.Name, id))
            {
                ModelState.AddModelError(
                    nameof(Category.Name),
                    "Deze categorie bestaat al.");

                return View(input);
            }

            // Enkel toegestane eigenschappen worden aangepast.
            category.Name = input.Name;
            category.Description = input.Description;

            try
            {
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} werd gewijzigd.", id);

                TempData["CategorySuccess"] =
                    "De categorie werd gewijzigd.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het wijzigen van een categorie.");

                ModelState.AddModelError(
                    string.Empty,
                    "De wijzigingen konden niet worden opgeslagen.");

                return View(input);
            }
        }

        // DELETE: toont de bevestigingspagina.
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            ViewData["DeleteReason"] =
                await GetDeleteReasonAsync(category);

            return View(category);
        }

        // DELETE: verwijdert de categorie indien toegestaan.
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            var reason = await GetDeleteReasonAsync(category);

            if (reason != null)
            {
                TempData["CategoryError"] = reason;

                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} werd verwijderd.", id);

                TempData["CategorySuccess"] =
                    "De categorie werd verwijderd.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van een categorie.");

                TempData["CategoryError"] =
                    "De categorie kon niet worden verwijderd.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Controleert of een categorienaam al bestaat.
        private async Task<bool> NameExistsAsync(
            string name, int? excludedId = null)
        {
            string normalizedName = name.ToUpper();

            return await _context.Categories.AnyAsync(c =>
                c.Name.ToUpper() == normalizedName &&
                (!excludedId.HasValue || c.Id != excludedId.Value));
        }

        // Controleert of een categorie veilig verwijderd kan worden.
        private async Task<string?> GetDeleteReasonAsync(
            Category category)
        {
            if (DefaultCategories.Contains(category.Name))
            {
                return "Een standaardcategorie kan niet worden verwijderd.";
            }

            bool hasClothing = await _context.ClothingItems
                .AnyAsync(c => c.CategoryId == category.Id);

            if (hasClothing)
            {
                return "Deze categorie bevat nog kledingstukken.";
            }

            return null;
        }
    }
}