## 11/12/2026 - Identity-configuratie

- Tool: ChatGPT
- Bron: https://chatgpt.com/
- Prompt: "go go", als vervolg op het stappenplan
  voor TheSilhouette.
- Doel: ondersteuning bij de configuratie van
  Identity, gebruikersrollen en accountbeveiliging.

### Betrokken bestanden

- Program.cs
- Views/Shared/_LoginPartial.cshtml

## 11/12/2026 - SQL Server Express en migraties

- Tool: ChatGPT
- Bron: https://chatgpt.com/
- Prompt: Screenshot van de succesvolle installatie
  van SQL Server 2025 Express.
- Doel: de databaseverbinding configureren en
  EF Core-migraties uitvoeren.

### Technische keuze

SQL Server Express wordt lokaal gebruikt als
ontwikkelingsdatabank in plaats van LocalDB.

### Betrokken bestanden

- appsettings.json
- Data/Migrations/

## 11/12/2026 - Basisgegevens en databankseeding

- Tool: ChatGPT
- Bron: https://chatgpt.com/
- Prompt: Terminaloutput van de geslaagde
  EF Core-migraties, als vervolg op het projectplan.
- Doel: ondersteuning bij het implementeren
  van asynchrone databankseeding.

### Betrokken bestanden

- Data/DbSeeder.cs
- Program.cs

### Gebruikte concepten

- Asynchrone verwerking
- Dependency injection
- RoleManager
- LINQ
- Logging
- Exception handling

## 11/12/2026 - Aangepaste registratie

- Tool: ChatGPT
- Bron: https://chatgpt.com/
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

Aan te vullen na eigen controle, aanpassing
en uitvoering van de testen.

## 12/12/2026 - CRUD kledingcategorieën

- Tool: ChatGPT
- Bron: https://chatgpt.com/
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

Aan te vullen na eigen controle, aanpassingen
en uitvoering van de testen.

## 12/12/2026 - Persoonlijke kledingkast

- Tool: ChatGPT
- Bron: https://chatgpt.com/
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

Aan te vullen na eigen controle, aanpassingen
en uitvoering van de testen.

## 12/12/2026 - Outfitbeheer

- Tool: ChatGPT
- Bron: https://chatgpt.com/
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

Aan te vullen na eigen controle, aanpassingen
en uitvoering van de testen.

### Uitgevoerde testen

- Categorieën ophalen: HTTP 200 OK.
- Persoonlijke kledingstukken ophalen: HTTP 200 OK.
- Nieuw kledingstuk aanmaken: HTTP 201 Created.
- Synchronisatie tussen de REST API en de
  MVC-webapplicatie succesvol gecontroleerd.

## Identity en autorisatie

- Microsoft Learn - Configure ASP.NET Core Identity
  https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration

- Microsoft Learn - Role-based authorization
  https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles