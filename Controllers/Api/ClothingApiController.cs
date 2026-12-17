using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Models.DTOs;
using TheSilhouette.Services;

namespace TheSilhouette.Controllers.Api
{
    [ApiController]
    [Route("api/clothing")]
    [Authorize(Policy = "ApiAccess")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public class ClothingApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ClothingImageService _imageService;
        private readonly ILogger<ClothingApiController> _logger;

        public ClothingApiController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ClothingImageService imageService,
            ILogger<ClothingApiController> logger)
        {
            _context = context;
            _userManager = userManager;
            _imageService = imageService;
            _logger = logger;
        }

        // Beperkt de gegevens tot de aangemelde gebruiker.
        private IQueryable<ClothingItem> OwnItems()
        {
            string? userId = _userManager.GetUserId(User);

            return _context.ClothingItems
                .Where(c => userId != null &&
                            c.UserId == userId);
        }

        // Zet een databankentiteit om naar een veilig DTO.
        private ClothingDto ToDto(
            ClothingItem item,
            string? categoryName)
        {
            return new ClothingDto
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
                CategoryId = item.CategoryId,
                CategoryName = categoryName,
                CreatedAt = item.CreatedAt,

                PhotoUrl = string.IsNullOrEmpty(item.ImageUrl)
                    ? null
                    : Url.Action(
                        nameof(Photo),
                        new { id = item.Id })
            };
        }

        // GET: api/clothing
        [HttpGet]
        public async Task<IActionResult> GetAll(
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

            // Filtert optioneel op favoriete kledingstukken.
            if (favoritesOnly)
            {
                query = query.Where(c => c.IsFavorite);
            }

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var result = items
                .Select(c => ToDto(c, c.Category?.Name))
                .ToList();

            return Ok(result);
        }

        // GET: api/clothing/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await OwnItems()
                .AsNoTracking()
                .Include(c => c.Category)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(ToDto(item, item.Category?.Name));
        }

        // POST: api/clothing
        [HttpPost]
        public async Task<IActionResult> Create(
            ClothingInputDto input)
        {
            string? userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Unauthorized();
            }

            var categoryName = await _context.Categories
                .Where(c => c.Id == input.CategoryId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            if (categoryName == null)
            {
                return BadRequest(new
                {
                    message = "Deze categorie bestaat niet."
                });
            }

            var item = new ClothingItem
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            ApplyInput(item, input);

            try
            {
                _context.ClothingItems.Add(item);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Kledingstuk {ItemId} aangemaakt via API.",
                    item.Id);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = item.Id },
                    ToDto(item, categoryName));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het aanmaken van kleding via API.");

                return Problem(
                    title: "Het kledingstuk kon niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // PUT: api/clothing/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, ClothingInputDto input)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var categoryName = await _context.Categories
                .Where(c => c.Id == input.CategoryId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            if (categoryName == null)
            {
                return BadRequest(new
                {
                    message = "Deze categorie bestaat niet."
                });
            }

            ApplyInput(item, input);

            try
            {
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Kledingstuk {ItemId} gewijzigd via API.",
                    item.Id);

                return Ok(ToDto(item, categoryName));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het wijzigen van kleding via API.");

                return Problem(
                    title: "De wijzigingen konden niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // PATCH: api/clothing/1/favorite
        // Wijzigt enkel de favorietenstatus van een eigen kledingstuk.
        [HttpPatch("{id:int}/favorite")]
        public async Task<IActionResult> SetFavorite(
            int id, FavoriteInputDto input)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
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

            item.IsFavorite = input.IsFavorite.Value;

            try
            {
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    id = item.Id,
                    isFavorite = item.IsFavorite
                });
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het wijzigen van de favorietenstatus via API.");

                return Problem(
                    title: "De favorietenstatus kon niet worden opgeslagen.",
                    statusCode: 500);
            }
        }

        // DELETE: api/clothing/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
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

                _logger.LogInformation(
                    "Kledingstuk {ItemId} verwijderd via API.",
                    id);

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van kleding via API.");

                return Problem(
                    title: "Het kledingstuk kon niet worden verwijderd.",
                    statusCode: 500);
            }
        }

        // GET: api/clothing/1/photo
        [HttpGet("{id:int}/photo")]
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

        // POST: api/clothing/1/photo
        [HttpPost("{id:int}/photo")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadPhoto(
            int id, [FromForm] IFormFile image)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            if (image == null || image.Length == 0)
            {
                return BadRequest(new
                {
                    message = "Selecteer een afbeelding."
                });
            }

            string? oldImage = item.ImageUrl;
            string? newImage = null;

            try
            {
                newImage = await _imageService.SaveAsync(image);

                item.ImageUrl = newImage;

                await _context.SaveChangesAsync();
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
                when (ex is DbUpdateException
                    or IOException
                    or UnauthorizedAccessException)
            {
                _imageService.Delete(newImage);

                _logger.LogError(
                    ex, "Fout bij het uploaden van een afbeelding.");

                return Problem(
                    title: "De afbeelding kon niet worden opgeslagen.",
                    statusCode: 500);
            }

            // Verwijdert de oude foto na een geslaagde update.
            _imageService.Delete(oldImage);

            return Ok(new
            {
                message = "De afbeelding werd opgeslagen.",
                photoUrl = Url.Action(
                    nameof(Photo),
                    new { id = item.Id })
            });
        }

        // DELETE: api/clothing/1/photo
        [HttpDelete("{id:int}/photo")]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var item = await OwnItems()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            string? oldImage = item.ImageUrl;

            item.ImageUrl = null;

            try
            {
                await _context.SaveChangesAsync();

                _imageService.Delete(oldImage);

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex, "Fout bij het verwijderen van een afbeelding.");

                return Problem(
                    title: "De afbeelding kon niet worden verwijderd.",
                    statusCode: 500);
            }
        }

        // Past enkel de toegestane eigenschappen aan.
        private static void ApplyInput(
            ClothingItem item,
            ClothingInputDto input)
        {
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
        }
    }
}