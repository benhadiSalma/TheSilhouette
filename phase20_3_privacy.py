#!/usr/bin/env python3
"""Fase 20.3: privacy-informatie in NL, FR en EN. Geen netwerk of Git-acties."""
from pathlib import Path
import re
import sys
import xml.etree.ElementTree as ET
from xml.sax.saxutils import escape

root = Path.cwd()
if not (root / 'TheSilhouette.csproj').is_file():
    sys.exit('Open de terminal in de projectmap TheSilhouette.')
# De teksten beschrijven de huidige werking, niet een juridische certificering.
sections = [
('Account', ('Account en persoonsgegevens','Compte et données personnelles','Account and personal data'), (
'Bij registratie verwerken we je naam, e-mailadres, taalvoorkeur en accountgegevens om je account te beheren, je aanmelding te beveiligen en je e-mailadres te bevestigen. Bevestigingsmails worden via de ingestelde SMTP-dienst verzonden. Wachtwoorden worden door ASP.NET Core Identity gehasht.',
'Lors de l’inscription, nous traitons ton nom, ton adresse e-mail, ta préférence linguistique et les données de ton compte pour gérer celui-ci, sécuriser la connexion et vérifier ton adresse e-mail. Les messages de confirmation passent par le service SMTP configuré. Les mots de passe sont hachés par ASP.NET Core Identity.',
'When you register, we process your name, email address, language preference and account details to manage your account, secure sign-in and verify your email address. Confirmation emails are sent through the configured SMTP service. Passwords are hashed by ASP.NET Core Identity.')),
('Wardrobe', ('Je persoonlijke garderobe','Ta garde-robe personnelle','Your personal wardrobe'), (
'Kledinggegevens, outfits en favorieten worden gekoppeld aan je account in de databank. Opgeslagen kledingfoto’s staan in een interne servermap buiten de publieke webmap. De toepassing controleert het eigenaarschap bij toegang tot persoonlijke kleding en outfits. Je kunt deze items wijzigen of verwijderen.',
'Les vêtements, tenues et favoris sont associés à ton compte dans la base de données. Les photos enregistrées sont conservées dans un dossier interne du serveur, hors du répertoire web public. L’application vérifie la propriété des vêtements et tenues personnels avant d’en autoriser l’accès. Tu peux modifier ou supprimer ces éléments.',
'Clothing records, outfits and favorites are linked to your account in the database. Saved clothing photos are kept in an internal server folder outside the public web directory. The application checks ownership when accessing personal clothing and outfits. You can edit or delete these items.')),
('Lens', ('Silhouette Lens — Gemini','Silhouette Lens — Gemini','Silhouette Lens — Gemini'), (
'Wanneer je instemt met een beeldanalyse, wordt je gekozen afbeelding naar Google Gemini verzonden om zichtbare kledingstukken te herkennen. De toepassing bewaart deze analysefoto niet permanent als onderdeel van de analyse. De instelling store=false schakelt opgeslagen interactiestatus uit, maar garandeert geen onmiddellijke verwijdering bij de externe aanbieder. Gebruik bij voorkeur beelden zonder gezichten of andere persoonsgegevens.',
'Lorsque tu acceptes une analyse, ton image est transmise à Google Gemini pour reconnaître les vêtements visibles. L’application ne conserve pas durablement cette photo dans le cadre de l’analyse. Le paramètre store=false désactive la conservation de l’état de l’interaction, mais ne garantit pas une suppression immédiate chez le prestataire externe. Privilégie les images sans visages ni autres données personnelles.',
'When you consent to an analysis, your selected image is sent to Google Gemini to identify visible garments. The application does not permanently save the analysis image as part of this operation. The store=false setting disables stored interaction state, but does not guarantee immediate deletion by the external provider. Prefer images without faces or other personal data.')),
('Search', ('Visueel zoeken — SerpApi','Recherche visuelle — SerpApi','Visual search — SerpApi'), (
'Als je instemt met visueel zoeken, wordt het geselecteerde kledingstuk in de browser uitgesneden. De server stuurt deze uitsnede naar SerpApi om Google Lens-resultaten op te vragen. Externe aanbieders kunnen beelden en zoekgegevens verwerken of bewaren volgens hun voorwaarden. Bij het openen van een winkel of externe link gelden de regels van die website. Zoekresultaten, prijzen en beschikbaarheid zijn niet gegarandeerd.',
'Si tu acceptes la recherche visuelle, le vêtement sélectionné est recadré dans ton navigateur. Le serveur transmet ce recadrage à SerpApi pour obtenir des résultats Google Lens. Les prestataires externes peuvent traiter ou conserver les images et données de recherche selon leurs conditions. Si tu ouvres une boutique ou un lien externe, les règles de ce site s’appliquent. Les résultats, prix et disponibilités ne sont pas garantis.',
'If you consent to visual search, the selected garment is cropped in your browser. The server sends the crop to SerpApi to retrieve Google Lens results. External providers may process or retain images and search data under their own terms. When you open a shop or external link, that website’s rules apply. Search results, prices and availability are not guaranteed.')),
('Preferences', ('Cookies en voorkeuren','Cookies et préférences','Cookies and preferences'), (
'De toepassing gebruikt cookies voor aanmelding, bescherming van formulieren en taalkeuze. Je browser kan ook thema-, navigatie- en weergavevoorkeuren lokaal bewaren. Je kunt deze browsergegevens wissen; sommige instellingen worden dan opnieuw ingesteld.',
'L’application utilise des cookies pour la connexion, la protection des formulaires et le choix de la langue. Ton navigateur peut également enregistrer localement les préférences de thème, de navigation et d’affichage. Tu peux effacer ces données du navigateur ; certaines préférences seront alors réinitialisées.',
'The application uses cookies for sign-in, form protection and language selection. Your browser may also store theme, navigation and display preferences locally. You can clear this browser data; some preferences will then reset.')),
('Security', ('Beveiliging en technische logs','Sécurité et journaux techniques','Security and technical logs'), (
'Toegangsrollen, accountcontroles en eigendomscontroles beperken toegang tot gegevens. Technische logs registreren onder meer de HTTP-methode, het endpoint, de statuscode, de verwerkingstijd en een aanvraag-ID om fouten op te sporen. Deel geen gevoelige informatie of foto’s waarvoor je geen toestemming hebt.',
'Les rôles, contrôles des comptes et contrôles de propriété limitent l’accès aux données. Les journaux techniques enregistrent notamment la méthode HTTP, le point de terminaison, le statut, la durée de traitement et un identifiant de requête afin de détecter les erreurs. Ne partage pas de données sensibles ou de photos pour lesquelles tu n’as pas d’autorisation.',
'Access roles, account checks and ownership checks restrict access to data. Technical logs record information such as the HTTP method, endpoint, status code, processing time and request ID to identify errors. Do not share sensitive information or photos you do not have permission to use.')),
('Control', ('Je gegevens beheren','Gérer tes données','Manage your data'), (
'Je kunt je profiel aanpassen via de accountinstellingen en kledingstukken en outfits verwijderen via je garderobe. Dit is een onderwijsproject. Voor een publieke ingebruikname moeten de verantwoordelijke voor de gegevensverwerking, contactgegevens, bewaartermijnen en de procedure voor gegevensverzoeken worden vastgesteld.',
'Tu peux modifier ton profil dans les paramètres du compte et supprimer les vêtements et tenues depuis ta garde-robe. Il s’agit d’un projet pédagogique. Avant une mise en service publique, le responsable du traitement, ses coordonnées, les durées de conservation et la procédure de demande relative aux données doivent être définis.',
'You can edit your profile in account settings and delete garments and outfits from your wardrobe. This is an educational project. Before public operation, the data controller, contact details, retention periods and procedure for data requests must be established.')),
]
resources = {
'PrivacyNoticeTitle': ('Privacy en gegevens','Confidentialité et données','Privacy and data'),
'PrivacyNoticeIntro': ('Jouw garderobe, jouw keuzes. Lees hoe TheSilhouette je gegevens gebruikt en hoe Silhouette Lens met afbeeldingen omgaat.','Ta garde-robe, tes choix. Découvre comment TheSilhouette utilise tes données et comment Silhouette Lens traite les images.','Your wardrobe, your choices. Learn how TheSilhouette uses your data and how Silhouette Lens handles images.'),
'PrivacyNoticeProviders': ('Informatie van externe aanbieders','Informations des prestataires externes','External provider information'),
}
for name, title, body in sections:
    resources['PrivacyNotice'+name+'Title'] = title
    resources['PrivacyNotice'+name+'Body'] = body
view = '''@{
    ViewData["Title"] = T["PrivacyNoticeTitle"].Value;
}
@* Privacy-informatie voor het onderwijsproject, via gedeelde taalresources. *@
<article class="ts-overview" aria-labelledby="privacy-heading" style="max-width: 860px; margin-inline: auto;">
    <header class="mb-4">
        <p class="ts-overline">THE SILHOUETTE · PRIVACY</p>
        <h1 id="privacy-heading">@T["PrivacyNoticeTitle"]</h1>
        <p>@T["PrivacyNoticeIntro"]</p>
    </header>
'''
for name, _, _ in sections:
    view += f'''    <section class="mb-4 p-4" aria-labelledby="privacy-{name.lower()}" style="background: var(--ts-studio-paper); border: 1px solid var(--ts-line);">
        <h2 class="h4" id="privacy-{name.lower()}">@T["PrivacyNotice{name}Title"]</h2>
        <p class="mb-0">@T["PrivacyNotice{name}Body"]</p>
    </section>
'''
view += '''    <section class="mb-4" aria-labelledby="privacy-providers">
        <h2 class="h4" id="privacy-providers">@T["PrivacyNoticeProviders"]</h2>
        <ul>
            <li><a href="https://ai.google.dev/gemini-api/terms" target="_blank" rel="noopener noreferrer">Google Gemini — API terms</a></li>
            <li><a href="https://serpapi.com/privacy" target="_blank" rel="noopener noreferrer">SerpApi — Privacy policy</a></li>
        </ul>
    </section>
</article>
'''
changes = {root/'Views/Home/Privacy.cshtml': view}
keysets = []
for i, lang in enumerate(('nl','fr','en')):
    path = root/f'Resources/SharedResource.{lang}.resx'
    original = path.read_text(encoding='utf-8-sig')
    parsed = ET.fromstring(original)
    existing = {d.attrib['name']: d.findtext('value') for d in parsed.findall('data')}
    additions = []
    for key, values in resources.items():
        if key in existing:
            if existing[key] != values[i]:
                sys.exit(f'Existing resource differs: {lang}/{key}. No changes written.')
        else:
            additions.append(f'  <data name="{key}" xml:space="preserve">\n    <value>{escape(values[i])}</value>\n  </data>\n')
    if original.count('</root>') != 1:
        sys.exit(f'Unexpected resource structure: {path}')
    updated = original.replace('</root>', ''.join(additions)+'</root>')
    keysets.append({d.attrib['name'] for d in ET.fromstring(updated).findall('data')})
    changes[path] = updated
if not all(k == keysets[0] for k in keysets):
    sys.exit('Resource keys differ. No changes written.')
if set(re.findall(r'@T\["([^"]+)"\]',view)) - keysets[0]:
    sys.exit('Missing Razor resource key. No changes written.')
# Herstel alleen de bevestigde, onbedoelde tekst 025 uit de lokale terminaluitvoer.
profile = root/'Areas/Identity/Pages/Account/Manage/Index.cshtml'
old = profile.read_text(encoding='utf-8-sig')
new = re.sub(r'(<p class="text-muted">\s*)025(\s*</p>)',r'\g<1>@T["ProfileIntro"]\g<2>',old)
if new != old and 'ProfileIntro' in keysets[0]:
    changes[profile] = new
count = 0
for path, content in changes.items():
    if path.read_text(encoding='utf-8-sig') != content:
        path.write_text(content,encoding='utf-8')
        count += 1
        print('Updated:', path.relative_to(root))
print(f'OK: {count} changed files; {len(keysets[0])} matching resource keys per language.')
print('Next: git diff --stat; git diff --check; dotnet build; dotnet run.')
