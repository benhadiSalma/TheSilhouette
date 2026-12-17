# AI-gebruik — TheSilhouette

**Student:** Salma Benhadi
**Opleiding:** Graduaat Programmeren — .NET Advanced
**Project:** TheSilhouette — ASP.NET Core MVC (.NET 11)
**Stand:** 17 december 2026 (commit `e68f828` en later)
**Repository:** https://github.com/benhadiSalma/TheSilhouette

Zie ook: [Bronnen](Bronnen.md) · [Controleplan](Controleplan.md) · [README](../README.md)

---

## 1. Transparantie

Bij de ontwikkeling van dit project heb ik AI-tools gebruikt voor planning, het schrijven van code, het oplossen van fouten, installatiepakketten en documentatie. De AI-bijdrage gaat **verder dan spellingcontrole of algemene uitleg**: een aanzienlijk deel van de code werd door AI opgesteld.

Mijn eigen bijdrage bestaat uit:

- het concept: een digitale kledingkast met outfits en een visuele zoekfunctie, in plaats van een algemene webshop;
- het kiezen, aanpassen of afwijzen van voorstellen (functioneel en visueel);
- het installeren, configureren en uitvoeren van de toepassing (SQL Server, User Secrets, SMTP, API-sleutels, Azure);
- het uitvoeren van builds en tests en het terugkoppelen van foutmeldingen;
- de beslissing welke functionaliteiten ik toevoeg.

Ik schrijf geen code aan mezelf toe die door AI werd opgesteld. Ik moet de werking, de keuzes en de beperkingen wel zelf kunnen uitleggen tijdens de mondelinge verdediging.

De prompts hieronder zijn **samenvattingen** van de opdrachten uit de gesprekken, behalve waar een letterlijk citaat staat. Het is een gereconstrueerd logboek, geen woordelijk transcript.

## 2. Gebruikte AI-tools

| Tool | Gebruikt voor | Fasen |
| --- | --- | --- |
| **ChatGPT** (OpenAI) — https://chatgpt.com | Planning, codegeneratie, debugging, design (Razor/CSS/SVG/JS), installatiepakketten, documentatie | 1 – 20.3 |
| **Claude** (Anthropic) — https://claude.ai | Controle van het project tegen de opdracht en de rubric, foutcorrecties, ontbrekende functionaliteit, commentaar in de code, documentatie en configuratie van de Azure-databank | 21 |

De applicatie gebruikt daarnaast **twee externe diensten** als functionaliteit (geen hulpmiddel bij het programmeren): Google Gemini voor beeldherkenning en SerpApi voor Google Lens-zoekresultaten.

## 3. Overzicht per fase

| Fase | Onderwerp | AI-tool | Belangrijkste bestanden |
| --- | --- | --- | --- |
| 1–5 | Projectopzet, modellen, databank, seeding | ChatGPT | `Models/*`, `Data/ApplicationDbContext.cs`, `Data/DbSeeder.cs` |
| 6–10 | Identity, e-mail, rollen, gebruikersbeheer | ChatGPT | `Areas/Identity/Pages/Account/*`, `Services/EmailSender.cs`, `Controllers/UsersController.cs` |
| 11–14 | CRUD, foto's, outfits, middleware, foutafhandeling | ChatGPT | `Controllers/*`, `Views/*`, `Services/ClothingImageService.cs`, `Middleware/*` |
| 15 | REST API | ChatGPT | `Controllers/Api/*`, `Models/DTOs/*` |
| 16 | AJAX | ChatGPT | `wwwroot/js/wardrobe.js`, `wwwroot/js/outfits.js` |
| 17 | Meertaligheid | ChatGPT | `Resources/*.resx`, `Services/Localized*`, `LocalizationExtensions.cs` |
| 18 | Eigen visuele identiteit (Salon Privé) | ChatGPT | `Views/*`, `wwwroot/css/*`, `wwwroot/js/*`, `Controllers/DashboardController.cs` |
| 19.1–19.3 | Silhouette Lens, Visual Shopping, Match My Wardrobe | ChatGPT | `Controllers/Lens*`, `Services/Lens*` |
| 20.1 | Beveiligingsheaders en controleplan | ChatGPT | `Middleware/SecurityHeadersMiddleware.cs` |
| 20.2–20.3 | Account, privacy, tweestapsverificatie, zoeken, vertalingen | ChatGPT | `Areas/Identity/Pages/Account/Manage/*`, `Views/Home/Privacy.cshtml` |
| 21 | Audit, correcties en documentatie | Claude | zie hoofdstuk 13 |

## 4. Fasen 1–5 — Projectopzet, modellen en databank

**Prompt (samengevat):** Help mij de opdracht stapsgewijs uitwerken als een ASP.NET Core MVC-project met Identity, Entity Framework Core, SQL Server, relaties en asynchrone verwerking. Geef de bestanden, de terminalcommando's en wanneer ik moet committen.

**AI-bijdrage:** MVC-structuur, configuratie van EF Core, de modellen `ApplicationUser`, `Category`, `ClothingItem`, `Outfit` en `OutfitItem` (koppeltabel met samengestelde sleutel), data-annotaties, relaties in de `DbContext`, unieke categorienaam, migraties en seeding.

**Eigen keuzes:** Een digitale kledingkast met persoonlijke kleding en herbruikbare outfits. SQL Server Express (`SQLEXPRESS`) in plaats van LocalDB. CMD-instructies en regelmatige commits. Herkenbare kledingcategorieën; demogegevens blijven optioneel en gescheiden van echte gegevens.

**Test:** Projectopzet, databankverbinding en migraties lokaal bevestigd.

## 5. Fasen 6–10 — Identity, e-mail en rollen

**Prompt (samengevat):** Maak registratie, login en profielbeheer met eigen gebruikersvelden, e-mailbevestiging, drie rollen en beveiligd gebruikersbeheer. Wachtwoorden en API-sleutels mogen niet in GitHub komen.

**AI-bijdrage:** Identity met `ApplicationUser` en de rollen `Admin`, `Moderator` en `Member`; eigen Razor Pages voor registratie, login en profiel; automatische rol Member bij registratie; SMTP-e-mailservice met bevestigingstokens; gebruikersbeheer met rolwijziging, blokkeren/deblokkeren, antiforgery en bescherming tegen zelfwijziging; security stamp zodat gewijzigde rechten meteen doorwerken.

**Eigen keuzes:** Voornaam, achternaam en voorkeurstaal als extra velden. SMTP-gegevens in User Secrets. Geen technisch bevestigingstoken tonen op de registratiepagina. Duidelijk onderscheid tussen Admin en Moderator.

**Test:** Registratie, ontvangst en bevestiging van de e-mail, rollen en blokkering lokaal als geslaagd bevestigd.

## 6. Fasen 11–14 — CRUD, foto's, outfits en foutafhandeling

**Prompt (samengevat):** Werk categoriebeheer, de persoonlijke kledingkast en outfitbeheer uit met volledige Razor-CRUD, foto's, filters, favorieten, eigenaarscontrole en eigen middleware.

**AI-bijdrage:** Controllers, ViewModels en views; validatie, zoeken en selectiefilters. `ClothingImageService` controleert JPEG/PNG en bewaart foto's buiten de publieke webmap. Outfits gebruiken meerdere kledingstukken via `OutfitItem`, met eigenaarscontrole. `RequestLoggingMiddleware` logt elk verzoek met duur; fouten worden opgevangen met een foutpagina of een API-foutresponse.

**Eigen keuzes:** Elke gebruiker beheert uitsluitend zijn eigen kleding en outfits. Filters op categorie en seizoen. Snelle toegang tot favoriete outfits.

**Test:** CRUD-, foto-, filter-, outfit- en autorisatietests lokaal als geslaagd bevestigd.

## 7. Fase 15 — REST API

**Prompt (samengevat):** Voorzie een beveiligde REST API voor een latere .NET MAUI-app: registratie, login, eigen profiel, categorieën, kleding, outfits en vernieuwing van de toegangstoken.

**AI-bijdrage:**

| Onderdeel | Uitwerking |
| --- | --- |
| Authenticatie | `AuthController`, DTO's, policy `ApiAccess` met Identity Bearer-tokens, e-mailbevestiging, rollen en blokkeringscontrole |
| Kleding en categorieën | Categorie-endpoints, kleding-CRUD met filters en foto-endpoints |
| Outfits | Outfit-CRUD met validatie van de kledingstukken en PATCH voor favorieten |
| Refresh | Nieuwe tokens na controle van geldigheid, security stamp, blokkering en rollen |

**Eigen keuzes:** Dezelfde gegevens op het web en in de mobiele app. API gescheiden van de Razor-interface. Tests met curl in een tweede CMD-venster.

**Test:** Alle gevraagde API-tests geslaagd (o.a. HTTP 200, 201, favorieten-PATCH, refresh, blokkering). De toegangstoken is 30 minuten geldig, de refresh-token zeven dagen. Het gaat om opaque Identity-tokens, geen zelfgemaakte JWT's.

## 8. Fase 16 — AJAX

**Prompt (samengevat):** Voeg AJAX toe op twee pagina's zonder de gewone formulieren onbruikbaar te maken.

**AI-bijdrage:** In de kledingkast wordt de zoekopdracht met een korte vertraging via `fetch` uitgevoerd; de controller geeft een partial view terug. Een `AbortController` voorkomt dat oude antwoorden nieuwe resultaten overschrijven. Op de outfitpagina wijzigt een POST met antiforgery-token de favorietenstatus zonder herladen. De gewone formulieren blijven als terugval werken.

**Eigen keuzes:** Zoeken/filteren in de kledingkast en favorieten van outfits als twee zinvolle interacties.

## 9. Fase 17 — Meertaligheid

**Prompt (samengevat):** Maak de toepassing beschikbaar in het Nederlands, Frans en Engels, laat de gebruiker van taal wisselen en vertaal ook formulieren, Identity, gebruikersbeheer en meldingen.

**AI-bijdrage:** `SharedResource` met drie `.resx`-bestanden, `IStringLocalizer`, RequestLocalization, een taalcookie en opslag van de voorkeurstaal in het account. `TranslateValue` vertaalt vaste waarden (categorieën, seizoenen) zonder de databank te wijzigen. `AddDataAnnotationsLocalization`, `LocalizedIdentityErrorDescriber` en `LocalizedUiMessagesFilter` vertalen validatie- en Identity-meldingen.

**Eigen keuzes:** NL, FR en EN. Door gebruikers ingevoerde tekst wordt niet automatisch vertaald. Na een fout in de XML-structuur vroeg ik om volledige resourcebestanden. Een compileerfout door een uitgepakte installatiemap in het project heb ik opgelost door de map te verplaatsen en `dotnet clean` en `dotnet build` uit te voeren.

**Test:** Taalwissel in de navigatie bevestigd; build en start geslaagd na de correcties.

## 10. Fase 18 — Eigen visuele identiteit: Salon Privé

**Doel:** Een digitale kledingkast die aanvoelt als een luxueuze dressing, zonder de bestaande controllers, formulieren, authenticatie en AJAX te breken.

**Prompts (samengevat):** Ontwerp een elegante dressing als startpagina met materiaal- en kleurkeuze; trek het ontwerp door naar dashboard, kledingkast, outfits, login, account en gebruikersbeheer; maak knoppen, navigatie en profiel minder vlak.

**Letterlijke feedback:** “pas mal mais cest mal travailler ya plein de bouton pas taffer juste trop epurer pareil pour la section profil etc le disgne est simplet”.

**AI-bijdrage:** Razor-views, SVG-architectuur, CSS-variabelen en JavaScript voor vijf thema's (opgeslagen in localStorage), `DashboardController` en `DashboardViewModel`, kledingkast met hangers en vakken, Salon Privé-aanmelding met spiegel en kasten, actieknoppen als meubelbeslag, een inklapbare voorkeurenbalk met `aria-expanded`.

**Eigen keuzes:** Concept “galerij in perspectief”; thema's Champagne, Onyx, Bordeaux, Olive en Rosé; miniatuurkastdeuren in plaats van een dropdown; drie directe taalknoppen; zichtbare hangers met echte kledingfoto's; vaste kleuren voor acties (ivoor = details, petrolblauw = wijzigen, bordeaux = verwijderen); meer witruimte en geen dubbele titels. Ik heb verschillende voorstellen afgewezen voor ik de uiteindelijke richting koos.

**Test:** Ontwerp door mij goedgekeurd. Er zijn geen databankwijzigingen in deze fase.

## 11. Fase 19 — Silhouette Lens

### 19.1 Beeldherkenning met Gemini

**Prompt (samengevat):** Maak een functie zoals Pinterest Lens waarmee een gebruiker een outfitfoto kan invoeren en de zichtbare kledingstukken herkent. Houd de sleutel buiten Git.

**AI-bijdrage:** `LensController`, `LensVisionService` (getypeerde HttpClient, gestructureerde JSON-respons), `LensQuota`, Razor-view en JavaScript voor de beeldkaders.

**Eigen keuzes:** Herkenning van kleding in plaats van een chatbot. API-sleutel aangemaakt in Google AI Studio en opgeslagen met `dotnet user-secrets`.

**Privacy:** De foto wordt pas na toestemming verstuurd en niet permanent bewaard (`store=false`). Quotum: 5 analyses per gebruiker en 30 in totaal per uur.

**Test:** Compilatie en echte herkenning lokaal bevestigd (“ca fonctionne”).

### 19.2 Visual Shopping met SerpApi / Google Lens

**Letterlijke prompt:** “ca fonctionne mais on peut pas avoir un google lens qui nous donne des liens a des sites ou ya des similitude ou la piece excact”.

**AI-bijdrage:** `LensShoppingController`, `LensShoppingService`, partial `_Shopping`. Het geselecteerde kledingstuk wordt in de browser uitgesneden (max. 480 000 bytes JPEG), geüpload naar SerpApi en opgezocht via Google Lens (`visual_matches` of `exact_matches`). Prijzen worden alleen vergeleken als ze herkenbaar in euro zijn; niets wordt verzonnen.

**Eigen keuzes:** Echte winkellinks per kledingstuk. SerpApi-sleutel in User Secrets (`Lens:SearchApiKey`).

**Test:** Positieve terugkoppeling na installatie (“incroyable !!”).

### 19.3 Match My Wardrobe

**Prompt (samengevat):** Verbind de beeldherkenning met mijn eigen kledingkast en toon gelijkaardige stukken, alternatieven en ontbrekende stukken.

**AI-bijdrage:** `LensWardrobeController`, `LensWardrobeMatcher`, `_WardrobeMatch.cshtml`, `lens-wardrobe.js`. Een lokaal, regelgebaseerd algoritme vergelijkt kledingtype, categorie en kleur via een woordenlijst in NL, FR en EN, zonder externe API. Enkel de kleding van de aangemelde gebruiker wordt gebruikt.

**Eigen keuzes:** Inspiratiebeelden verbinden met de eigen dressing. Geen verzonnen betrouwbaarheidspercentage.

## 12. Fase 20 — Beveiliging, account en privacy (ChatGPT)

### 20.1 Beveiligingsheaders

**Prompt (samengevat):** Werk verder aan beveiliging en controle van de evaluatiecriteria zonder het ontwerp, Lens en de drie talen te wijzigen.

**AI-bijdrage:** `SecurityHeadersMiddleware` (`X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, CSP `frame-ancestors`), geen automatische redirects en geen HTTP-clientlogging voor de externe diensten, en een controleplan.

### 20.2 Account, privacy en zoeken

**Prompt (samengevat):** Werk de account- en privacypagina's uit in dezelfde stijl en verbeter de zoekfunctie voor kleding en outfits.

**AI-bijdrage:** Python-hulpscripts (niet in de repository opgenomen) die aanpassingen in de bestaande bestanden doorvoerden: pagina `PersonalData`, eigen pagina voor tweestapsverificatie, privacypagina, `_AccountPrivacyLinks`, AJAX-zoeken op de outfitpagina (`_OutfitResults.cshtml`, `outfits.js`) en de bijhorende vertalingen.

**Eigen keuzes:** Ik heb de scripts uitgevoerd, de pagina's gecontroleerd en de wijzigingen gecommit (`a85364f`, `a90ceab`). De hulpscripts heb ik daarna uit de repository verwijderd.

## 13. Fase 21 — Audit en correcties met Claude (17 december 2026)

Ik heb Claude gevraagd mijn project te vergelijken met de opdracht, de rubric en mijn projectvoorstel. De code werd telkens als volledig bestand of ZIP-pakket aangeleverd; ik heb de bestanden geplaatst, de builds en migraties uitgevoerd en de resultaten teruggekoppeld.

### 21.1 Audit

**Prompt (samengevat):** Mijn opdracht, het projectvoorstel en een export van mijn repository: wat ontbreekt nog?

**Resultaat:** Lijst met ontbrekende punten: geen automatische migratie bij het opstarten, geen beheerder zonder demogegevens, geen publieke databank, lege README, overbodige bestanden, ontbrekende velden `Style` en `IsFavorite` uit het projectvoorstel, categorie-API zonder schrijfbewerkingen en weinig commentaar in de Lens-bestanden.

### 21.2 Opkuis, migratie en beheerder

**Prompt (samengevat):** Leg stap voor stap uit wat ik moet aanpassen.

**AI-bijdrage:** `await context.Database.MigrateAsync()` in `DbSeeder`, zodat de applicatie ook op een lege databank start. Nieuwe methode `SeedAdminAsync`: maakt een beheerder aan op basis van `AdminSeed:Email` en `AdminSeed:Password` uit User Secrets. Na een tweede controle aangepast: de rol Admin wordt **alleen** toegekend aan een account dat de seeding zelf aanmaakt, zodat een gedegradeerde gebruiker bij een herstart niet opnieuw Admin wordt.

**Eigen bijdrage:** Ik heb de overbodige bestanden (`dir`, `dotnet`, `move` en de Python-hulpscripts) verwijderd, de User Secrets ingesteld en gekozen om zowel de demo-accounts als de configureerbare beheerder te behouden.

### 21.3 Vertaalde categoriebeschrijvingen

**Letterlijke prompt:** “cest multilingue ? sur le site on doit pouvoir les traduire attention”.

**AI-bijdrage:** De namen van de categorieën werden al vertaald, de beschrijvingen niet. Twaalf sleutels `CategoryDescription.*` per taal, de methode `TranslateDescription` in `LocalizationExtensions.cs` en aanpassingen in `Views/Categories/Index.cshtml` en `Details.cshtml`.

### 21.4 Stijl en favorieten voor kledingstukken

**Prompt (samengevat):** Voeg de ontbrekende functionaliteit uit mijn projectvoorstel toe (stijl en favorieten per kledingstuk).

**AI-bijdrage:** `Style` (optioneel, vaste keuzelijst met validatie) en `IsFavorite` in het model, het ViewModel en de DTO's; keuzelijst en selectievakje in het formulier; hartjesknop via AJAX (`ToggleFavorite`, `wardrobe.js`); filter “alleen favorieten” op het web en in de API (`?favoritesOnly=true`); `PATCH api/clothing/{id}/favorite`; vertalingen.

**Eigen bijdrage:** Migratie `AddClothingStyleAndFavorite` aangemaakt en toegepast. Bij een eerste installatie waren de views niet mee gekopieerd; een tweede controle toonde dat het formulier daardoor stijl en favoriet kon wissen. Dit werd gecorrigeerd in commit `e68f828`.

### 21.5 Volledige categorie-API

**AI-bijdrage:** `POST`, `PUT` en `DELETE` in `CategoriesApiController` met dezelfde regels als de website: Admin en Moderator mogen aanmaken en wijzigen, alleen Admin mag verwijderen; standaardcategorieën en categorieën met kleding zijn beschermd. De lijst met standaardcategorieën wordt gedeeld met `CategoriesController` (`internal`).

### 21.6 Persoonsgegevens en verwijderen van een account

**AI-bijdrage:** `[PersonalData]` op voornaam, achternaam, taal en registratiedatum, zodat ze in de download zitten. Een eigen pagina `DeletePersonalData` (vertaald) vervangt de standaardpagina van Identity, die faalde zodra een gebruiker kleding had (`DeleteBehavior.Restrict`). De nieuwe pagina verwijdert in één transactie de outfits, de kleding en daarna het account, en ruimt nadien de foto's op.

### 21.7 Commentaar in de Lens-code

**AI-bijdrage:** `LensController`, `LensShoppingController`, `LensWardrobeController`, `DashboardController`, `LensQuota`, `LensVisionService`, `LensShoppingService` en `LensWardrobeMatcher` herschreven over meerdere regels met Nederlandstalig commentaar, **zonder** de werking te wijzigen.

### 21.8 Publiek bereikbare databank (Azure SQL)

**Prompt (samengevat):** Een alternatief voor de schoolserver om een publiek bereikbare databank te hebben.

**AI-bijdrage:** Stapsgewijze begeleiding in de Azure-portal en analyse van de foutmeldingen (gratis aanbod niet beschikbaar in de regio, regio's beperkt door het studentenabonnement, aanmeldfout).

**Eigen bijdrage:** Ik heb de toegelaten regio's van mijn abonnement opgezocht, een Azure SQL-databank (Basic) aangemaakt in een toegelaten regio, de firewall ingesteld en de verbindingsgegevens in User Secrets gezet. Bij de eerste start werden de tabellen en basisgegevens automatisch aangemaakt.

### Test fase 21

- `dotnet build`: geslaagd na elke stap.
- Migratie `AddClothingStyleAndFavorite`: aangemaakt en toegepast.
- `dotnet run` met de Azure-databank: geslaagd; migraties en seeding uitgevoerd.
- De functionele tests van deze fase worden geregistreerd in het [Controleplan](Controleplan.md).

**Beperking:** Claude kon het project niet zelf compileren of uitvoeren; alle builds en tests gebeurden lokaal door mij.

## 14. Veiligheid van geheimen

- Geen API-sleutels, SMTP-wachtwoorden, databankwachtwoorden of gebruikersfoto's in de repository.
- Alle geheimen staan in User Secrets (`ConnectionStrings`, `Smtp`, `AdminSeed`, `DemoSeed`, `Lens`).
- User Secrets zijn een ontwikkelmechanisme; voor productie zijn andere oplossingen nodig (bv. Azure Key Vault).

## 15. Reflectie

Mijn belangrijkste bijdrage is het concept: een digitale dressing met een eigen visuele identiteit en praktische AI-functies. De vele ontwerpiteraties tonen dat ik voorstellen niet zomaar heb overgenomen. Bij technische fouten heb ik de terminaluitvoer gedeeld en de correcties lokaal toegepast.

Omdat AI een groot deel van de code heeft opgesteld, bereid ik voor de mondelinge verdediging de volgende onderwerpen grondig voor: MVC, dependency injection, de EF-relaties en de seeding, Identity en de rollen, de eigenaarscontrole, de middleware, AJAX, de REST API met Bearer-tokens, de meertaligheid en de externe diensten.

### Gedeelde taal- en themakiezer (ChatGPT)

**Vraag (samengevat):** Maak de balk met de talen op de verschillende pagina’s visueel consistent.

**Bijdrage:** ChatGPT hergebruikte de bestaande Razor-partial `_StudioControls` op de startpagina en bracht de knopstijlen samen in `gallery.css`. De gekozen taal wordt nog steeds via hetzelfde formulier opgeslagen. De kleuren volgen het actieve thema.
