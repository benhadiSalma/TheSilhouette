# Bronnen — TheSilhouette

**Student:** Salma Benhadi  
**Project:** TheSilhouette — ASP.NET Core MVC (.NET 11)  
**Stand:** 17 december 2026, tot en met fase 21

[AI-gebruik en ontwikkellogboek](AI-Gebruik.md) · [Controleplan](Controleplan.md) · [README](../README.md)

## 1. Bronverantwoording

Dit overzicht bundelt de technische bronnen, projectreferenties en AI-ondersteuning. De referenties voor de eerdere fases zijn gereconstrueerd op basis van de toegepaste technieken; exacte individuele raadpleegdata zijn daarvoor niet volledig beschikbaar. De fase 18- en 19-referenties zijn overgenomen uit de documentatie-aanvullingen van de installatiepakketten. De links in dit geconsolideerde overzicht zijn niet allemaal opnieuw live gecontroleerd. De officiële documentatie dient als technische naslag, niet als bewijs dat iedere codewijziging of test is uitgevoerd.

## 2. Opdracht, project en eigen materiaal

| Bron | Gebruik |
| --- | --- |
| Opleidingsopdracht .NET Advanced, academiejaar 2026–2027 | Functionele en technische vereisten, rollen, API, meertaligheid, AJAX, documentatie en demonstratie. De oorspronkelijke opdracht is de bepalende bron voor de beoordeling. |
| [TheSilhouette — eigen GitHub-repository](https://github.com/benhadiSalma/TheSilhouette) | Projectcode, wijzigingen en versiegeschiedenis. |
| Eigen lokale CMD-uitvoer en schermafbeeldingen | Compilatie, foutdiagnose, API-tests, ontwerpfeedback en Git-status. |
| Eigen conceptschetsen en AI-ondersteunde HTML/SVG-maquettes | Galerij in perspectief, Salon Privé, vijf kleurthema's, meubelbeslag en kaptafel. |

## 3. ASP.NET Core en C# — fasen 1–15

| Officiële referentie | Toepassing |
| --- | --- |
| [Microsoft Learn — .NET](https://learn.microsoft.com/dotnet/) | SDK, CLI en C#-ontwikkeling. |
| [Microsoft Learn — ASP.NET Core MVC](https://learn.microsoft.com/aspnet/core/mvc/overview) | Controllers, models, views en MVC-structuur. |
| [Microsoft Learn — Razor syntax](https://learn.microsoft.com/aspnet/core/mvc/views/razor) | Razor-views en partials. |
| [Microsoft Learn — Forms en Tag Helpers](https://learn.microsoft.com/aspnet/core/mvc/views/working-with-forms) | Formulieren, modelbinding, validatie en antiforgery. |
| [Microsoft Learn — Model validation](https://learn.microsoft.com/aspnet/core/mvc/models/validation) | DataAnnotations en ModelState. |
| [Microsoft Learn — Dependency injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection) | Registratie van services en constructorinjectie. |
| [Microsoft Learn — Asynchronous programming](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) | `async`, `await` en asynchrone verwerking. |
| [Microsoft Learn — Middleware](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/) | Eigen middleware en request pipeline. |
| [Microsoft Learn — Error handling](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling) | Foutpagina's en API-foutafhandeling. |
| [Microsoft Learn — Logging](https://learn.microsoft.com/aspnet/core/fundamentals/logging/) | Requestlogging en foutdiagnose. |
| [Microsoft Learn — File uploads](https://learn.microsoft.com/aspnet/core/mvc/models/file-uploads) | Validatie, bestandsgrootte en veilige opslag van kledingfoto's. |
| [Microsoft Learn — Web API](https://learn.microsoft.com/aspnet/core/web-api/) | API-controllers, routes, HTTP-statuscodes en DTO's. |
| [Microsoft Learn — IHttpClientFactory](https://learn.microsoft.com/dotnet/core/extensions/httpclient-factory) | Getypeerde HTTP-clients voor externe diensten. |

## 4. SQL Server, Entity Framework Core en LINQ

| Officiële referentie | Toepassing |
| --- | --- |
| [Microsoft SQL Server downloads](https://www.microsoft.com/sql-server/sql-server-downloads) | Lokale SQL Server Express-installatie. |
| [EF Core documentation](https://learn.microsoft.com/ef/core/) | DbContext, DbSet en databanktoegang. |
| [EF Core — SQL Server provider](https://learn.microsoft.com/ef/core/providers/sql-server/) | SQL Server-configuratie. |
| [EF Core — Relationships](https://learn.microsoft.com/ef/core/modeling/relationships) | Relaties tussen gebruikers, categorieën, kleding en outfits. |
| [EF Core — Many-to-many relationships](https://learn.microsoft.com/ef/core/modeling/relationships/many-to-many) | Koppeltabel OutfitItem. |
| [EF Core — Migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/) | Databankschema en schemawijzigingen. |
| [EF Core — Data seeding](https://learn.microsoft.com/ef/core/modeling/data-seeding) | Seeding van rollen, categorieën en demogegevens. |
| [EF Core — Asynchronous programming](https://learn.microsoft.com/ef/core/miscellaneous/async) | Asynchrone EF-query's en opslag. |
| [Microsoft Learn — LINQ](https://learn.microsoft.com/dotnet/csharp/linq/) | Method syntax en query syntax voor filters en projecties. |

## 5. Identity, authenticatie en beveiliging

| Officiële referentie | Toepassing |
| --- | --- |
| [Microsoft Learn — Introduction to Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity) | Accounts, gebruikersvelden, registratie en login. |
| [Microsoft Learn — Account confirmation and password recovery](https://learn.microsoft.com/aspnet/core/security/authentication/accconfirm) | Bevestigingstokens en e-mailbevestiging. |
| [Microsoft Learn — Role-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/roles) | Admin, Moderator en Member. |
| [Microsoft Learn — Policy-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/policies) | API-toegangsbeleid. |
| [Microsoft Learn — Identity API authorization](https://learn.microsoft.com/aspnet/core/security/authentication/identity-api-authorization) | Identity Bearer-tokens en refresh-flow als technische referentie. |
| [Microsoft Learn — Antiforgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery) | Bescherming van POST-formulieren en AJAX. |
| [Microsoft Learn — Safe storage of app secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) | User Secrets voor SMTP, Gemini en SerpApi. |
| [Microsoft Learn — Data Protection](https://learn.microsoft.com/aspnet/core/security/data-protection/introduction) | Bescherming van tokens en aandachtspunten bij hosting. |
| [Google Account Help — App passwords](https://support.google.com/accounts/answer/185833) | SMTP-authenticatie met een app-wachtwoord waar beschikbaar. |

## 6. AJAX en meertaligheid — fasen 16–17

| Referentie | Toepassing |
| --- | --- |
| [MDN — Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API) | Dynamisch ophalen van kledingresultaten en wijzigen van favorieten. |
| [MDN — AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController) | Annuleren van verouderde zoekopdrachten. |
| [MDN — FormData](https://developer.mozilla.org/en-US/docs/Web/API/FormData) | Versturen van formulierdata met antiforgery-token. |
| [Microsoft Learn — Globalization and localization](https://learn.microsoft.com/aspnet/core/fundamentals/localization) | RequestLocalization, culturen, cookies en resourcebestanden. |
| [Microsoft Learn — Make content localizable](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/localization/make-content-localizable) | IStringLocalizer en validatielokalisatie. |
| [Microsoft Learn — IdentityErrorDescriber](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.identityerrordescriber) | Eigen vertaling van Identity-fouten. |
| [Microsoft Learn — Filters in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters) | Filter voor bekende gebruikersmeldingen. |

## 7. Design en frontend — fase 18

### Eigen ontwerpbronnen

- Concept 03: galerij in perspectief, architecturale startpagina zonder foto.
- Eigen gekozen thema's: Champagne, Onyx, Bordeaux, Olive en Rosé.
- AI-ondersteunde maquette `TheSilhouette-Concept-Salon-Prive.html` en de daaropvolgende ontwerpiteraties: Studio, Details, Collection, Salon Privé, Luxury Components, Account Vanity, Signature Finishes, Air & Structure en Open Navigation.
- Eigen projectbestanden: gedeelde Razor-layout, navigatiepartials, bestaande Identity-pagina's, kleding- en outfitviews en AJAX-contracten.
- Eigen screenshots en feedback: rijkere knoppen, minder herhaling, open zijmenu, inklapbare voorkeurenbalk.

De nieuwe architecturale illustraties en decoratieve SVG-elementen zijn met AI-ondersteuning voor het project opgesteld. In de designpakketten zijn volgens de aanvullingen geen externe afbeeldingen, lettertypebestanden of extra bibliotheken toegevoegd. De bestaande frontendafhankelijkheden van het MVC-project blijven van toepassing. De echte kledingfoto's zijn gebruikersinhoud; de statische maquettes bevatten illustratieve gegevens en zijn geen werkelijke winkelcatalogus.

### Technische referenties

| Referentie | Toepassing |
| --- | --- |
| [Microsoft Learn — Layout in ASP.NET Core](https://learn.microsoft.com/aspnet/core/mvc/views/layout) | Gedeelde layout, partials, RenderBody en secties. |
| [Microsoft Learn — Adding a view](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/adding-view?view=aspnetcore-11.0) | Views en optionele Scripts-sectie. |
| [Bootstrap documentation](https://getbootstrap.com/docs/5.3/) | Bestaande frontendcomponenten als functionele basis. |
| [MDN — SVG](https://developer.mozilla.org/en-US/docs/Web/SVG) | Architecturale illustraties en decoratieve pictogrammen. |
| [MDN — CSS custom properties](https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_cascading_variables/Using_CSS_custom_properties) | Herbruikbare kleur- en materiaalvariabelen. |
| [MDN — localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage) | Thema-, weergave- en navigatievoorkeuren. |
| [MDN — details element](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/details) | Uitklapbare bediening. |
| [MDN — CSS mask](https://developer.mozilla.org/en-US/docs/Web/CSS/mask) | Decoratieve pictogrammen en beslag. |
| [MDN — MutationObserver](https://developer.mozilla.org/en-US/docs/Web/API/MutationObserver) | Afwerking van dynamisch geladen elementen. |
| [MDN — prefers-reduced-motion](https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion) | Beperking van beweging op verzoek van de gebruiker. |
| [MDN — aria-expanded](https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA/Reference/Attributes/aria-expanded) | Toegankelijke status van de inklapbare voorkeurenbalk. |

## 8. Gemini — fase 19.1

De volgende referenties zijn vermeld als geraadpleegd op 15 december 2026 in het oorspronkelijke fase 19.1-pakket.

| Officiële bron | Toepassing |
| --- | --- |
| [Google AI Studio — API Keys](https://aistudio.google.com/api-keys) | Beheer van de API-sleutel. |
| [Gemini API — Image understanding](https://ai.google.dev/gemini-api/docs/image-understanding) | Beeldanalyse, inline beelddata, objectdetectie en genormaliseerde kaders. |
| [Gemini API — Structured outputs](https://ai.google.dev/gemini-api/docs/structured-output) | Gestructureerde JSON-uitvoer. |
| [Google AI Studio — Interactions API](https://aistudio.google.com/docs/interactions-overview) | Stateless verzoeken, modelrespons en opslaginstelling. |
| [Google AI Studio — Gemini 4 Hydrogen](https://aistudio.google.com/docs/models/gemini-4-hydrogen) | Modelinstelling en multimodale ondersteuning zoals vermeld in het implementatiepakket. |
| [Gemini API — Pricing](https://ai.google.dev/gemini-api/docs/pricing) | Gratis tier, tarieven en gebruiksbeperkingen. |
| [Google AI for Developers — Terms](https://ai.google.dev/gemini-api/terms) | Voorwaarden en aandachtspunten voor verwerking van foto's. |
| [Google Cloud — API key restrictions](https://cloud.google.com/docs/authentication/api-keys) | API-sleutelbeheer en restricties. |

Gemini is een externe dienst voor beeldanalyse. De toepassing gebruikt geen verzonnen AI-respons als echte analyse. Modelbeschikbaarheid, quota en voorwaarden kunnen wijzigen; de werkelijke toegang wordt bepaald door de accountconfiguratie en lokale API-test.

## 9. SerpApi / Google Lens — fase 19.2

De volgende referenties zijn vermeld als geraadpleegd op 15 december 2026 in het fase 19.2-pakket.

| Officiële bron | Toepassing |
| --- | --- |
| [SerpApi — Image API](https://serpapi.com/image-api) | Multipart-upload, image_id, maximale bestandsgrootte en geldigheidsduur. |
| [SerpApi — Google Lens API](https://serpapi.com/google-lens-api) | Zoekparameters, beeld-ID, land, taal en zoekmodi. |
| [SerpApi — Visual Matches](https://serpapi.com/google-lens-visual-matches-api) | Visueel vergelijkbare beelden, bronlinks, miniaturen en optionele commerciële gegevens. |
| [SerpApi — Exact Matches](https://serpapi.com/google-lens-exact-matches-api) | Exacte beeldmatches en optionele prijsinformatie. |
| [SerpApi — Changelog 5–11 oktober 2026](https://serpapi.com/blog/serpapi-weekly-changelog-october-05-11-2026/) | Stopzetting van de Products-modus zoals beschreven in het fase 19.2-pakket. |
| [SerpApi — Pricing](https://serpapi.com/pricing) | Abonnementen en zoekquota. |
| [SerpApi — Privacy policy](https://serpapi.com/privacy) | Verwerking van gegevens door de externe aanbieder. |
| [MDN — Canvas toBlob](https://developer.mozilla.org/en-US/docs/Web/API/HTMLCanvasElement/toBlob) | Technische referentie voor het client-side recadreren en coderen van afbeeldingen. |

SerpApi is een externe aanbieder die Google Lens-resultaten toegankelijk maakt. De koppeling is geen rechtstreeks contract met alle getoonde winkels. Productafbeeldingen, prijzen, links en voorraad zijn afkomstig uit de externe zoekresultaten en kunnen wijzigen. Een exacte beeldmatch garandeert geen identiek artikel. Ontbrekende prijsgegevens worden niet ingevuld met fictieve bedragen. Bij de definitieve oplevering moeten de gebruiksvoorwaarden en privacy-informatie opnieuw worden gecontroleerd.

## 10. Versiebeheer, installatie en toekomstige mobiele client

| Referentie | Toepassing |
| --- | --- |
| [Git documentation](https://git-scm.com/docs) | Status, diff, staging, commits en push. |
| [GitHub Docs — Removing sensitive data](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository) | Risico's van geheimen in een publieke repository. |
| [Microsoft Learn — Expand-Archive](https://learn.microsoft.com/powershell/module/microsoft.powershell.archive/expand-archive) | Uitpakken van installatiepakketten buiten de projectmap. |
| [Microsoft Learn — .NET MAUI](https://learn.microsoft.com/dotnet/maui/) | Naslag voor de nog te ontwikkelen mobiele client. |

## 11. AI-bronnen

**ChatGPT — OpenAI:** https://chatgpt.com/ (fasen 1 – 20.3)

Gebruikt voor projectplanning, codegeneratie, debugondersteuning, Razor/CSS/SVG/JavaScript-ontwerp, installatiepakketten, technische bronselectie en documentatie. De prompts, AI-bijdragen, eigen keuzes en teststatus per fase staan in [AI-Gebruik.md](AI-Gebruik.md).

ChatGPT is geen vervanging voor de officiële technische documentatie, de feitelijke lokale testresultaten of de beoordelingscriteria. **Claude — Anthropic:** https://claude.ai/ (fase 21)

Gebruikt voor de controle van het project tegen de opdracht en de rubric, foutcorrecties, de ontbrekende functionaliteit uit het projectvoorstel, Nederlandstalig commentaar in de Lens-code, de documentatie en de begeleiding bij de Azure SQL-databank. Details in [AI-Gebruik.md](AI-Gebruik.md), hoofdstuk 13.

De twee AI-/zoekdiensten in de werkende applicatie zijn afzonderlijke diensten: Gemini voor beeldherkenning en SerpApi voor Google Lens-zoekresultaten.

## 12. Match My Wardrobe — fase 19.3

Aanvullende technische naslag voor de gebruikte implementatie (referentielinks; niet allemaal opnieuw live geraadpleegd):

- [Microsoft Learn — EF Core tracking vs. no-tracking](https://learn.microsoft.com/ef/core/querying/tracking): projectie en alleen-lezen query.
- [Microsoft Learn — Antiforgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery): beveiliging van de JSON-POST met het bestaande token.
- [Microsoft Learn — String.Normalize](https://learn.microsoft.com/dotnet/api/system.string.normalize): Unicode-normalisatie voor meertalige woorden.
- [Microsoft Learn — LINQ](https://learn.microsoft.com/dotnet/csharp/linq/): filteren en rangschikken van lokale suggesties.
- [MDN — AbortController](https://developer.mozilla.org/en-US/docs/Web/API/AbortController): annuleren van verouderde AJAX-aanvragen.
- [MDN — CustomEvent](https://developer.mozilla.org/en-US/docs/Web/API/CustomEvent): hergebruik van de bestaande beeldherkenningsgebeurtenis.
- Eigen projectbestanden van fase 19.1 en 19.2: het bestaande Lens-event, de Razor-view, de winkelzoekactie en de afgeschermde kledingfoto’s.

De woordenlijst en rangschikking zijn een eigen projectimplementatie met AI-ondersteuning, geen externe kledingdatabase of wetenschappelijk gevalideerd beeldvergelijkingsmodel. Deze fase verbruikt geen bijkomende Gemini- of SerpApi-aanvragen.

## 13. Fase 20.1 — Beveiliging en lokale controle

- [OWASP HTTP Headers Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTTP_Headers_Cheat_Sheet.html) — MIME-sniffing, framing en referrerbeleid; basis voor de middleware.
- [Microsoft Learn — ASP.NET Core middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware) — plaatsing in de requestpipeline.
- [Microsoft Learn — IHttpClientFactory](https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory) — getypeerde clients en handlerconfiguratie.
- [Microsoft Learn — HttpClientBuilderExtensions](https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.httpclientbuilderextensions) — RemoveAllLoggers en ConfigurePrimaryHttpMessageHandler.
- [Microsoft Learn — Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) — onderscheid tussen lokale User Secrets en productiegeheimen.
- Eigen bestaande TheSilhouette-code uit fase 19.1–19.3 — referentie voor de configuratie en het controleplan.

Geraadpleegd op 15 december 2026. ChatGPT hielp bij de implementatie en documentatie; zie AI-Gebruik.md.

## 14. Fase 21 — Audit, correcties en publieke databank

- [Microsoft Learn — Apply migrations at runtime](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying#apply-migrations-at-runtime) — `Database.MigrateAsync()` bij het opstarten.
- [Microsoft Learn — Data seeding](https://learn.microsoft.com/ef/core/modeling/data-seeding) — seeding van rollen, categorieën en de beheerder.
- [Microsoft Learn — Role-based authorization](https://learn.microsoft.com/aspnet/core/security/authorization/roles) — combinatie van `[Authorize(Policy)]` op de klasse en `[Authorize(Roles)]` op de methode.
- [Microsoft Learn — Add, download and delete user data](https://learn.microsoft.com/aspnet/core/security/authentication/add-user-data) — `[PersonalData]` en de pagina's voor persoonsgegevens.
- [Microsoft Learn — Cascade delete](https://learn.microsoft.com/ef/core/saving/cascade-delete) — `DeleteBehavior.Restrict` en het verwijderen van afhankelijke gegevens.
- [Microsoft Learn — Azure SQL Database: single database quickstart](https://learn.microsoft.com/azure/azure-sql/database/single-database-create-quickstart) — aanmaken van de databank.
- [Microsoft Learn — Azure SQL firewall rules](https://learn.microsoft.com/azure/azure-sql/database/firewall-configure) — toegang vanaf het IP-adres van de client.
- [Microsoft Learn — Azure SQL Database free offer](https://learn.microsoft.com/azure/azure-sql/database/free-offer) — beperkingen van het gratis aanbod.

Geraadpleegd op 17 december 2026. Claude hielp bij de implementatie en documentatie; zie AI-Gebruik.md.
