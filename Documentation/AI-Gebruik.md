
# AI-gebruik - TheSilhouette

## Algemene toelichting

Tijdens de ontwikkeling van TheSilhouette heb ik
ChatGPT gebruikt als ondersteunend hulpmiddel.

Ik gebruikte AI voor technische uitleg, codevoorstellen,
het oplossen van fouten, het structureren van mijn project
en het opstellen van testscenario's.

De voorgestelde code heb ik geïntegreerd in mijn eigen
project. Ik heb de functionaliteiten lokaal getest,
fouten opgelost en de resultaten gecontroleerd voordat
ik mijn wijzigingen via GitHub publiceerde.

- Gebruikte tool: ChatGPT
- Bron: https://chatgpt.com/

---

## 11/12/2026 - Identity-configuratie

- Tool: ChatGPT
- Prompt: "go go", als vervolg op het stappenplan
  voor TheSilhouette.
- Doel: ondersteuning bij de configuratie van
  Identity, gebruikersrollen en accountbeveiliging.

### Betrokken bestanden

- Program.cs
- Views/Shared/_LoginPartial.cshtml

### Gebruikte concepten

- ASP.NET Core Identity
- ApplicationUser
- Role-based authorization
- Password validation
- Account lockout
- Dependency injection

### Eigen aanpassingen

Ik heb de standaard Identity-configuratie aangepast
aan de behoeften van TheSilhouette. Hierbij heb ik
rekening gehouden met de drie gebruikersrollen,
wachtwoordvereisten en verplichte e-mailbevestiging.

Ik heb ook de navigatie aangepast zodat aangemelde
gebruikers toegang krijgen tot hun persoonlijke profiel.

### Uitgevoerde testen

- Compilatie van het project.
- Werking van Identity.
- Controle van de wachtwoordvereisten.
- Controle van de gebruikersrollen.

Resultaat: geslaagd.

---

## 11/12/2026 - SQL Server Express en migraties

- Tool: ChatGPT
- Prompt: Screenshot van de succesvolle installatie
  van SQL Server 2025 Express.
- Doel: de databaseverbinding configureren en
  EF Core-migraties uitvoeren.

### Technische keuze

SQL Server Express wordt lokaal gebruikt als
ontwikkelingsdatabank in plaats van LocalDB.

### Betrokken bestanden

- appsettings.json
- Data/ApplicationDbContext.cs
- Data/Migrations/

### Gebruikte concepten

- SQL Server Express
- Entity Framework Core
- Connection strings
- Migraties
- Primaire en vreemde sleutels
- Databankrelaties

### Eigen aanpassingen

Ik heb SQL Server Express lokaal geïnstalleerd en
de connection string aangepast aan mijn eigen omgeving.

Ik heb de migraties uitgevoerd via CMD en gecontroleerd
of de databank en de benodigde tabellen correct werden
aangemaakt.

### Uitgevoerde testen

- Verbinding met SQL Server Express.
- Uitvoering van EF Core-migraties.
- Aanmaken van de Identity-tabellen.
- Aanmaken van de tabellen voor categorieën,
  kledingstukken, outfits en hun relaties.

Resultaat: geslaagd.

---

## 11/12/2026 - Basisgegevens en databankseeding

- Tool: ChatGPT
- Prompt: Terminaloutput van de geslaagde
  EF Core-migraties, als vervolg op het projectplan.
- Doel: ondersteuning bij het implementeren
  van asynchrone databankseeding.

### Betrokken bestanden

- Data/DbSeeder.cs
- Data/DemoDataSeeder.cs
- Program.cs

### Gebruikte concepten

- Asynchrone verwerking
- Dependency injection
- RoleManager
- UserManager
- LINQ
- Logging
- Exception handling
- Databanktransacties

### Eigen aanpassingen

Ik heb de standaardgegevens aangepast aan het
onderwerp van mijn applicatie.

De databank bevat twaalf standaardcategorieën en
drie gebruikersrollen: Admin, Moderator en Member.

Ik heb ook demonstratieaccounts, kledingstukken
en outfits toegevoegd om de verschillende
functionaliteiten te kunnen testen.

De wachtwoorden van de demonstratieaccounts worden
via User Secrets beheerd tijdens de ontwikkeling.

### Uitgevoerde testen

- Automatisch aanmaken van gebruikersrollen.
- Automatisch aanmaken van kledingcategorieën.
- Aanmaken van demonstratieaccounts.
- Aanmaken van demonstratiekleding en outfits.
- Controle op dubbele gegevens bij het opnieuw
  opstarten van de applicatie.

Resultaat: geslaagd.

---

## 11/12/2026 - Aangepaste registratie

- Tool: ChatGPT
- Prompt: Terminaloutput na het verwijderen van
  de incompatibele scaffolding-tool, als vervolg
  op het projectplan van TheSilhouette.
- Doel: handmatige implementatie van een
  aangepast registratieformulier.

### Betrokken bestanden

- Areas/Identity/Pages/Account/Register.cshtml
- Areas/Identity/Pages/Account/Register.cshtml.cs
- Areas/Identity/Pages/Account/RegisterConfirmation.cshtml

### Gebruikte concepten

- ASP.NET Core Identity
- Razor Pages
- Data Annotations
- Dependency injection
- Asynchrone verwerking
- Databanktransacties
- Automatische roltoekenning
- E-mailverificatietokens
- Logging

### Eigen aanpassingen

Omdat de scaffolding-tool niet compatibel was met
mijn projectomgeving, heb ik gekozen voor een
handmatige implementatie van de registratiepagina.

Ik heb extra velden toegevoegd voor de voornaam,
familienaam en voorkeurstaal van de gebruiker.

Nieuwe gebruikers krijgen automatisch de rol Member.
Ik heb gecontroleerd of de registratie correct
samenwerkt met de bestaande Identity-configuratie.

### Uitgevoerde testen

- Registratie van een nieuwe gebruiker.
- Validatie van verplichte velden.
- Controle van de wachtwoordvereisten.
- Controle van de wachtwoordbevestiging.
- Automatische toekenning van de rol Member.
- Doorverwijzing naar de bevestigingspagina.

Resultaat: geslaagd.

---

## 12/12/2026 - Aangepaste login

- Tool: ChatGPT
- Prompt: Verdergaan met de authenticatie van
  TheSilhouette na de registratie.
- Doel: een aangepast en beveiligd loginformulier
  implementeren.

### Betrokken bestanden

- Areas/Identity/Pages/Account/Login.cshtml
- Areas/Identity/Pages/Account/Login.cshtml.cs
- Views/Shared/_Layout.cshtml

### Gebruikte concepten

- SignInManager
- UserManager
- Cookie-authenticatie
- Account lockout
- ModelState-validatie
- TempData
- Veilige redirects

### Eigen aanpassingen

Ik heb het loginformulier geïntegreerd in mijn
MVC-applicatie en aangepast aan de bestaande
Identity-configuratie.

Na een succesvolle login wordt een persoonlijk
welkomstbericht weergegeven.

Ik heb gecontroleerd of ongeldige inloggegevens
worden geweigerd en of de gebruiker correct wordt
doorgestuurd na het aanmelden.

### Uitgevoerde testen

- Aanmelden met geldige inloggegevens.
- Aanmelden met een verkeerd wachtwoord.
- Weigeren van ongeldige accounts.
- Weergave van het welkomstbericht.
- Correct afmelden.
- Controle van accountblokkering.

Resultaat: geslaagd.

---

## 12/12/2026 - Persoonlijk gebruikersprofiel

- Tool: ChatGPT
- Prompt: Verdergaan met de implementatie van
  het persoonlijke gebruikersprofiel.
- Doel: gebruikers hun persoonlijke gegevens
  laten raadplegen en wijzigen.

### Betrokken bestanden

- Areas/Identity/Pages/Account/Manage/Index.cshtml
- Areas/Identity/Pages/Account/Manage/Index.cshtml.cs
- Views/Shared/_LoginPartial.cshtml

### Gebruikte concepten

- ASP.NET Core Identity
- Razor Pages
- UserManager
- SignInManager
- Data Annotations
- Gebruikersinstellingen
- Culture cookies

### Eigen aanpassingen

Ik heb het profiel uitgebreid met de persoonlijke
gegevens die tijdens de registratie worden gevraagd.

Gebruikers kunnen hun voornaam, familienaam en
voorkeurstaal wijzigen.

Ik heb ook de navigatie aangepast zodat de voornaam
van de aangemelde gebruiker wordt weergegeven.

### Uitgevoerde testen

- Gebruikersprofiel openen.
- Persoonlijke gegevens wijzigen.
- Voorkeurstaal wijzigen.
- Gewijzigde gegevens opnieuw ophalen.
- Bescherming van de profielpagina tegen
  niet-aangemelde gebruikers.

Resultaat: geslaagd.

---

## 12/12/2026 - SMTP en e-mailverificatie

- Tool: ChatGPT
- Prompt: Ondersteuning bij het configureren van
  een echte e-mailservice voor accountverificatie.
- Doel: gebruikers hun e-mailadres laten bevestigen
  via een echte verificatiemail.

### Betrokken bestanden

- Services/EmailSender.cs
- Program.cs
- Lokale User Secrets-configuratie

### Gebruikte concepten

- SMTP
- IEmailSender
- Dependency injection
- E-mailverificatietokens
- User Secrets
- IConfiguration
- Asynchrone verwerking
- Logging

### Eigen aanpassingen

Ik heb de SMTP-service geconfigureerd met Gmail
en een Google-appwachtwoord.

De vertrouwelijke gegevens worden lokaal opgeslagen
via User Secrets en niet in de publieke GitHub-repository.

Tijdens het testen ondervond ik een probleem met
de poort van de bevestigingslink. Ik heb mijn
ontwikkelingsomgeving aangepast zodat de applicatie
via HTTPS op poort 7002 bereikbaar is.

### Uitgevoerde testen

- Registratie met een geldig e-mailadres.
- Ontvangst van een echte bevestigingsmail.
- Openen van de bevestigingslink.
- Bevestigen van het gebruikersaccount.
- Aanmelden na e-mailbevestiging.
- Weigeren van een niet-bevestigd account.

Resultaat: geslaagd.

---

## 12/12/2026 - Gebruikersbeheer

- Tool: ChatGPT
- Prompt: "okay on continue", als vervolg op
  de werkende authenticatie van TheSilhouette.
- Doel: gebruikersbeheer en rolgebaseerde
  beveiliging implementeren.

### Betrokken bestanden

- Controllers/UsersController.cs
- Models/ViewModels/UserAdminViewModel.cs
- Views/Users/Index.cshtml
- Views/Shared/_Layout.cshtml
- Program.cs

### Gebruikte concepten

- Role-based authorization
- LINQ method syntax
- LINQ query syntax
- Dependency injection
- ViewModels
- Account lockout
- Security stamps
- Databanktransacties
- CSRF-beveiliging
- Logging

### Eigen aanpassingen

Ik heb het gebruikersbeheer geïntegreerd in
de navigatie van TheSilhouette.

De administrator kan gebruikers raadplegen,
rollen wijzigen en accounts blokkeren of
deblokkeren.

De moderator beschikt over leesrechten, terwijl
een gewone gebruiker geen toegang heeft tot
het administratieve gedeelte.

Tijdens de implementatie ontstond een probleem
met de lay-out van de navigatie. Ik heb de
structuur van het layoutbestand gecorrigeerd
en het menu opnieuw getest.

### Uitgevoerde testen

- Gebruikerslijst openen als Admin.
- Gebruikersrollen wijzigen.
- Een gebruiker blokkeren.
- Aanmelding van een geblokkeerde gebruiker weigeren.
- Een bestaande sessie ongeldig maken.
- Een gebruiker deblokkeren.
- Toegang controleren als Moderator.
- Toegang weigeren als Member.
- Wijzigingen aan de eigen administratorrol weigeren.

Resultaat: geslaagd.

---

## 12/12/2026 - CRUD kledingcategorieën

- Tool: ChatGPT
- Prompt: "go go", als vervolg op het gebruikersbeheer.
- Doel: ondersteuning bij het implementeren van
  CRUD-functionaliteiten voor kledingcategorieën.

### Betrokken bestanden

- Controllers/CategoriesController.cs
- Views/Categories/Index.cshtml
- Views/Categories/Create.cshtml
- Views/Categories/Edit.cshtml
- Views/Categories/Details.cshtml
- Views/Categories/Delete.cshtml
- Views/Categories/_CategoryForm.cshtml
- Views/Shared/_Layout.cshtml

### Gebruikte concepten

- MVC
- CRUD
- Entity Framework Core
- LINQ
- Partial Views
- Dependency injection
- Asynchrone verwerking
- Role-based authorization
- ModelState-validatie
- CSRF-beveiliging
- Logging
- Exception handling
- Referentiële integriteit

### Eigen aanpassingen

Ik heb de categorieën afgestemd op het onderwerp
van mijn applicatie, namelijk een digitale kledingkast.

Ik heb de CRUD-functionaliteiten geïntegreerd
en gecontroleerd welke acties beschikbaar zijn
voor iedere gebruikersrol.

De twaalf standaardcategorieën worden beschermd
tegen verwijdering en naamswijziging, zodat er
geen problemen ontstaan met de databankseeding.

Voor Create en Edit gebruik ik een gedeelde
Partial View om dubbele code te vermijden.

### Uitgevoerde testen

- Alle standaardcategorieën raadplegen.
- Een nieuwe categorie aanmaken.
- Categoriedetails bekijken.
- Een categorie wijzigen.
- Een categorie verwijderen.
- Dubbele categorienamen weigeren.
- Lege verplichte velden weigeren.
- Standaardcategorieën beschermen.
- Categorieën met gekoppelde kleding beschermen.
- Rechten van Admin, Moderator en Member controleren.

Resultaat: geslaagd.

---

## 12/12/2026 - Persoonlijke kledingkast

- Tool: ChatGPT
- Prompt: "op next", als vervolg op het CRUD
  van kledingcategorieën.
- Doel: ondersteuning bij het implementeren
  van een persoonlijke digitale kledingkast.

### Betrokken bestanden

- Controllers/ClothingItemsController.cs
- Models/ViewModels/ClothingItemFormViewModel.cs
- Services/ClothingImageService.cs
- Views/ClothingItems/
- Views/Shared/_Layout.cshtml
- Program.cs
- .gitignore

### Gebruikte concepten

- MVC en CRUD
- Entity Framework Core
- LINQ en IQueryable
- Dependency injection
- ViewModels
- Data Annotations
- Bestandsuploads
- Bestandsvalidatie
- Role-based authorization
- Controle van gegevenseigendom
- Zoeken en filteren
- Asynchrone verwerking
- Partial Views
- Logging en exception handling

### Eigen aanpassingen

Ik heb de kledingkast aangepast aan de
functionaliteiten van mijn project.

Een kledingstuk bevat een naam, categorie,
kleur, merk, maat, seizoen, beschrijving
en eventueel een foto.

Ik heb een zoekfunctie en categoriefilter
toegevoegd om kledingstukken gemakkelijker
terug te vinden.

De afbeeldingen worden buiten wwwroot opgeslagen
en zijn enkel toegankelijk na controle van
de eigenaar.

Ik heb de uploadfunctionaliteit getest met
afbeeldingen en gecontroleerd of ongeldige
bestanden worden geweigerd.

### Uitgevoerde testen

- Persoonlijke kledingstukken raadplegen.
- Een kledingstuk toevoegen.
- Details bekijken.
- Een kledingstuk wijzigen.
- Een foto uploaden.
- Een bestaande foto vervangen.
- Zoeken op naam, kleur of merk.
- Filteren op categorie.
- Een kledingstuk verwijderen.
- Ongeldige bestandsformaten weigeren.
- Bestanden groter dan 5 MB weigeren.
- Gegevensisolatie tussen verschillende gebruikers.
- Onbevoegde toegang tot privéfoto's weigeren.

Resultaat: geslaagd.

---

## 12/12/2026 - Outfitbeheer

- Tool: ChatGPT
- Prompt: "next", als vervolg op de persoonlijke
  kledingkast van TheSilhouette.
- Doel: ondersteuning bij het implementeren van
  CRUD-functionaliteiten voor persoonlijke outfits.

### Betrokken bestanden

- Controllers/OutfitsController.cs
- Models/ViewModels/OutfitFormViewModel.cs
- Views/Outfits/
- Views/Shared/_Layout.cshtml

### Gebruikte concepten

- MVC en CRUD
- Many-to-many relaties
- Samengestelde primaire sleutels
- Entity Framework Core
- LINQ
- Include en ThenInclude
- ViewModels
- Partial Views
- Data Annotations
- Role-based authorization
- Controle van gegevenseigendom
- Asynchrone verwerking
- Favorieten en zoekfilters
- Logging en exception handling

### Eigen aanpassingen

Ik heb een functionaliteit toegevoegd waarmee
gebruikers kledingstukken uit hun persoonlijke
garderobe kunnen combineren tot outfits.

Ik heb een visueel selectieformulier geïntegreerd
waarbij meerdere kledingstukken kunnen worden
geselecteerd.

Via de tussentabel OutfitItems worden outfits
en kledingstukken aan elkaar gekoppeld.

Gebruikers kunnen outfits aanpassen, verwijderen,
opzoeken en toevoegen aan hun favorieten.

### Uitgevoerde testen

- Een outfit aanmaken met meerdere kledingstukken.
- Bestaande outfits raadplegen.
- Foto's van gekoppelde kledingstukken weergeven.
- De samenstelling van een outfit wijzigen.
- Een outfit toevoegen aan favorieten.
- Een outfit verwijderen uit favorieten.
- Zoeken en filteren op favorieten.
- Een outfit zonder kledingstukken weigeren.
- Een outfit verwijderen zonder de kledingstukken
  zelf te verwijderen.
- Gegevensisolatie tussen verschillende gebruikers.

Resultaat: geslaagd.

---

## 12/12/2026 - Middleware en globale foutafhandeling

- Tool: ChatGPT
- Prompt: "go go", als vervolg op het outfitbeheer.
- Doel: ondersteuning bij het implementeren van
  eigen middleware, logging en globale foutafhandeling.

### Betrokken bestanden

- Middleware/RequestLoggingMiddleware.cs
- Controllers/HomeController.cs
- Views/Shared/Error.cshtml
- Program.cs

### Gebruikte concepten

- Custom middleware
- HTTP request pipeline
- RequestDelegate
- Dependency injection
- Stopwatch
- Structured logging
- HTTP-statuscodes
- Exception handling
- Request identifiers
- Development- en Production-omgevingen

### Eigen aanpassingen

Ik heb een eigen middleware geïntegreerd die
HTTP-aanvragen, statuscodes, uitvoeringstijden
en unieke RequestIds registreert.

Ik heb de voorgestelde foutpagina aangepast
aan de structuur van mijn MVC-project, waarin
Error.cshtml zich in Views/Shared bevindt.

Ik heb een tijdelijke methode gebruikt om
een serverfout te simuleren in Production.

Na het testen heb ik deze methode verwijderd
en mijn ontwikkelingsomgeving opnieuw ingesteld.

### Uitgevoerde testen

- Registratie van HTTP-aanvragen.
- Registratie van de uitvoeringstijd.
- Registratie van HTTP-statuscodes.
- Controle van de unieke RequestId.
- Registratie van een 404-fout.
- Test van een interne serverfout.
- Weergave van de aangepaste foutpagina.
- Controle dat technische informatie niet aan
  de eindgebruiker wordt getoond.
- Verwijderen van de tijdelijke testmethode.

Resultaat: geslaagd.

---

## 12/12/2026 - REST API authenticatie

- Tool: ChatGPT
- Prompt: "azy next", als vervolg op de middleware
  en globale foutafhandeling.
- Doel: ondersteuning bij het implementeren van
  REST API-authenticatie voor de toekomstige
  MAUI-applicatie.

### Betrokken bestanden

- Controllers/Api/AuthController.cs
- Models/DTOs/AuthDtos.cs
- Controllers/HomeController.cs
- Program.cs

### Gebruikte concepten

- REST API
- HTTP-methodes en statuscodes
- JSON
- Data Transfer Objects
- ASP.NET Core Identity
- Bearer Token-authenticatie
- Policy-based authorization
- Security stamps
- Dependency injection
- Account lockout
- E-mailverificatie
- Asynchrone verwerking
- Databanktransacties

### Eigen aanpassingen

Ik heb de REST API geïntegreerd met het
bestaande Identity-systeem.

Hierdoor kunnen de MVC-webapplicatie en de
toekomstige MAUI-applicatie dezelfde
gebruikersaccounts en databank gebruiken.

Ik heb de endpoints getest met curl via een
tweede CMD-terminal terwijl de applicatie
actief was.

Ik heb geleerd hoe ik een Bearer Token kan
gebruiken in de Authorization-header van
een HTTP-aanvraag.

De foutafhandeling werd uitgebreid zodat
de API in Production JSON-foutmeldingen
terugstuurt in plaats van HTML-pagina's.

### Uitgevoerde testen

- Aanmelden via de REST API: HTTP 200 OK.
- Gebruikersprofiel ophalen: HTTP 200 OK.
- Nieuwe gebruiker registreren: HTTP 201 Created.
- Correcte herkenning van de Admin-rol.
- Automatische toekenning van de rol Member.
- Verkeerd wachtwoord weigeren: HTTP 401.
- Aanvraag zonder token weigeren: HTTP 401.
- E-mailverificatie controleren.
- Niet-bevestigde accounts weigeren.
- Geblokkeerde accounts weigeren.
- Bestaande tokens ongeldig maken na blokkering.
- Aanwezigheid van de unieke RequestId.

Resultaat: geslaagd.

---

## 13/12/2026 - REST API kledingkast en categorieën

- Tool: ChatGPT
- Prompt: "okay go", als vervolg op de REST API
  authenticatie van TheSilhouette.
- Doel: een beveiligde REST API implementeren
  voor kledingstukken, categorieën en foto's.

### Betrokken bestanden

- Controllers/Api/CategoriesApiController.cs
- Controllers/Api/ClothingApiController.cs
- Models/DTOs/WardrobeDtos.cs

### Gebruikte concepten

- REST API en CRUD
- GET, POST, PUT en DELETE
- HTTP-statuscodes
- JSON
- Data Transfer Objects
- Data Annotations
- Bearer Token-authenticatie
- Policy-based authorization
- Controle van gegevenseigendom
- Entity Framework Core
- LINQ
- Dependency injection
- Multipart/form-data
- Bestandsuploads
- Asynchrone verwerking
- Logging en exception handling

### Eigen aanpassingen

Ik heb de bestaande functionaliteiten van
de persoonlijke kledingkast toegankelijk
gemaakt via REST API-endpoints.

Ik heb de API getest met curl en gecontroleerd
of wijzigingen ook zichtbaar waren in de
MVC-webapplicatie.

Tijdens het testen gebruikte ik aanvankelijk
een verkeerd identificatienummer van een
kledingstuk. Ik heb de JSON-response opnieuw
gecontroleerd en het juiste ID gebruikt.

Hierdoor heb ik beter leren werken met
primaire sleutels en API-responses.

Ik heb ook gecontroleerd of de aangemelde
gebruiker enkel toegang heeft tot zijn
eigen kledingstukken en afbeeldingen.

### Uitgevoerde testen

- Categorieën ophalen: HTTP 200 OK.
- Persoonlijke kledingstukken ophalen: HTTP 200 OK.
- Nieuw kledingstuk aanmaken: HTTP 201 Created.
- Kledingstuk wijzigen: HTTP 200 OK.
- Synchronisatie tussen REST API en MVC.
- Afbeelding uploaden: HTTP 200 OK.
- Afbeelding downloaden.
- Zoeken en filteren.
- Aanvragen zonder token weigeren: HTTP 401.
- Toegang tot kleding van andere gebruikers
  weigeren: HTTP 404.
- Toegang tot privéfoto's weigeren: HTTP 404.
- Afbeelding verwijderen: HTTP 204 No Content.
- Kledingstuk verwijderen: HTTP 204 No Content.

Resultaat: geslaagd.

---

## 13/12/2026 - REST API outfitbeheer

- Tool: ChatGPT
- Prompt: "cest fait", als vervolg op de REST API
  voor kledingstukken en categorieën.
- Doel: ondersteuning bij het implementeren
  van REST API-functionaliteiten voor outfits
  en favorieten.

### Betrokken bestanden

- Controllers/Api/OutfitsApiController.cs
- Models/DTOs/OutfitDtos.cs

### Hergebruikte componenten

- ApplicationDbContext
- ApplicationUser
- Outfit
- OutfitItem
- ClothingItem
- ApiAccess authorization policy

### Gebruikte concepten

- REST API en CRUD
- GET, POST, PUT, PATCH en DELETE
- HTTP-statuscodes
- JSON
- Data Transfer Objects
- Data Annotations
- Many-to-many relaties
- Samengestelde primaire sleutels
- Entity Framework Core
- LINQ en IQueryable
- Include en ThenInclude
- Dependency injection
- Bearer Token-authenticatie
- Controle van gegevenseigendom
- Asynchrone verwerking
- Logging en exception handling

### Eigen aanpassingen

Ik heb de outfitfunctionaliteiten uitgebreid
met een REST API, zodat deze later ook via
de MAUI-applicatie gebruikt kunnen worden.

Ik heb de bestaande many-to-many relatie
tussen outfits en kledingstukken hergebruikt.

Voor het wijzigen van de favorietenstatus
wordt een PATCH-aanvraag gebruikt, omdat
slechts één eigenschap wordt aangepast.

Ik heb met curl gecontroleerd of de
verschillende endpoints correct werken
en of wijzigingen zichtbaar zijn in de
MVC-webapplicatie.

### Uitgevoerde testen

- Outfits ophalen: HTTP 200 OK.
- Een outfit aanmaken: HTTP 201 Created.
- Outfitdetails ophalen: HTTP 200 OK.
- De samenstelling wijzigen: HTTP 200 OK.
- Favorieten aanpassen via PATCH: HTTP 200 OK.
- Zoeken op naam.
- Filteren op favorieten.
- Een lege outfit weigeren: HTTP 400.
- Een aanvraag zonder token weigeren: HTTP 401.
- Toegang tot outfits van andere gebruikers
  weigeren: HTTP 404.
- Kledingstukken van andere gebruikers
  weigeren: HTTP 400.
- Synchronisatie tussen REST API en MVC.
- Outfit verwijderen: HTTP 204 No Content.
- Controleren of de kledingstukken na
  verwijdering van een outfit behouden blijven.

Resultaat: geslaagd.

---

## 13/12/2026 - REST API tokenvernieuwing

- Tool: ChatGPT
- Prompt: "okay", als vervolg op de REST API
  voor outfits en favorieten.
- Doel: een beveiligd mechanisme implementeren
  waarmee authenticatietokens vernieuwd kunnen
  worden zonder opnieuw aan te melden.

### Betrokken bestanden

- Models/DTOs/AuthDtos.cs
- Controllers/Api/AuthController.cs

### Gebruikte concepten

- Bearer Token-authenticatie
- Access tokens
- Refresh tokens
- Token expiration
- Security stamp validation
- Account lockout
- Role-based authorization
- IOptionsMonitor
- Dependency injection
- ASP.NET Core Data Protection
- Asynchrone verwerking
- Structured logging

### Beveiliging

Het access token is 30 minuten geldig.
Het refresh token is 7 dagen geldig.

Bij het vernieuwen van tokens wordt gecontroleerd
of het token geldig is, of de gebruiker nog bestaat
en of het account toegang heeft tot de applicatie.

### Eigen aanpassingen

Ik heb het refresh-endpoint geïntegreerd in
de bestaande AuthController.

Ik heb geleerd wat het verschil is tussen
een access token en een refresh token.

Ik heb de tokens getest via CMD en
gecontroleerd of nieuwe tokens toegang
geven tot de beveiligde API-endpoints.

Tijdens de beveiligingstest kreeg ik
aanvankelijk HTTP 200 OK bij het vernieuwen
van een Member-token.

Ik heb de accountstatus gecontroleerd en
de test opnieuw uitgevoerd nadat het
Member-account correct geblokkeerd was.

Daarna heb ik bevestigd dat geblokkeerde
gebruikers geen nieuwe tokens kunnen ontvangen.

### Uitgevoerde testen

- Aanmelden via de REST API.
- Een access token en refresh token ontvangen.
- Geldige tokens vernieuwen: HTTP 200 OK.
- Het gebruikersprofiel ophalen met een
  nieuw access token.
- De kledingkast ophalen met een nieuw token.
- Outfits ophalen met een nieuw token.
- Een ongeldig refresh token weigeren:
  HTTP 401 Unauthorized.
- Een geblokkeerde gebruiker weigeren:
  HTTP 401 Unauthorized.
- Een oude sessie na deblokkering weigeren.
- Opnieuw aanmelden na deblokkering.

Resultaat: geslaagd.

### Beperkingen

Er is nog geen afzonderlijke opslag of eenmalig
gebruik van refresh tokens geïmplementeerd.

Bij de uiteindelijke hosting moeten de Data
Protection-sleutels veilig en persistent
worden opgeslagen.

---

## Algemene reflectie

Doorheen de ontwikkeling van TheSilhouette
heeft AI mij geholpen om technische concepten
beter te begrijpen en problemen op te lossen.

Vooral het werken met Identity, databankrelaties,
gebruikersrechten en REST API's was leerzaam.

Ik heb geleerd hoe belangrijk het is om niet
alleen te controleren of een functionaliteit
werkt, maar ook of onbevoegde gebruikers
geen toegang krijgen tot persoonlijke gegevens.

Tijdens de ontwikkeling heb ik verschillende
problemen moeten oplossen, zoals incompatibele
scaffolding-tools, problemen met lokale poorten,
fouten in de navigatie en het gebruik van
verkeerde identificatienummers.

Ik heb de functionaliteiten lokaal getest
via de browser en CMD. Voor de REST API heb
ik gebruikgemaakt van curl.

De wijzigingen worden per ontwikkelingsfase
opgeslagen via Git en gepubliceerd op GitHub.

AI werd gebruikt als ondersteuning bij de
ontwikkeling. Ik blijf zelf verantwoordelijk
voor het begrijpen, testen en verdedigen
van de geïmplementeerde functionaliteiten.

## 13/12/2026 - AJAX en dynamische gebruikersinterface

- Tool: ChatGPT
- Bron: https://chatgpt.com/
- Prompt: "go", als vervolg op de REST API
  en het ontwikkelingsplan van TheSilhouette.

### Doel

AJAX implementeren op twee verschillende pagina's
om de gebruikerservaring te verbeteren en te
voldoen aan de technische projectvereisten.

De gebruiker kan kledingstukken zoeken, filteren
en outfits aan favorieten toevoegen zonder
de volledige pagina opnieuw te laden.

### Betrokken bestanden

- Controllers/ClothingItemsController.cs
- Controllers/OutfitsController.cs
- Views/ClothingItems/Index.cshtml
- Views/ClothingItems/_ClothingResults.cshtml
- Views/Outfits/Index.cshtml
- wwwroot/js/wardrobe.js
- wwwroot/js/outfits.js

### Gebruikte concepten

- AJAX
- JavaScript Fetch API
- Async en await
- DOM-manipulatie
- Event listeners
- Debouncing
- AbortController
- Partial Views
- JSON-responses
- HTTP GET en POST
- FormData
- CSRF-beveiliging
- Role-based authorization
- Controle van gegevenseigendom
- Exception handling

### Eigen aanpassingen

Ik heb de voorgestelde AJAX-functionaliteiten
geïntegreerd in de bestaande MVC-structuur
van TheSilhouette.

Voor de persoonlijke kledingkast heb ik de
weergave van kledingstukken verplaatst naar
een afzonderlijke Partial View.

De zoekfunctie en categoriefilter werken
via asynchrone aanvragen. Hierbij wordt enkel
het gedeelte met de zoekresultaten bijgewerkt.

Om onnodige aanvragen tijdens het typen te
vermijden, wordt een debounce van 350
milliseconden gebruikt.

Oudere aanvragen worden geannuleerd via
AbortController, zodat verouderde resultaten
geen nieuwere resultaten kunnen overschrijven.

Voor de outfitpagina heb ik de bestaande
favorietenfunctionaliteit uitgebreid met
een JSON-response.

De kleur en inhoud van het hartje worden
aangepast op basis van het antwoord van
de server.

Wanneer enkel favoriete outfits worden
weergegeven, verdwijnt een outfit automatisch
uit de lijst wanneer deze niet langer
een favoriet is.

Ik heb de bestaande gebruikersbeveiliging
en CSRF-controle behouden.

### Testplan

- Dynamisch zoeken in de kledingkast.
- Filteren op kledingcategorie.
- Zoekopdrachten combineren met categorieën.
- De filters opnieuw instellen.
- Snel na elkaar verschillende zoekopdrachten uitvoeren.
- Een outfit toevoegen aan favorieten.
- Een outfit verwijderen uit favorieten.
- De opgeslagen favorieten controleren na herladen.
- AJAX-aanvragen controleren via de browserontwikkelaarstools.
- Onbevoegde toegang tot persoonlijke gegevens weigeren.
- De normale formulieren zonder JavaScript controleren.

### Uitgevoerde testen

- Dynamisch zoeken zonder paginavernieuwing.
- Automatisch filteren op kledingcategorie.
- Zoekopdrachten combineren met categoriefilters.
- Actieve filters opnieuw instellen.
- Zoekopdrachten zonder resultaten verwerken.
- Snel opeenvolgende zoekopdrachten uitvoeren.
- Outfits toevoegen aan favorieten via AJAX.
- Outfits verwijderen uit favorieten via AJAX.
- Favorieten behouden na het herladen van de pagina.
- AJAX-aanvragen controleren via de ontwikkelaarstools.
- Controle van gebruikersrechten en gegevensisolatie.
- Formulieren controleren zonder JavaScript.

Resultaat: alle testen zijn geslaagd.