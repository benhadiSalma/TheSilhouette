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
            // Haalt de nodige services op via dependency injection.
            var context = services
                .GetRequiredService<ApplicationDbContext>();

            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = services
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = services
                .GetRequiredService<IConfiguration>();

            var logger = services
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger(nameof(DbSeeder));

            logger.LogInformation("Databankseeding gestart.");

            // Past ontbrekende migraties toe, zodat de applicatie
            // ook op een lege databank correct opstart.
            await context.Database.MigrateAsync();

            await SeedRolesAsync(roleManager, logger);
            await SeedCategoriesAsync(context, logger);
            await SeedAdminAsync(userManager, configuration, logger);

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

        // Maakt een beheerdersaccount aan op basis van de configuratie.
        // E-mail en wachtwoord staan in User Secrets, nooit in GitHub.
        private static async Task SeedAdminAsync(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            ILogger logger)
        {
            string? email = configuration["AdminSeed:Email"];
            string? password = configuration["AdminSeed:Password"];

            // Zonder configuratie wordt er geen beheerder aangemaakt.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Geen AdminSeed-gegevens gevonden. " +
                    "Er wordt geen beheerder aangemaakt.");
                return;
            }

            // Bestaat het account al, dan blijven de huidige rechten behouden.
            // Zo krijgt een gedegradeerde of geblokkeerde gebruiker bij een
            // herstart niet automatisch opnieuw de rol Admin.
            if (await userManager.FindByEmailAsync(email) != null)
            {
                logger.LogInformation(
                    "Het beheerdersaccount bestaat al; de rollen blijven ongewijzigd.");
                return;
            }

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Admin",
                LastName = "TheSilhouette",
                PreferredLanguage = "nl",
                EmailConfirmed = true,
                LockoutEnabled = true
            };

            var result = await userManager.CreateAsync(admin, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                logger.LogError(
                    "Beheerder kon niet worden aangemaakt: {Errors}",
                    errors);

                throw new InvalidOperationException(errors);
            }

            // De rol Admin wordt enkel toegekend aan het zonet aangemaakte account.
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ",
                    roleResult.Errors.Select(e => e.Description));

                logger.LogError(
                    "Rol Admin kon niet worden toegekend: {Errors}",
                    errors);

                throw new InvalidOperationException(errors);
            }

            logger.LogInformation("Beheerdersaccount aangemaakt.");
        }
    }
}