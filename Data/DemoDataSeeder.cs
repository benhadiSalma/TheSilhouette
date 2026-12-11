using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Models;

namespace TheSilhouette.Data
{
    // Initialiseert fictieve testgegevens voor de ontwikkelomgeving.
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var environment = services
                .GetRequiredService<IWebHostEnvironment>();

            var configuration = services
                .GetRequiredService<IConfiguration>();

            var logger = services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(DemoDataSeeder));

            // Demogebruikers mogen niet in productie worden aangemaakt.
            if (!environment.IsDevelopment() ||
                !configuration.GetValue<bool>("DemoSeed:Enabled"))
            {
                return;
            }

            var context = services
                .GetRequiredService<ApplicationDbContext>();

            var userManager = services
                .GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Moderator", "Member" };

            foreach (var role in roles)
            {
                var user = await SeedUserAsync(
                    context,
                    userManager,
                    configuration,
                    role);

                await SeedWardrobeAsync(context, user.Id);

                logger.LogInformation(
                    "Demogegevens voor {Role} gecontroleerd.", role);
            }

            logger.LogInformation("Demoseeding voltooid.");
        }

        // Maakt een fictieve gebruiker met een specifieke rol aan.
        private static async Task<ApplicationUser> SeedUserAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            string role)
        {
            string id = $"demo-{role.ToLowerInvariant()}";
            string email = $"{role.ToLowerInvariant()}@thesilhouette.test";

            var user = await userManager.FindByIdAsync(id);

            // Bestaande gebruikers en hun rollen blijven behouden.
            if (user != null)
            {
                return user;
            }

            // Voorkomt dat een bestaand account verhoogde rechten krijgt.
            if (await userManager.FindByEmailAsync(email) != null)
            {
                throw new InvalidOperationException(
                    $"Het demo-e-mailadres {email} is al in gebruik.");
            }

            string? password =
                configuration[$"DemoSeed:{role}Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Het demowachtwoord voor {role} ontbreekt.");
            }

            user = new ApplicationUser
            {
                Id = id,
                UserName = email,
                Email = email,
                FirstName = role,
                LastName = "Demo",
                PreferredLanguage = "nl",
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            // Gebruiker en rol worden samen opgeslagen.
            await using var transaction =
                await context.Database.BeginTransactionAsync();

            var createResult =
                await userManager.CreateAsync(user, password);

            EnsureSucceeded(createResult);

            var roleResult =
                await userManager.AddToRoleAsync(user, role);

            EnsureSucceeded(roleResult);

            await transaction.CommitAsync();

            return user;
        }

        // Controleert het resultaat van een Identity-bewerking.
        private static void EnsureSucceeded(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(errors);
            }
        }

        // Voegt ontbrekende kledingstukken en outfits toe.
        private static async Task SeedWardrobeAsync(
            ApplicationDbContext context,
            string userId)
        {
            var items = new[]
            {
                (Name: "Witte blouse",
                 Color: "Wit",
                 Category: "Tops",
                 Season: "Lente"),

                (Name: "Zwarte broek",
                 Color: "Zwart",
                 Category: "Broeken",
                 Season: "Alle seizoenen"),

                (Name: "Beige blazer",
                 Color: "Beige",
                 Category: "Jassen",
                 Season: "Herfst")
            };

            var clothingIds = new List<int>();

            foreach (var item in items)
            {
                // Zoekt de juiste categorie via LINQ.
                var categoryId = await context.Categories
                    .Where(c => c.Name == item.Category)
                    .Select(c => c.Id)
                    .SingleAsync();

                var clothing = await context.ClothingItems
                    .FirstOrDefaultAsync(c =>
                        c.UserId == userId &&
                        c.Name == item.Name);

                if (clothing == null)
                {
                    clothing = new ClothingItem
                    {
                        Name = item.Name,
                        Color = item.Color,
                        Season = item.Season,
                        CategoryId = categoryId,
                        UserId = userId
                    };

                    context.ClothingItems.Add(clothing);
                    await context.SaveChangesAsync();
                }

                clothingIds.Add(clothing.Id);
            }

            await SeedOutfitAsync(
                context,
                userId,
                "Casual outfit",
                "Dagelijks",
                false,
                new[] { clothingIds[0], clothingIds[1] });

            await SeedOutfitAsync(
                context,
                userId,
                "Elegante outfit",
                "Werk",
                true,
                clothingIds.ToArray());
        }

        // Maakt een outfit en de bijbehorende koppelingen aan.
        private static async Task SeedOutfitAsync(
            ApplicationDbContext context,
            string userId,
            string name,
            string occasion,
            bool isFavorite,
            int[] clothingIds)
        {
            var outfit = await context.Outfits
                .FirstOrDefaultAsync(o =>
                    o.UserId == userId &&
                    o.Name == name);

            if (outfit == null)
            {
                outfit = new Outfit
                {
                    Name = name,
                    Occasion = occasion,
                    IsFavorite = isFavorite,
                    UserId = userId
                };

                context.Outfits.Add(outfit);
                await context.SaveChangesAsync();
            }

            foreach (var clothingId in clothingIds)
            {
                bool exists = await context.OutfitItems
                    .AnyAsync(oi =>
                        oi.OutfitId == outfit.Id &&
                        oi.ClothingItemId == clothingId);

                if (!exists)
                {
                    context.OutfitItems.Add(new OutfitItem
                    {
                        OutfitId = outfit.Id,
                        ClothingItemId = clothingId
                    });
                }
            }

            await context.SaveChangesAsync();
        }
    }
}