# Controleplan — TheSilhouette

**Stand:** 17 december 2026
Werkdocument voor de tests vóór de oplevering. Vink een test pas aan nadat hij echt is uitgevoerd. Noteer geen wachtwoorden, tokens of privéfoto's.

Zie ook: [AI-gebruik](AI-Gebruik.md) · [Bronnen](Bronnen.md) · [README](../README.md)

---

## 1. Build en databank

- [x] `dotnet build` slaagt op de laatste commit.
- [x] Migratie `AddClothingStyleAndFavorite` aangemaakt en toegepast.
- [x] Azure SQL-databank aangemaakt; verbindingsgegevens enkel in User Secrets.
- [x] `dotnet run` met Azure: migraties en seeding automatisch uitgevoerd.
- [ ] Opnieuw starten: de seeding voegt geen dubbele rollen, categorieën of gebruikers toe.
- [ ] Foutmelding met duidelijke log wanneer de databank niet bereikbaar is.

## 2. Identity en rollen

- [ ] Registratie → bevestigingsmail ontvangen → account bevestigd → login.
- [ ] Login zonder bevestigd e-mailadres wordt geweigerd.
- [ ] Nieuwe gebruiker krijgt automatisch de rol Member.
- [ ] Profiel: voornaam, achternaam en voorkeurstaal wijzigen.
- [ ] Download van persoonsgegevens bevat voornaam, achternaam, taal en registratiedatum.
- [ ] Account met kleding en outfits verwijderen: geen fout, gegevens en foto's verwijderd.
- [ ] Beheerder uit `AdminSeed` kan aanmelden en ziet Gebruikersbeheer.
- [ ] Member ziet het gebruikersbeheer niet in het menu en krijgt geen toegang via de URL.
- [ ] Moderator ziet de gebruikerslijst maar kan geen rollen wijzigen.
- [ ] Admin kent een rol toe en neemt een rol af.
- [ ] Admin blokkeert een gebruiker → die kan niet meer aanmelden; deblokkeren → wel.

## 3. Kledingkast, outfits en categorieën

- [ ] Kledingstuk toevoegen met foto, categorie, kleur, seizoen en stijl.
- [ ] Alleen de naam van een favoriet kledingstuk wijzigen: stijl en favoriet blijven behouden.
- [ ] Hartjesknop (AJAX) wijzigt de favorietenstatus zonder herladen.
- [ ] Filter “alleen favorieten”, zoeken en categoriefilter (AJAX).
- [ ] Kledingstuk wijzigen en verwijderen; foto wordt mee verwijderd.
- [ ] Outfit samenstellen, wijzigen, als favoriet markeren (AJAX) en verwijderen.
- [ ] Categorie aanmaken en wijzigen als Moderator; verwijderen enkel als Admin.
- [ ] Standaardcategorie: naam niet wijzigbaar en niet verwijderbaar.
- [ ] Validatiefouten verschijnen bij lege of te lange velden.
- [ ] Twee testgebruikers: A ziet de kleding, foto's en outfits van B niet (ook niet via de URL).

## 4. REST API

- [ ] `POST /api/auth/register` en `POST /api/auth/login` geven het verwachte resultaat.
- [ ] Zonder token: 401.
- [ ] `POST /api/auth/refresh` geeft nieuwe tokens.
- [ ] Kleding-CRUD, filter `favoritesOnly` en `PATCH /api/clothing/{id}/favorite`.
- [ ] Outfit-CRUD en favorieten.
- [ ] Categorieën: Member krijgt 403 bij POST; Moderator 201; Moderator 403 bij DELETE; Admin 204.
- [ ] Geblokkeerde gebruiker: geen toegang meer met een bestaande token na refresh.

## 5. Meertaligheid en interface

- [ ] Taalwissel NL / FR / EN op elke pagina, inclusief account, privacy en verwijderen van een account.
- [ ] Categorienamen, categoriebeschrijvingen, seizoenen en stijlen vertaald.
- [ ] Validatiemeldingen en Identity-foutmeldingen vertaald.
- [ ] Vijf thema's en mobiele weergave.

## 6. Silhouette Lens (internet nodig)

- [ ] Analyse van een kledingfoto; ongeldig bestand en geweigerde toestemming geven een melding.
- [ ] Visual Shopping: visuele en exacte overeenkomsten met echte links.
- [ ] Match My Wardrobe toont enkel eigen kleding.
- [ ] Zonder API-sleutel toont Lens een melding en blijft de rest werken.

## 7. Oplevering

- [x] GitHub-repository publiek.
- [x] README ingevuld.
- [x] AI-gebruik bijgewerkt tot en met fase 21.
- [ ] Geen geheimen in de repository (`git grep` op wachtwoorden en sleutels).
- [ ] Demo van 5 minuten ingeoefend.
- [ ] Op de dag van de verdediging: IP-adres van de school toegevoegd aan de Azure-firewall en `dotnet run` vooraf getest.

## 8. Testregistratie

| Datum | Test | Verwacht | Resultaat | Status |
| --- | --- | --- | --- | --- |
| 17/12/2026 | `dotnet build` na fase 21 | Build slaagt | Build succeeded | ✅ |
| 17/12/2026 | `dotnet run` met Azure SQL | Tabellen en seeding aangemaakt | Applicatie gestart | ✅ |
| | | | | |
