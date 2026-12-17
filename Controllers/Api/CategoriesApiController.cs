using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Controllers.Api
{
    [ApiController]
    [Route("api/categories")]
    [Authorize(Policy = "ApiAccess")]
    public class CategoriesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CategoriesApiController> _logger;

        // Dependency injection.
        public CategoriesApiController(
            ApplicationDbContext context,
            ILogger<CategoriesApiController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/categories/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // POST: api/categories
        // Zelfde regel als op de website: enkel Admin en Moderator.
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Create(CategoryInputDto input)
        {
            string name = input.Name.Trim();

            if (await NameExistsAsync(name))
            {
                return Conflict(new
                {
                    message = "Deze categorie bestaat al."
                });
            }

            var category = new Category
            {
                Name = name,
                Description = input.Description?.Trim()
            };

            try
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} aangemaakt via API.",
                    category.Id);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = category.Id },
                    ToDto(category));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het aanmaken van een categorie via API.");

                return Problem(
                    title: "De categorie kon niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // PUT: api/categories/1
        // Zelfde regel als op de website: enkel Admin en Moderator.
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Update(
            int id, CategoryInputDto input)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            string name = input.Name.Trim();

            // De naam van een standaardcategorie blijft behouden.
            if (CategoriesController.DefaultCategories
                    .Contains(category.Name) &&
                name != category.Name)
            {
                return BadRequest(new
                {
                    message = "De naam van een standaardcategorie kan niet worden gewijzigd."
                });
            }

            if (await NameExistsAsync(name, id))
            {
                return Conflict(new
                {
                    message = "Deze categorie bestaat al."
                });
            }

            category.Name = name;
            category.Description = input.Description?.Trim();

            try
            {
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} gewijzigd via API.", id);

                return Ok(ToDto(category));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het wijzigen van een categorie via API.");

                return Problem(
                    title: "De wijzigingen konden niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // DELETE: api/categories/1
        // Zelfde regel als op de website: enkel Admin.
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            // Standaardcategorieën mogen niet verwijderd worden.
            if (CategoriesController.DefaultCategories
                    .Contains(category.Name))
            {
                return BadRequest(new
                {
                    message = "Een standaardcategorie kan niet worden verwijderd."
                });
            }

            // Een categorie met kleding blijft behouden.
            bool hasClothing = await _context.ClothingItems
                .AnyAsync(c => c.CategoryId == id);

            if (hasClothing)
            {
                return Conflict(new
                {
                    message = "Deze categorie bevat nog kledingstukken."
                });
            }

            try
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Categorie {CategoryId} verwijderd via API.", id);

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van een categorie via API.");

                return Problem(
                    title: "De categorie kon niet worden verwijderd.",
                    statusCode: 500);
            }
        }

        // Controleert of een categorienaam al bestaat (hoofdletterongevoelig).
        private async Task<bool> NameExistsAsync(
            string name, int? excludedId = null)
        {
            string normalizedName = name.ToUpper();

            return await _context.Categories.AnyAsync(c =>
                c.Name.ToUpper() == normalizedName &&
                (!excludedId.HasValue || c.Id != excludedId.Value));
        }

        // Zet een categorie om naar een DTO.
        private static CategoryDto ToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }
    }
}