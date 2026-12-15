# TheSilhouette — Controleplan en oplevering

Stand: 15 december 2026. Dit is een werkdocument voor de resterende controles, geen certificaat of officieel beoordelingsresultaat. De oorspronkelijke opdracht en rubric blijven leidend.

## Reeds gerapporteerd

- Eerdere builds, migraties, Identity-, CRUD- en API-tests: geslaagd volgens de ontwikkelaar; na de laatste wijzigingen is een regressietest nodig.
- Fase 17.3: build en lokale start geslaagd.
- Fase 18: ontwerp door de ontwikkelaar goedgekeurd; volledige regressiecheck niet afzonderlijk bevestigd.
- Fase 19.1: werkelijke Gemini-analyse functioneerde volgens de ontwikkelaar.
- Fase 19.2: positieve eerste functionele terugkoppeling; afzonderlijke filter-, fout- en taaltests nog niet allemaal geregistreerd.
- Fase 19.3: installatie/build en functionele validatie nog te bevestigen.
- Fase 20.1: wijzigingen voorbereid; lokale build en runtime-tests nog uit te voeren.

## Lokale controle (geen internet nodig bij geïnstalleerde dependencies)

- [ ] `dotnet build --no-restore` slaagt.
- [ ] SQL Server Express draait; lokale databank bereikbaar.
- [ ] `dotnet run --no-build --no-restore --launch-profile https --urls "https://localhost:7002"` start.
- [ ] `curl.exe -k -s -D - -o NUL https://localhost:7002/` toont `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer` en CSP `frame-ancestors 'none'` (testoptie -k uitsluitend voor lokale ontwikkelcertificaten).
- [ ] Normale pagina's en foutpagina's blijven werken; CSS, JavaScript en afbeeldingen laden.
- [ ] Register/login/logout, profiel, rollen, lockout en e-mailbevestiging opnieuw controleren (e-mail vereist internet).
- [ ] Categorieën, kleding en outfits: CRUD, validatie, filters, foto's en favorieten.
- [ ] Gebruik twee eigen testaccounts: A mag kleding, foto's en outfits van B niet lezen/wijzigen/verwijderen; ook via API.
- [ ] Member kan gebruikersbeheer of beheerdersacties niet uitvoeren; Moderator kan niet escaleren; Admin kan rollen en blokkeringen beheren volgens de regels.
- [ ] POST zonder antiforgerytoken wordt geweigerd op MVC-acties die cookie-authenticatie gebruiken.
- [ ] API zonder token geeft 401, onvoldoende rol 403 waar van toepassing; refresh, verlopen en geblokkeerde accounts testen.
- [ ] AJAX op kledingoverzicht en outfitfavorieten, ook bij fouten.
- [ ] NL/FR/EN op alle vereiste pagina's en validaties; vijf thema's; mobiel formaat.
- [ ] Eigen middleware, foutafhandeling, asynchrone methodes, LINQ method/query syntax en DI kunnen toelichten.
- [ ] Seeding op een afzonderlijke testdatabank: leeg, gedeeltelijk gevuld en herhaald. Verwijder hiervoor nooit de werkdatabank.

## Lens (internet nodig voor Gemini en SerpApi)

- [ ] Analyse van kledingfoto; ongeldige bestanden, geweigerde toestemming, quota en providerfout.
- [ ] Visueel zoeken en exacte beeldmatches; links, prijzen indien beschikbaar, sortering en filters.
- [ ] Match My Wardrobe: eigen kleding, alternatieven, ontbrekende stukken; andere gebruikers niet zichtbaar.
- [ ] Geen API-sleutels in browser, GitHub, loguitvoer of foutmelding; geen foto-inhoud in applicatielogs.
- [ ] Na uitschakelen van redirects blijft de echte Gemini-aanroep werken.

## Oplevering

- [ ] Publiek bereikbare SQL Server/MySQL conform opdracht; productieverbindingsgegevens buiten Git; TLS en beperkte DB-rechten.
- [ ] Hosting, HTTPS/HSTS, persistentie van Data Protection-sleutels en uploadbestanden, productiegeheimen en demo-seeding uit.
- [ ] Productiequotum, monitoring en privacyvoorwaarden van de externe AI-diensten controleren.
- [ ] Volledige CSP (scripts/styles/afbeeldingen) afzonderlijk testen; huidige CSP beperkt alleen framing.
- [ ] MAUI-client met authenticatie, veilige tokenopslag, refresh en REST-API; testen op doelplatform.
- [ ] Git-status en staged diff lokaal nakijken; geheimen ook in de bestaande Git-geschiedenis controleren. Een patrooncontrole is niet volledig.
- [ ] README, AI-Gebruik.md, Bronnen.md, demo en mondelinge verdediging afronden.

## Bewijsregistratie

Noteer per uitgevoerde test datum, omgeving, invoer, verwacht resultaat, werkelijk resultaat en status. Geen tokens, echte wachtwoorden of privéfoto's opnemen. Markeer alleen tests die werkelijk uitgevoerd zijn.
