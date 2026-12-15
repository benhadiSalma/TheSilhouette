using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TheSilhouette.Data;
using TheSilhouette.Models;
using TheSilhouette.Services;
using Microsoft.AspNetCore.Identity.UI.Services;
using TheSilhouette.Middleware;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configureert Identity met de aangepaste gebruikersklasse.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // E-mailverificatie is verplicht voor het aanmelden.
    options.SignIn.RequireConfirmedAccount = true;
    options.SignIn.RequireConfirmedEmail = true;

    // Elk e-mailadres moet uniek zijn.
    options.User.RequireUniqueEmail = true;

    // Veiligheidsvoorwaarden voor wachtwoorden.
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Tijdelijke blokkering na vijf mislukte aanmeldpogingen.
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();


// Registreert de e-mailservice voor Identity.
builder.Services.AddTransient<IEmailSender, EmailSender>();
// Controleert bij elke aanvraag of de beveiligingscookie
// van de gebruiker nog geldig is.
builder.Services.Configure<SecurityStampValidatorOptions>(
    options =>
    {
        options.ValidationInterval = TimeSpan.Zero;
    });

// Registreert de service voor kledingafbeeldingen.
builder.Services.AddScoped<ClothingImageService>();

// Registreert Bearer Token-authenticatie voor de mobiele API.
builder.Services.AddAuthentication()
    .AddBearerToken(IdentityConstants.BearerScheme, options =>
    {
        options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
        options.RefreshTokenExpiration = TimeSpan.FromDays(7);
    });

// Beveiligt de API zonder de bestaande MVC-authenticatie te wijzigen.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiAccess", policy =>
    {
        policy.AddAuthenticationSchemes(
            IdentityConstants.BearerScheme);

        policy.RequireAuthenticatedUser();

        policy.RequireRole(
            "Admin",
            "Moderator",
            "Member");

        // Controleert bij iedere aanvraag de actuele accountstatus.
        policy.RequireAssertion(async context =>
        {
            if (context.User.Identity?.IsAuthenticated != true ||
                context.Resource is not HttpContext httpContext)
            {
                return false;
            }

            var signInManager = httpContext.RequestServices
                .GetRequiredService<SignInManager<ApplicationUser>>();

            var userManager = httpContext.RequestServices
                .GetRequiredService<UserManager<ApplicationUser>>();

            var user = await signInManager
                .ValidateSecurityStampAsync(context.User);

            if (user == null)
            {
                return false;
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                return false;
            }

            return await signInManager.CanSignInAsync(user);
        });
    });
});

// Registreert de centrale vertaalbestanden.
builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

// Configureert de ondersteunde talen.
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("nl"),
        new CultureInfo("fr"),
        new CultureInfo("en")
    };

    options.DefaultRequestCulture =
        new RequestCulture("nl");

    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Gebruikt de gekozen taal uit de culture cookie.
    options.RequestCultureProviders.Clear();

    options.RequestCultureProviders.Add(
        new CookieRequestCultureProvider());

    options.ApplyCurrentCultureToResponseHeaders = true;
});

// Phase 17.3 - localization
builder.Services.AddControllersWithViews()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(TheSilhouette.SharedResource));
    });
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.IdentityErrorDescriber,
    TheSilhouette.Services.LocalizedIdentityErrorDescriber>();
builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
    options.Filters.Add<TheSilhouette.Services.LocalizedUiMessagesFilter>());

// Silhouette Lens: externe AI via een getypeerde HTTP-client.
// Gemini: stuur de API-sleutel niet door via redirects; log geen externe HTTP-requestdetails.
builder.Services.AddHttpClient<TheSilhouette.Services.LensVisionService>(client => client.Timeout = TimeSpan.FromSeconds(75))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
    .RemoveAllLoggers();
builder.Services.AddSingleton<TheSilhouette.Services.LensQuota>();

// Visueel zoeken: schakel HTTP-clientloggers uit omdat SerpApi de sleutel in de query gebruikt.
builder.Services.AddHttpClient<TheSilhouette.Services.LensShoppingService>(client => client.Timeout = TimeSpan.FromSeconds(90))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
    .RemoveAllLoggers();
builder.Services.AddSingleton<TheSilhouette.Services.LensShoppingQuota>();

var app = builder.Build();

app.UseMiddleware<TheSilhouette.Middleware.SecurityHeadersMiddleware>();

// Registreert HTTP-aanvragen en hun uitvoeringstijd.
app.UseMiddleware<RequestLoggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Activeert de taalkeuze voor iedere HTTP-aanvraag.
app.UseRequestLocalization();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();
// Registreert de REST API-controllers.
app.MapControllers();

// Initialiseert de databank voordat de applicatie start.
await using (var scope = app.Services.CreateAsyncScope())
{
    try
    {
        await DbSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(
            ex,
            "Er is een fout opgetreden tijdens de databankseeding.");

        throw;
    }
}

app.Run();
