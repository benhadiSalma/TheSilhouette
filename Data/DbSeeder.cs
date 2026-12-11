using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Models;

namespace TheSilhouette.Data
{
    // Initialiseert de databank met de noodzakelijke basisgegevens.
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services
                .GetRequiredService<ApplicationDbContext>();

            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole>>();

            var logger = services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(DbSeeder));

            logger.LogInformation("Databankseeding gestart.");

            await SeedRolesAsync(roleManager, logger);
            await SeedCategoriesAsync(context, logger);

            // Voegt optionele demogegevens toe in de ontwikkelomgeving.
            await DemoDataSeeder.SeedAsync(services);

            logger.LogInformation("Databankseeding voltooid.");
        }

        // Maakt ontbrekende gebruikersrollen aan.
        private static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager,
            ILogger logger)
        {
            string[] roles = { "Admin", "Moderator", "Member" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ",
                            result.Errors.Select(e => e.Description));

                        logger.LogError(
                            "Rol {Role} kon niet worden aangemaakt: {Errors}",
                            role, errors);

                        throw new InvalidOperationException(errors);
                    }

                    logger.LogInformation(
                        "Rol {Role} werd aangemaakt.", role);
                }
            }
        }

        // Voegt ontbrekende kledingcategorieën toe.
        private static async Task SeedCategoriesAsync(
            ApplicationDbContext context,
            ILogger logger)
        {
            var categories = new Category[]
            {
                new()
                {
                    Name = "Tops",
                    Description = "T-shirts, blouses en andere tops."
                },
                new()
                {
                    Name = "Broeken",
                    Description = "Jeans en andere broeken."
                },
                new()
                {
                    Name = "Jurken",
                    Description = "Casual en elegante jurken."
                },
                new()
                {
                    Name = "Rokken",
                    Description = "Korte en lange rokken."
                },
                new()
                {
                    Name = "Jassen",
                    Description = "Jassen en mantels."
                },
                new()
                {
                    Name = "Truien",
                    Description = "Truien en vesten."
                },
                new()
                {
                    Name = "Schoenen",
                    Description = "Sneakers, laarzen en andere schoenen."
                },
                new()
                {
                    Name = "Tassen",
                    Description = "Handtassen en andere tassen."
                },
                new()
                {
                    Name = "Accessoires",
                    Description = "Juwelen, riemen en sjaals."
                },
                new()
                {
                    Name = "Sportkleding",
                    Description = "Kleding voor sportactiviteiten."
                },
                new()
                {
                    Name = "Formele kleding",
                    Description = "Kleding voor formele gelegenheden."
                },
                new()
                {
                    Name = "Hoofddeksels",
                    Description = "Hoeden, petten en andere hoofddeksels."
                }
            };

            foreach (var category in categories)
            {
                bool exists = await context.Categories
                    .AnyAsync(c => c.Name == category.Name);

                if (!exists)
                {
                    context.Categories.Add(category);

                    logger.LogInformation(
                        "Categorie {Category} wordt toegevoegd.",
                        category.Name);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}