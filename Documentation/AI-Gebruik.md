# AI-gebruik — TheSilhouette

**Student:** Salma Benhadi  
**Opleiding:** Graduaat Programmeren — .NET Advanced  
**Project:** TheSilhouette — ASP.NET Core MVC (.NET 11)  
**Stand:** 15 december 2026, tot en met fase 19.3 (teststatus nog aan te vullen)  
**Repository:** https://github.com/benhadiSalma/TheSilhouette

[Bronnen en technische referenties](Bronnen.md)

## 1. Transparantie en werkwijze

Ik ontwikkel een digitale kledingkast waarin gebruikers hun kleding, categorieën en outfits kunnen beheren. Mijn eigen concept omvat een luxueuze dressingomgeving, persoonlijke stijlkeuzes en visuele kledingzoekopdrachten. Ik heb ChatGPT gebruikt als programmeer- en ontwerpassistent bij de planning, het schrijven van volledige codebestanden, het oplossen van fouten, het maken van installatiepakketten en het opstellen van documentatie. De AI-bijdrage gaat dus verder dan alleen spellingcontrole of algemene uitleg.

De functionele en visuele keuzes zijn in overleg gemaakt. Mijn eigen bijdrage bestaat onder meer uit het bepalen van het concept, het kiezen en afwijzen van ontwerpvoorstellen, het installeren en configureren van de toepassing, het uitvoeren van lokale tests, het terugkoppelen van foutmeldingen en het beslissen welke functionaliteiten ik wil toevoegen. Ik schrijf geen handmatige codewijzigingen aan mezelf toe wanneer de code door AI werd opgesteld.

De onderstaande prompts zijn samenvattingen van de opdrachten uit de gesprekken, behalve waar uitdrukkelijk een letterlijk citaat staat. Dit is een geconsolideerde reconstructie van het projectlogboek; het is geen woordelijk transcript van alle gesprekken. De teststatus maakt onderscheid tussen een lokale bevestiging, een controle van een losstaand pakket of een maquette en nog uit te voeren tests.

## 2. Fasen 1–5 — Projectopzet, modellen en databank

**Prompt / opdracht:** Help mij de opdracht stapsgewijs uitwerken als een ASP.NET Core MVC-project met Identity, Entity Framework Core, SQL Server, relaties en asynchrone verwerking. Geef de bestanden en terminalcommando's en vermeld wanneer ik moet committen en pushen.

**AI-bijdrage:** Voorstel voor een MVC-structuur, configuratie van .NET en EF Core, modelklassen, relaties, migraties en seeding. De modellen omvatten `ApplicationUser`, `Category`, `ClothingItem`, `Outfit` en `OutfitItem`. De laatste klasse vormt de koppeling tussen outfits en kledingstukken met een samengestelde sleutel. Validatieregels worden onder meer met DataAnnotations vastgelegd. De databankcontext bevat de relaties en de unieke categorienaam.

**Eigen aanpassingen en keuzes:** Ik koos voor een digitale kledingkast met persoonlijke kledingstukken en herbruikbare outfits in plaats van een algemene webshop. Ik installeerde SQL Server Express en gebruikte de lokale instantie `SQLEXPRESS` in plaats van alleen LocalDB. Ik voerde de EF-migraties en de build uit in mijn Windows-omgeving. Ik vroeg om CMD-compatibele instructies en regelmatige Git-commits. Voor de demo koos ik herkenbare kledingcategorieën en voorbeeldoutfits; de demogegevens blijven optioneel en gescheiden van echte gebruikersgegevens.

**Testresultaten:** De lokale projectopzet, databankverbinding en Identity- en kledingkastmigraties zijn bevestigd. De eerdere gevraagde tests tot en met fase 15.4 werden door mij als uitgevoerd en geslaagd bevestigd. De publiek bereikbare databank is nog niet ingericht of gevalideerd.

## 3. Fasen 6–10 — Identity, e-mail en rollen

**Prompt / opdracht:** Maak registratie, login en profielbeheer met eigen gebruikersvelden, e-mailbevestiging, drie rollen en beveiligd gebruikersbeheer. Zorg dat wachtwoorden en API-sleutels niet in GitHub komen.

**AI-bijdrage:** Configuratie van ASP.NET Core Identity met `ApplicationUser`, `Admin`, `Moderator` en `Member`. Eigen Razor Pages voor registratie, login en profielbeheer; automatische toekenning van Member bij registratie; bevestigingstokens en SMTP-e-mailservice. Voorgesteld gebruikersbeheer met rolwijzigingen, blokkeren/deblokkeren, autorisatie, antiforgery en bescherming tegen ongewenste zelfwijziging. De security stamp helpt gewijzigde toegangsrechten te laten doorwerken.

**Eigen aanpassingen en keuzes:** Ik gebruikte voornaam, achternaam en voorkeurstaal als eigen gebruikersvelden. Ik configureerde de SMTP-instellingen via User Secrets, testte de werkelijke bevestigingsmail en volgde de oplossingen voor de SMTP- en scaffoldproblemen. Ik wilde geen technische bevestigingstoken op de registratiepagina tonen. Ik behield drie verschillende rollen en een onderscheid tussen de rechten van een beheerder en een moderator.

**Testresultaten:** Registratie, ontvangst van de bevestigingsmail, bevestiging van het account en de gevraagde eerdere Identity- en roltests zijn lokaal als geslaagd bevestigd. User Secrets zijn bedoeld voor lokale ontwikkeling; productiegeheimen moeten apart worden ingericht. Een volledige herhaling van de authenticatietests na de nieuwe vormgeving is nog nodig.

## 4. Fasen 11–14 — MVC CRUD, foto's, outfits en foutafhandeling

**Prompt / opdracht:** Werk het categoriebeheer, de persoonlijke kledingkast en outfitbeheer uit met volledige Razor CRUD, foto's, filters, favorieten, eigenaarscontrole en eigen middleware. Behoud de asynchrone verwerking.

**AI-bijdrage:** Controllers, ViewModels en Razor-views voor categorieën, kledingstukken en outfits; validatie van invoer, zoeken, selectiefilters en relaties. `ClothingImageService` controleert JPEG/PNG-bestanden, bewaart deze buiten de publieke webmap en gebruikt een beveiligde fotoactie. Outfits gebruiken meerdere kledingstukken via `OutfitItem`; de selectie wordt op eigenaar gecontroleerd. `RequestLoggingMiddleware` registreert verzoekinformatie en duur; fouten worden afgehandeld met een HTML-foutpagina of een API-probleemresponse.

**Eigen aanpassingen en keuzes:** Ik wilde dat elke gebruiker uitsluitend zijn eigen kleding en outfits beheert, dat categorieën en seizoenen bruikbaar zijn bij het filteren en dat outfitfavorieten snel toegankelijk zijn. Ik koos voor eigen kledingfoto's en een aparte outfitfunctie. Ik volgde de build- en teststappen en controleerde de resultaten van de uitgewerkte functies.

**Testresultaten:** De eerder gevraagde CRUD-, foto-, filter-, outfit- en autorisatietests tot en met fase 15.4 zijn door mij als geslaagd bevestigd. De status is gebaseerd op die bevestiging, niet op een nieuw onafhankelijk testrapport. De volledige regressietest na fase 18 en 19 blijft open.

## 5. Fase 15 — REST API voor een toekomstige mobiele client

**Prompt / opdracht:** Voorzie een beveiligde REST API voor een latere .NET MAUI-app. Ondersteun registratie, login, het eigen profiel, categorieën, kledingstukken, outfits en vernieuwing van de toegangstoken.

| Onderdeel | AI-bijdrage en technische uitwerking |
| --- | --- |
| 15.1 Authenticatie | `AuthController`, DTO's en een API-autorisatiebeleid met Identity Bearer-tokens, e-mailbevestiging, rollen en accountcontroles. |
| 15.2 Kleding en categorieën | Categorie-endpoints en persoonlijke kleding-CRUD met filters en beveiligde foto-endpoints. |
| 15.3 Outfits | Outfit-CRUD met validatie van de geselecteerde kledingstukken en een PATCH-endpoint voor de favorietenstatus. |
| 15.4 Refresh | Vernieuwing van toegangstokens na controle van geldigheid, security stamp, blokkering en rollen. |

**Eigen aanpassingen en keuzes:** Ik wilde dezelfde gegevens op het web en in de toekomstige mobiele toepassing gebruiken. Ik hield de API apart van de Razor-interface. Ik voerde de voorgestelde curl-requests uit in een tweede CMD-venster en controleerde de API-resultaten. Bij het testen van de kleding-API werd een verwarring met een kleding-ID rechtgezet. Bij de blokkeringstest controleerde ik de token opnieuw nadat het juiste account was geblokkeerd.

**Testresultaten:** Ik heb bevestigd dat alle gevraagde tests tot en met deze fase zijn uitgevoerd en geslaagd. De geslaagde verzoeken omvatten onder meer HTTP 200, HTTP 201, favorieten-PATCH en tokenvernieuwing. De huidige implementatie gebruikt de opaque Bearer-tokens van ASP.NET Core Identity, niet zelfgemaakte JWT's. De toegangstoken is ingesteld op 30 minuten en de refresh-token op zeven dagen. Herbruikbare refresh-tokens en de opslag van Data Protection-sleutels verdienen extra aandacht bij productiehosting. De MAUI-client is nog niet gebouwd.

## 6. Fase 16 — AJAX

**Prompt / opdracht:** Voeg AJAX toe op twee pagina's zonder de bestaande normale formulieren onbruikbaar te maken.

**AI-bijdrage:** Op de kledingkastpagina wordt de zoekopdracht met een korte vertraging via `fetch` uitgevoerd. De controller kan een Razor-partial teruggeven; een AbortController en revisiecontrole voorkomen dat oude antwoorden de nieuwste resultaten overschrijven. De outfitpagina kan via een POST met antiforgery-token een favoriet wijzigen zonder de volledige pagina te herladen. De normale formulierwerking blijft als terugval behouden.

**Eigen aanpassingen en keuzes:** Ik koos voor zoeken/filteren in de kledingkast en het wijzigen van favorieten als twee zinvolle interactieve acties. Ik wilde deze bestaande functies behouden tijdens de latere designaanpassingen.

**Testresultaten:** De implementatie werd lokaal afgerond en gecommit. Er is geen afzonderlijke volledige lijst van geslaagde AJAX-testgevallen beschikbaar in dit overzicht. Na de definitieve layout moeten beide functies opnieuw worden getest.

## 7. Fase 17 — Meertaligheid

### 17.1 Centrale taalkeuze

**Prompt / opdracht:** Maak de toepassing beschikbaar in Nederlands, Frans en Engels en laat de gebruiker van taal wisselen.

**AI-bijdrage:** `SharedResource`, drie `.resx`-bestanden, `IStringLocalizer`, RequestLocalization en een beveiligde taalactie. Een cookie bewaart de actieve taal; de taalvoorkeur van een aangemelde gebruiker wordt ook in het account bewaard. De gedeelde layout gebruikt resources voor de navigatie.

**Eigen aanpassingen:** Ik koos NL, FR en EN en testte de taalwissel in de navigatie. Ik gaf aan dat ook de outfitpagina's moesten worden vertaald.

**Testresultaten:** De navigatietaalwissel is bevestigd. Dit onderdeel staat in Git.

### 17.2 CRUD en AJAX-meldingen

**Prompt / opdracht:** Vertaal de kledingkast, outfits, categorieën, formulieren, vaste categorie- en seizoenwaarden en AJAX-meldingen. Geef volledige bestanden in plaats van losse aanpassingen.

**AI-bijdrage:** Uitbreiding van de resources, een `TranslateValue`-helper voor vaste waarden, vertaalde Razor-views en via data-attributen doorgegeven JavaScript-meldingen. Vaste databankwaarden blijven technisch ongewijzigd. Door gebruikers ingevoerde namen en beschrijvingen worden niet automatisch vertaald.

**Eigen aanpassingen:** Ik vroeg om volledige resourcebestanden nadat de XML-structuur door een onvolledige vervanging fout was gegaan. Ik verving de bestanden en voerde de build opnieuw uit. Ik stelde expliciet de vraag waarom de zelf ingevoerde tekst niet werd vertaald en behield deze tekst in de oorspronkelijke taal.

**Testresultaten:** Na de correctie van de dubbele XML-root werd een succesvolle build bevestigd. Het onderdeel is gecommit. Een pagina-per-pagina taalcontrole blijft nodig na fase 18 en 19.

### 17.3 Identity, gebruikersbeheer en validatie

**Prompt / opdracht:** Vervolg de lokalisatie voor registratie, login, profiel, gebruikersbeheer en gebruikersmeldingen.

**AI-bijdrage:** `AddDataAnnotationsLocalization`, `LocalizedIdentityErrorDescriber` en `LocalizedUiMessagesFilter` koppelen bekende validatie- en Identity-meldingen aan resources. Een PowerShell-installatiescript vult bestaande bestanden aan, bewaart een back-up buiten het project en maakt een overzicht van nog aanwezige letterlijke teksten.

**Eigen aanpassingen:** Ik installeerde het pakket en loste een compileerfout door dubbele klassen op: de uitgepakte installatiemap stond in de projectmap en werd door de SDK mee gecompileerd. Ik verplaatste deze naar Downloads en voerde `dotnet clean` en `dotnet build` uit.

**Testresultaten:** De build en lokale opstart zijn geslaagd; de startpagina gaf HTTP 200. De commit `932bc31` bevestigt dat deze fase op main stond vóór de laatste design- en AI-aanpassingen. Niet alle standaard Identity-pagina's of validatiefouten zijn individueel in alle drie talen bevestigd. Dit blijft een controlepunt.

## 8. Fase 18 — Eigen visuele identiteit: Salon Privé

**Doel:** Een digitale kledingkast ontwerpen die aanvoelt als een luxueuze fysieke dressing, niet als een generieke website of een typische AI-interface. De bestaande controllers, formulieren, authenticatie en AJAX moeten blijven werken.

### 18.1 Architecturale entree

**Prompt / opdracht:** Ontwerp een elegante dressing zonder foto op de startpagina. Laat de gebruiker het gevoel hebben een ruimte binnen te wandelen en voor verschillende materialen en kleuren kiezen.

**AI-bijdrage:** Razor-startpagina, SVG-architectuur, CSS-variabelen, thema-JavaScript en een materiaalstalenboek. De vijf thema's worden in de browser bewaard via localStorage. De bestaande taalactie wordt hergebruikt.

**Eigen keuzes:** Ik koos concept 03, de galerij in perspectief. Ik verving Atelier door Bordeaux en vroeg om een duidelijker roze Rosé. De uiteindelijke thema's zijn Champagne (standaard), Onyx, Bordeaux, Olive en Rosé. Ik wilde geen gewone dropdown maar miniatuurkastdeuren met materiaalstalen en metalen details. Ik wilde drie directe taalknoppen.

### 18.2 Dashboard, navigatie en interface

**Prompt / opdracht:** Trek het gekozen ontwerp door naar de ingelogde omgeving en maak het profiel, de knoppen, tabellen en filters minder vlak.

**Letterlijke feedback:** “pas mal mais cest mal travailler ya plein de bouton pas taffer juste trop epurer pareil pour la section profil etc le disgne est simplet”.

**AI-bijdrage:** `DashboardController`, `DashboardViewModel`, dashboardview, gedeelde layout, navigatiepartials en CSS/JS voor de interface. Het dashboard vraagt de gegevens van de aangemelde gebruiker op. Een aangepaste keuzelijst behoudt de oorspronkelijke select en het change-event voor de AJAX-filter.

**Eigen keuzes:** Ik wees de te sobere voorstellen af en vroeg om ingelaten invoervelden, meer diepte, herkenbare acties en meubelbeslag als visuele inspiratie.

### 18.3 Kledingkast, outfits en categorieën

**Prompt / opdracht:** Laat de kledingkast aanvoelen als een echte kast, met hangers en vakken. Behoud de mogelijkheid om kleding op een praktische manier te bekijken en outfits samen te stellen.

**AI-bijdrage:** Herwerking van overzichts- en detailviews voor kleding, outfits en categorieën met `collection.css` en `collection.js`. De weergavevoorkeur wordt lokaal bewaard. Bestaande filters, eigen foto's, favorieten en routes worden hergebruikt.

**Eigen keuzes:** Ik koos voor zichtbare kledinghangers, vakken en een alternatief catalogusoverzicht. Ik wilde de echte kledingfoto's van de gebruiker blijven gebruiken, niet fictieve foto's als echte data.

### 18.4 Immersieve aanmelding en Salon Privé

**Prompt / opdracht:** Werk ook login, registratie, account en gebruikersbeheer uit als onderdeel van dezelfde dressingervaring.

**AI-bijdrage:** Verschillende proefontwerpen en de uiteindelijke `Salon Privé`-architectuur met spiegelkader, kasten, verlichting, hangers en laden. De bestaande Identity-formulieren en autorisatie worden hergebruikt. Een aparte CSS-laag stuurt de weergave.

**Eigen keuzes:** Ik verwierp het eerste immersieve voorstel en koos vervolgens het Salon Privé-concept. Ik wilde een herkenbare spiegel, uitgewerkte kastdetails en een rijker geheel, zonder de werkende authenticatie te vervangen.

### 18.5 Luxury Components en Account Vanity

**Prompt / opdracht:** Werk de actieknoppen uit als meubelbeslag en maak van de accountpagina een luxueuze kaptafel.

**AI-bijdrage:** Decoratieve medaillons, CSS-actiestijlen, JavaScript dat ook via AJAX geladen knoppen kan versieren, en Razor-partials voor accountbeheer en privacy-links. De bestaande formulieren en acties blijven de functionele basis.

**Eigen keuzes:** Ik vond de gewone knoppen te eenvoudig en koos voor messingdetails, gegraveerde pictogrammen en zichtbare acties. Ik koos voor een kaptafel met spiegel, monogram en laden voor het account. De goedgekeurde aanmeldkamer en entree moesten behouden blijven.

### 18.6 Signature Finishes, Air & Structure en Open Navigation

**Prompt / opdracht:** Geef de acties vaste herkenbare kleuren, verwijder technische decoratieve nummers, maak de navigatie luchtiger, vermijd dubbele titels en laat de voorkeurenbalk inklappen.

**AI-bijdrage:** Extra CSS-lagen voor de actieknoppen, vrijstaand zijmenu en open bovenbalk. Het decoratieve databanknummer wordt uit de kledingkaart verwijderd zonder het route-ID te wijzigen. Een Razor-partial en JavaScript bewaren de zichtbaarheid van de voorkeurenbalk in localStorage. De knop gebruikt `aria-expanded` en `aria-controls`. De accountspiegel gebruikt de echte voornaam via Identity.

**Eigen keuzes:** Ik koos ivoor voor details, petrolblauw voor wijzigen en bordeauxrood voor verwijderen. Ik gaf op basis van mijn eigen schermafbeelding aan dat de zware boven- en zijbalk een opgesloten gevoel gaven. Ik wilde meer witruimte, geen herhaalde titels als Mijn account en Mijn profiel en de mogelijkheid om taal- en themabediening te verbergen. Ik aanvaardde het vrijstaande zijmenu en besliste daarna het design voorlopig af te sluiten.

### Testresultaten fase 18

- Tijdens de voorbereiding zijn verschillende zelfstandige HTML-maquettes in Chromium op desktop- en mobiele breedtes gecontroleerd. De vijf thema's, bepaalde menufuncties en afwezigheid van horizontale overflow zijn in die voorbeelden getest. De maquettes bevatten voorbeeldgegevens en bewijzen geen werking van ASP.NET of SQL Server.
- Voor Open Navigation is een gesimuleerde DOM-test van inklappen, uitklappen, herstel van de voorkeur en ARIA-status uitgevoerd; de echte browsercontrole van dat laatste pakket was geblokkeerd in de generatieomgeving.
- Ik heb de visuele iteraties beoordeeld en de uiteindelijke richting goedgekeurd. De latere lokale build van fase 19.1 bevestigt dat het geïnstalleerde project op dat moment compileerde.
- Nog te controleren: alle vijf thema's en drie talen op elke echte pagina, mobiele en toetsenbordnavigatie, bewaren van voorkeuren na herladen, echte Identity-formulieren en regressie van CRUD, AJAX en gebruikersbeheer.
- Er zijn voor deze designfase geen databankmigraties toegevoegd. Themasynchronisatie tussen apparaten is niet geïmplementeerd; de browser bewaart de voorkeur.

## 9. Fase 19.1 — Silhouette Lens: beeldherkenning met Gemini

**Prompt / opdracht:** Maak een functie zoals Pinterest Lens of SHEIN waarmee een gebruiker een outfitfoto kan invoeren en de zichtbare kledingstukken kan herkennen. Behoud de vijf thema's, drie talen en bestaande authenticatie. Geef de volledige bestanden en houd de sleutel buiten Git.

**AI-bijdrage:** `LensController`, `LensVisionService`, `LensQuota`, `LensDetection`, een Razor-view en JavaScript voor beeldkaders. De getypeerde HTTP-client verzendt beelddata naar Gemini en vraagt een gestructureerde respons volgens een JSON-schema. De resultaten bevatten kledingkenmerken zoals categorie, kleur, snit en positie in het beeld. De verwerking is asynchroon. De sleutel wordt server-side gelezen uit configuratie; de gebruiker ziet deze niet.

**Eigen aanpassingen en keuzes:** Ik wilde geen gewone chatbot, maar herkenning van kleding op een afbeelding. Ik koos ervoor Gemini te behouden nadat ik de werkelijke analyse had getest. Ik loste het probleem bij het aanmaken van een API-sleutel op via Google Cloud/AI Studio, configureerde de sleutel met `dotnet user-secrets`, installeerde het pakket in Windows en voerde de build uit. De gebruikte modelinstelling is `gemini-4-hydrogen`. Ik vroeg vervolgens om echte links naar vergelijkbare of dezelfde kledingstukken, in plaats van uitsluitend een beschrijving.

**Beveiliging en privacy:** De foto wordt pas na toestemming naar de externe aanbieder verstuurd. De toepassing voorziet bestandsvalidatie en bewaart de analysefoto niet permanent. De ingestelde `store=false` schakelt opgeslagen interactiestatus uit; dit betekent niet dat de aanbieder alle gegevens onmiddellijk verwijdert. De demo-limiet is procesgebonden (vijf analyses per gebruiker en dertig totaal per uur volgens het voorbereide pakket). Gebruik bij tests bij voorkeur foto's zonder persoonsgegevens. De aanbieder kan gegevens verwerken volgens de toepasselijke voorwaarden.

**Testresultaten:** Ik heb bevestigd dat de lokale compilatie geslaagd is (“op ca a compile”) en dat de echte herkenning werkt (“ca fonctionne”). Dit is een positieve lokale functionele bevestiging. De nauwkeurigheid per kledingstuk, ongeldige bestanden, geweigerde toestemming, ontbreken van een sleutel, foutresponses, quota, talen en thema's moeten nog afzonderlijk worden gedocumenteerd.

## 10. Fase 19.2 — Silhouette Visual Shopping met SerpApi / Google Lens

**Letterlijke prompt:** “ca fonctionne mais on peut pas avoir un google lens qui nous donne des liens a des sites ou ya des similitude ou la piece excact”. Daarna vroeg ik om de integratie uit te voeren.

**AI-bijdrage:** `LensShoppingController`, `LensShoppingService`, Razor-partial `_Shopping`, aanvullende CSS, JavaScript en vertalingen. De bestaande Gemini-functie blijft behouden. Een geselecteerd kledingstuk wordt in de browser uitgesneden en opnieuw gecodeerd naar JPEG van maximaal 480.000 bytes. De server uploadt het beeld naar de SerpApi Image API en gebruikt een beeld-ID voor een zoekopdracht via de Google Lens API. De implementatie gebruikt `visual_matches` en `exact_matches` in plaats van de stopgezette Products-modus. Resultaten worden getoond met de werkelijke bronlink, titel, miniatuur en prijs/voorraad indien beschikbaar. De prijsfilter vergelijkt alleen herkenbare europrijzen; onbekende prijzen worden niet verzonnen.

**Eigen aanpassingen en keuzes:** Ik vroeg om visuele overeenkomsten met echte websites en om per kledingstuk te kunnen zoeken. Ik maakte een SerpApi-sleutel aan, registreerde deze via `Lens:SearchApiKey` in User Secrets en installeerde fase 19.2. Ik wilde het bestaande design en de herkenning behouden. Mijn feedback na de integratie was positief (“incroyable !!”).

**Beveiliging en beperkingen:** De server gebruikt rollen, antiforgery, bestandsgrootte- en JPEG-controles en tijdelijke quota. De demo begrenst de zoekopdrachten tot vijf per gebruiker per 24 uur; de teller reset bij een procesherstart. De sleutel staat niet in de browser; HTTP-clientloggers voor de zoekclient zijn uitgeschakeld omdat de sleutel in de aanvraag-URL staat. Er is geen publieke hosting van de oorspronkelijke afbeelding nodig. De externe dienst kan afbeeldingen en zoekgegevens verwerken of bewaren. Een exacte beeldmatch is geen bewijs dat een winkel precies hetzelfde kledingstuk verkoopt. Prijs en voorraad kunnen wijzigen en moeten op de gelinkte website worden bevestigd.

**Testresultaten:** De voorbereiding omvatte controles van JavaScript-syntaxis, resourceconsistentie en ZIP-integriteit. Na de lokale installatie gaf ik positieve feedback over de functie. Er is geen afzonderlijke build-uitvoer of volledig SerpApi-testlog voor fase 19.2 beschikbaar in dit overzicht. Ik noteer daarom geen individueel geslaagde prijs-, link-, exacte-match-, quota-, thema- of taaltest zonder bevestiging. De volledige lokale regressietest en definitieve build moeten nog worden geregistreerd.

## 11. Git, veiligheid en volgende stappen

Op 15 december 2026 toonde `git log` als laatste commit `932bc31` — `Lokaliseer Identity gebruikersbeheer en validatiemeldingen`. `git status` bevestigde dat fase 18 en 19 nog lokale wijzigingen bevatten. De bestanden `dir`, `dotnet` en `move` waren eveneens niet-getrackte bestanden; ze horen niet zonder controle in de repository. De documentatie wordt nu geconsolideerd. De definitieve commit en push voor deze fases zijn pas voltooid wanneer Git dat bevestigt.

Ik bewaar geen API-sleutels, SMTP-wachtwoorden, gebruikersfoto's of lokale back-ups in de publieke repository. User Secrets zijn een ontwikkelmechanisme en geen productiekluis. De Git-controle moet ook de inhoud van configuratiebestanden en de gestagede wijzigingen omvatten. Een zoekpatroon alleen is geen volledige geheimenscan.

Nog te doen voor de definitieve oplevering:

- De laatste build en de regressietests van CRUD, AJAX, Identity, rollen en de twee externe API's vastleggen.
- Alle drie talen en vijf thema's op de echte pagina's controleren.
- De publieke repository en publiek bereikbare SQL Server/MySQL-databank configureren en testen; productiegeheimen, Data Protection, quota en privacybeleid regelen.
- De MAUI-client bouwen en de koppeling met de API testen.
- Match My Wardrobe lokaal compileren, testen en valideren (fase 19.3).
- De documentatie en de demonstratie aan het definitieve beoordelingsschema toetsen.

## 12. Reflectie

Mijn belangrijkste bijdrage aan de ontwikkeling is de keuze voor een digitale dressing met een duidelijke eigen visuele identiteit en een praktische AI-functie. De vele ontwerpiteraties tonen dat ik de eerste voorstellen niet zomaar heb overgenomen. Ik gaf feedback op concrete onderdelen, zoals de kleuren, hangers, knoppen, spiegels en navigatie. Bij technische fouten heb ik terminaluitvoer gedeeld en de voorgestelde correcties lokaal toegepast. AI heeft een aanzienlijk deel van de code en documentatie opgesteld; daarom moet ik zelf de werking, de gemaakte keuzes en de beperkingen kunnen uitleggen. Voor de mondelinge verdediging bereid ik onder meer MVC, dependency injection, de EF-relaties, Identity, eigenaarscontrole, AJAX, JSON en de twee externe AI-/zoekdiensten voor.

## 13. Fase 19.3 — Match My Wardrobe

**Prompt / opdracht:** Verbind de bestaande beeldherkenning met mijn eigen dressing, toon gelijkaardige kledingstukken, alternatieven en ontbrekende stukken, en behoud Visual Shopping, de vijf thema’s en drie talen. De uitbreiding is in het gesprek voorgesteld en ik heb met “go” ingestemd.

**AI-bijdrage:** `LensWardrobeController`, `LensWardrobeMatcher`, `_WardrobeMatch.cshtml`, `lens-wardrobe.js`, `lens-wardrobe.css` en resourcevertalingen. Na het bestaande `lens:detected`-event vraagt JavaScript de vergelijking asynchroon aan. De controller projecteert uitsluitend de kledingstukken van de ingelogde gebruiker via EF Core (`AsNoTracking`, eigenaarsfilter en `ToListAsync`). De matcher normaliseert woorden en accenten en vergelijkt kledingtype, categorie en geregistreerde kleuren via een woordenlijst in Nederlands, Frans en Engels. Een overeenkomst van type en kleur krijgt voorrang; een item uit dezelfde kledinggroep kan een alternatief zijn. Onbekende types worden apart aangeduid. Maximaal vier suggesties per referentie, acht referenties en 2.000 eigen items. Er wordt geen willekeurig betrouwbaarheidspercentage getoond. De bestaande, afgeschermde fotolinks en detailpagina’s worden hergebruikt. Voor ontbrekende of alternatieve stukken kan de bestaande Visual Shopping-knop worden gebruikt.

**Eigen keuzes:** Ik had eerder gevraagd om een echte visuele kledingzoekfunctie in plaats van een chatbot. Ik keurde de richting goed om inspiratiebeelden met mijn eigen dressing te verbinden. De eerder gekozen Salon Privé-vormgeving en drie talen blijven behouden. De technische keuze voor een lokale regelgebaseerde vergelijking is door AI voorgesteld; de implementatie werd door AI voorbereid en moet door mij worden nagekeken en getest.

**Beveiliging en beperkingen:** De vergelijking maakt geen nieuwe externe API-aanvraag. De controller vereist een geldige rol, antiforgery-token en een begrensde JSON-aanvraag. De foto's van de eigen dressing worden niet naar Gemini of SerpApi verzonden. De vergelijking gebruikt de opgeslagen kenmerken, niet de pixels van de foto's. De woordenlijst is niet volledig en kan items missen; meerdere kleuren kunnen gedeeltelijk overeenkomen. Een alternatief is geen bewijs van dezelfde snit, stijl of referentie. Een item kan bij meerdere referenties verschijnen. Er wordt geen outfit automatisch opgeslagen. Er is geen migratie nodig.

**Teststatus bij voorbereiding:** JavaScript-syntaxis, vertalingen en pakketstructuur worden statisch gecontroleerd. De .NET-compilatie en de echte gebruikersflow moeten nog lokaal worden uitgevoerd. Controleer eenzelfde type en kleur, andere kleur, ontbrekende categorie, onbekend type, leeg account, scheiding tussen gebruikers, nieuwe foto tijdens een vergelijking, eigen fotolinks, Visual Shopping, drie talen en vijf thema’s. Noteer de feitelijke resultaten pas nadat ze bevestigd zijn.

## Fase 20.1 — Beveiliging en lokale controle

**Aanleiding en prompt (samengevat):** verder werken aan beveiliging, optimalisatie en controle van de evaluatiecriteria terwijl de website tijdelijk niet kon worden getest via de huidige verbinding. Behoud het bestaande ontwerp, de Lens-functies en de drie talen; lever een compleet installatiepakket zonder nieuwe afhankelijkheden.

**AI-bijdrage:** ChatGPT inspecteerde de eerder gegenereerde Lens-pakketten. De SerpApi-client had al uitgeschakelde automatische redirects en HTTP-clientloggers. De AI stelde dezelfde maatregelen voor Gemini voor, plus centrale responseheaders, een lokale statische controle en een afzonderlijk controleplan. De headers beperken MIME-sniffing, framing en verwijzerinformatie. De beperkte CSP beschermt alleen tegen embedding; het is geen volledige XSS-bescherming.

**Eigen inbreng:** ik koos ervoor de beveiligingsfase voort te zetten zonder op een stabiele internetverbinding te wachten, met behoud van de reeds goedgekeurde vormgeving. De lokale installatie, controle van de diff, build en functionele regressietests moet ik nog uitvoeren en registreren. Ik deel geen sleutels of privébeelden in de documentatie.

**Controle en beperkingen:** de audit zoekt naar code-indicaties, resourceverschillen en enkele mogelijke sleutelpatronen; dit bewijst geen correcte werking of afwezigheid van geheimen. De volledige lokale projectversie kon niet door AI worden gecompileerd. De nieuwe HTTP-headers en de Gemini-aanroep zonder redirects moeten nog lokaal worden gecontroleerd. Geen nieuwe databasewijzigingen of NuGet-pakketten voorzien.
