# TheSilhouette

**Digitale kledingkast** — ASP.NET Core MVC (.NET 11) met Razor, Entity Framework Core, ASP.NET Core Identity en een REST API voor een latere .NET MAUI-app.

**Student:** Salma Benhadi — Graduaat Programmeren, .NET Advanced (2026–2027)
**Repository:** https://github.com/benhadiSalma/TheSilhouette

---

## 1. Wat doet de applicatie?

Gebruikers beheren hun eigen kleding, stellen er outfits mee samen en zoeken inspiratie met een visuele zoekfunctie.

| Functionaliteit | Beschrijving |
| --- | --- |
| Kledingkast | Kledingstukken toevoegen, wijzigen, verwijderen en bekijken, met foto, categorie, kleur, seizoen, stijl en favorietenstatus. Zoeken en filteren via AJAX. |
| Outfits | Outfits samenstellen uit eigen kledingstukken (veel-op-veelrelatie), met gelegenheid en favorieten (AJAX). |
| Categorieën | Twaalf standaardcategorieën (seeding), beheer door Admin en Moderator. |
| Dashboard | Persoonlijk overzicht met tellers, recente kleding en favoriete outfits. |
| Gebruikersbeheer | Admin kent rollen toe en blokkeert/deblokkeert gebruikers. |
| Account | Registratie met e-mailbevestiging, profiel met eigen velden, tweestapsverificatie, download en verwijdering van persoonsgegevens. |
| Silhouette Lens | Kleding herkennen op een foto (Google Gemini), vergelijkbare producten online zoeken (Google Lens via SerpApi) en vergelijken met de eigen kledingkast (Match My Wardrobe). |
| Meertaligheid | Nederlands, Frans en Engels via resourcebestanden en een taalcookie. |
| REST API | Endpoints voor authenticatie, categorieën, kleding en outfits, beveiligd met Identity Bearer-tokens. |

## 2. Technologieën

- .NET 11, ASP.NET Core MVC + Razor Pages (Identity)
- Entity Framework Core met SQL Server (Azure SQL Database)
- ASP.NET Core Identity met eigen gebruikersklasse en drie rollen
- SMTP-e-mailservice (`System.Net.Mail.SmtpClient` via `IEmailSender`)
- `IStringLocalizer` en `.resx`-bestanden (NL/FR/EN)
- JavaScript `fetch` voor AJAX
- Externe diensten: Google Gemini API, SerpApi (Google Lens)

## 3. Projectstructuur

| Map | Inhoud |
| --- | --- |
| `Areas/Identity/Pages` | Aangepaste Identity-pagina's: registratie, login, profiel, persoonsgegevens, tweestapsverificatie |
| `Controllers` | MVC-controllers (kleding, outfits, categorieën, gebruikers, dashboard, Lens) |
| `Controllers/Api` | REST API-controllers |
| `Data` | `ApplicationDbContext`, migraties, `DbSeeder` en `DemoDataSeeder` |
| `Middleware` | Eigen middleware: `RequestLoggingMiddleware` en `SecurityHeadersMiddleware` |
| `Models` | Domeinmodellen, DTO's (API) en ViewModels |
| `Resources` | Vertalingen (`SharedResource.nl/fr/en.resx`) |
| `Services` | E-mail, foto-opslag, lokalisatie, Lens-diensten en quota |
| `Views` | Razor-views |
| `wwwroot` | CSS, JavaScript en afbeeldingen |
| `Documentation` | AI-gebruik, bronnen en controleplan |

## 4. Databank

De `ApplicationDbContext` erft van `IdentityDbContext<ApplicationUser>`. Naast de Identity-tabellen zijn er vier eigen tabellen:

| Tabel | Belangrijkste velden | Relaties |
| --- | --- | --- |
| `AspNetUsers` (`ApplicationUser`) | Identity-velden + `FirstName`, `LastName`, `PreferredLanguage`, `CreatedAt` | 1-n kleding, 1-n outfits |
| `Categories` | `Name` (uniek), `Description` | 1-n kleding |
| `ClothingItems` | `Name`, `Color`, `Season`, `Style`, `IsFavorite`, `Brand`, `Size`, `ImageUrl` | n-1 categorie, n-1 gebruiker |
| `Outfits` | `Name`, `Occasion`, `IsFavorite` | n-1 gebruiker |
| `OutfitItems` | samengestelde sleutel (`OutfitId`, `ClothingItemId`) | koppeltabel outfit ↔ kleding (n-n) |

Elke gebruiker ziet en wijzigt uitsluitend zijn eigen kleding en outfits (filter op `UserId`).

**Seeding bij het opstarten** (`Data/DbSeeder.cs`):

1. `Database.MigrateAsync()` past ontbrekende migraties toe, ook op een lege databank.
2. De rollen `Admin`, `Moderator` en `Member` worden aangemaakt als ze ontbreken.
3. De twaalf standaardcategorieën worden toegevoegd als ze ontbreken.
4. Een beheerdersaccount wordt aangemaakt op basis van `AdminSeed` (enkel als het nog niet bestaat).
5. Optioneel (`DemoSeed:Enabled`, enkel in Development): demogebruikers per rol met voorbeeldkleding en -outfits.

## 5. Rollen en autorisatie

| Rol | Rechten |
| --- | --- |
| `Member` | Wordt automatisch toegekend bij registratie. Eigen kleding, outfits, dashboard en Lens. |
| `Moderator` | Zoals Member + categorieën aanmaken en wijzigen, gebruikerslijst bekijken. |
| `Admin` | Alles + categorieën verwijderen, rollen toekennen en gebruikers blokkeren/deblokkeren. |

De autorisatie gebeurt op drie niveaus: `[Authorize(Roles = ...)]` op controllers en acties, een menu dat enkel toegelaten onderdelen toont, en eigenaarscontroles in de queries.

## 6. REST API

Alle endpoints gebruiken de policy `ApiAccess` (Identity Bearer-token, bevestigd e-mailadres, niet-geblokkeerd account, geldige rol). Op sommige endpoints komt daar een rolvereiste bij.

| Methode | Endpoint | Toegang |
| --- | --- | --- |
| POST | `/api/auth/register` | Anoniem — nieuwe gebruiker krijgt de rol Member |
| POST | `/api/auth/login` | Anoniem — geeft access- en refresh-token |
| POST | `/api/auth/refresh` | Anoniem — nieuwe tokens met een geldige refresh-token |
| GET | `/api/auth/me` | Aangemelde gebruiker |
| GET | `/api/categories`, `/api/categories/{id}` | Aangemelde gebruiker |
| POST / PUT | `/api/categories`, `/api/categories/{id}` | Admin, Moderator |
| DELETE | `/api/categories/{id}` | Admin (niet voor standaardcategorieën of categorieën met kleding) |
| GET | `/api/clothing?search=&categoryId=&favoritesOnly=` | Eigen kleding |
| GET / POST / PUT / DELETE | `/api/clothing`, `/api/clothing/{id}` | Eigen kleding |
| PATCH | `/api/clothing/{id}/favorite` | Eigen kleding |
| GET / POST / DELETE | `/api/clothing/{id}/photo` | Eigen kleding |
| GET / POST / PUT / DELETE | `/api/outfits`, `/api/outfits/{id}` | Eigen outfits |
| PATCH | `/api/outfits/{id}/favorite` | Eigen outfits |

Voorbeeld:

```cmd
curl -X POST https://localhost:7001/api/auth/login -H "Content-Type: application/json" -d "{\"email\":\"...\",\"password\":\"...\"}"
curl https://localhost:7001/api/clothing -H "Authorization: Bearer ACCESS_TOKEN"
```

## 7. Installatie

### Vereisten

- .NET 11 SDK
- EF Core-tools: `dotnet tool install --global dotnet-ef`
- Een SQL Server-databank (Azure SQL Database of lokaal SQL Server Express)

### Configuratie via User Secrets

Geheimen staan **nooit** in GitHub. Stel ze lokaal in vanuit de projectmap:

```cmd
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:SERVER.database.windows.net,1433;Database=TheSilhouetteDb;User ID=GEBRUIKER;Password=WACHTWOORD;Encrypt=True;Connect Timeout=60"

dotnet user-secrets set "Smtp:Host" "smtp.example.com"
dotnet user-secrets set "Smtp:Port" "587"
dotnet user-secrets set "Smtp:Email" "afzender@example.com"
dotnet user-secrets set "Smtp:Password" "..."

dotnet user-secrets set "AdminSeed:Email" "beheerder@example.com"
dotnet user-secrets set "AdminSeed:Password" "..."
```

Optioneel:

```cmd
rem Demogegevens (enkel in Development)
dotnet user-secrets set "DemoSeed:Enabled" "true"
dotnet user-secrets set "DemoSeed:AdminPassword" "..."
dotnet user-secrets set "DemoSeed:ModeratorPassword" "..."
dotnet user-secrets set "DemoSeed:MemberPassword" "..."

rem Silhouette Lens
dotnet user-secrets set "Lens:Enabled" "true"
dotnet user-secrets set "Lens:ApiKey" "..."
dotnet user-secrets set "Lens:SearchApiKey" "..."
```

Wachtwoorden moeten minstens 8 tekens bevatten, met een hoofdletter, een kleine letter, een cijfer en een symbool.

### Starten

```cmd
dotnet restore
dotnet build
dotnet run
```

Bij de eerste start maakt de applicatie zelf de tabellen aan en vult ze met de basisgegevens. Zonder Lens-sleutels werkt de rest van de applicatie normaal; Lens toont dan een melding.

**Azure SQL:** het IP-adres van de computer moet in de firewall van de server staan (Azure-portal → SQL-server → Netwerken → *Uw IPv4-adres van de client toevoegen*).

### Demo-accounts (enkel met `DemoSeed:Enabled`)

| Rol | E-mail |
| --- | --- |
| Admin | `admin@thesilhouette.test` |
| Moderator | `moderator@thesilhouette.test` |
| Member | `member@thesilhouette.test` |

De wachtwoorden komen uit User Secrets.

## 8. Vereisten van de opdracht

| Vereiste | Waar in de code |
| --- | --- |
| Asynchrone verwerking | `async`/`await` in alle controllers, services en EF-queries |
| Eigen middleware | `Middleware/RequestLoggingMiddleware.cs`, `Middleware/SecurityHeadersMiddleware.cs` |
| Foutafhandeling en logging | `ILogger` in controllers en services, `UseExceptionHandler`, meldingen via `TempData` |
| ≥ 3 gerelateerde tabellen + Identity | `Category`, `ClothingItem`, `Outfit`, `OutfitItem` + Identity-tabellen |
| Seeding | `Data/DbSeeder.cs`, `Data/DemoDataSeeder.cs` |
| Data-annotaties | Modellen, ViewModels en DTO's |
| Eigen IdentityUser | `Models/ApplicationUser.cs` |
| Aangepaste registratie, login en profiel | `Areas/Identity/Pages/Account` |
| 3 rollen, Member automatisch | `DbSeeder`, `Register.cshtml.cs`, `AuthController` |
| Gebruikersbeheer, blokkeren | `Controllers/UsersController.cs` |
| E-mailverificatie | `RequireConfirmedEmail`, `Services/EmailSender.cs` |
| Publiek bereikbare databank | Azure SQL Database |
| REST API | `Controllers/Api` |
| Dependency injection | Services in `Program.cs`, constructorinjectie |
| LINQ (method- en querysyntax) | `UsersController.Index` |
| AJAX (≥ 2 pagina's) | Kledingkast (`wardrobe.js`), outfits (`outfits.js`), Lens |
| Meertaligheid (≥ 3 talen) | `Resources/*.resx`, `LanguageController` |

## 9. Documentatie

- [AI-gebruik](Documentation/AI-Gebruik.md) — gebruikte AI-tools, prompts, eigen aanpassingen en teststatus per fase
- [Bronnen](Documentation/Bronnen.md) — technische referenties
- [Controleplan](Documentation/Controleplan.md) — testen en opleveringscontrole
