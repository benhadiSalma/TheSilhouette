from pathlib import Path
from xml.etree import ElementTree as ET
from xml.sax.saxutils import escape

root = Path.cwd()
if not (root / 'TheSilhouette.csproj').is_file():
    raise SystemExit('Run this script in the TheSilhouette project folder.')

view = root / 'Areas/Identity/Pages/Account/Manage/PersonalData.cshtml'
page = '''@page
@attribute [Microsoft.AspNetCore.Authorization.Authorize]
@{
    ViewData["Title"] = T["AccountDataTitle"].Value;
    Layout = "/Views/Shared/_Layout.cshtml";
}

<div class="container mt-4">
    <h1>@T["AccountDataTitle"]</h1>
    <p>@T["AccountDataIntro"]</p>

    <section class="mb-4" aria-labelledby="account-data-download">
        <h2 id="account-data-download" class="h4">@T["AccountDataDownload"]</h2>
        <p>@T["AccountDataDownloadInfo"]</p>
        @* Hergebruik de beveiligde downloadactie van Identity. *@
        <form asp-page="./DownloadPersonalData" method="post" asp-antiforgery="true">
            <button type="submit" class="btn btn-dark">@T["AccountDataDownload"]</button>
        </form>
    </section>

    <section class="mb-4" aria-labelledby="account-data-delete">
        <h2 id="account-data-delete" class="h4">@T["AccountDataDelete"]</h2>
        <p class="text-danger">@T["AccountDataDeleteWarning"]</p>
        <a asp-page="./DeletePersonalData" class="btn btn-outline-danger">@T["AccountDataDelete"]</a>
    </section>

    <a asp-page="./Index" class="btn btn-outline-secondary">@T["AccountDataBack"]</a>
</div>
'''
# Overschrijf geen bestaande aangepaste Identity-pagina.
if view.exists() and view.read_text(encoding='utf-8-sig') != page:
    raise SystemExit('PersonalData.cshtml already exists with different content; no changes made.')
if view.with_suffix('.cshtml.cs').exists():
    raise SystemExit('Existing PersonalData page model found; no changes made.')
translations = {
    'nl': ['Persoonlijke gegevens', 'Beheer je accountgegevens. Je kunt de gegevens die Identity beschikbaar stelt downloaden of naar de pagina voor accountverwijdering gaan.', 'Gegevens downloaden', 'De standaardexport bevat de persoonlijke gegevens die Identity beschikbaar stelt. Dit is geen volledige export van je kledingkast, outfits en foto’s.', 'Account verwijderen', 'Accountverwijdering is definitief wanneer ze succesvol is uitgevoerd. Controleer je gegevens voordat je verdergaat.', 'Terug naar mijn profiel'],
    'fr': ['Données personnelles', 'Gérez les données de votre compte. Vous pouvez télécharger les données mises à disposition par Identity ou accéder à la page de suppression du compte.', 'Télécharger mes données', 'L’export standard contient les données personnelles mises à disposition par Identity. Il ne constitue pas un export complet de votre garde-robe, de vos tenues et de vos photos.', 'Supprimer mon compte', 'La suppression du compte est définitive lorsqu’elle a été effectuée avec succès. Vérifiez vos données avant de continuer.', 'Retour à mon profil'],
    'en': ['Personal data', 'Manage your account data. You can download the data made available by Identity or open the account deletion page.', 'Download my data', 'The standard export contains the personal data made available by Identity. It is not a full export of your wardrobe, outfits and photos.', 'Delete my account', 'Account deletion is permanent once successfully completed. Review your data before continuing.', 'Back to my profile'],
}
keys = ['AccountDataTitle','AccountDataIntro','AccountDataDownload','AccountDataDownloadInfo','AccountDataDelete','AccountDataDeleteWarning','AccountDataBack']
updates = {}
key_sets = []
for lang, values in translations.items():
    path = root / f'Resources/SharedResource.{lang}.resx'
    raw = path.read_bytes()
    bom = raw.startswith(b'\xef\xbb\xbf')
    content = raw.decode('utf-8-sig')
    newline = '\r\n' if '\r\n' in content else '\n'
    existing = ET.fromstring(content)
    entries = {e.attrib['name']: e.findtext('value') for e in existing.findall('data')}
    additions = []
    for key, value in zip(keys, values):
        if key in entries and entries[key] != value:
            raise SystemExit(f'Existing resource conflict: {lang}: {key}; no changes made.')
        if key not in entries:
            additions.append(f'  <data name="{key}" xml:space="preserve">{newline}    <value>{escape(value)}</value>{newline}  </data>{newline}')
    if additions:
        if content.count('</root>') != 1:
            raise SystemExit(f'Unexpected resource structure: {path}')
        content = content.replace('</root>', ''.join(additions) + '</root>')
    parsed = ET.fromstring(content)
    names = [e.attrib['name'] for e in parsed.findall('data')]
    if len(names) != len(set(names)):
        raise SystemExit(f'Duplicate resource keys: {path}')
    key_sets.append(set(names))
    updates[path] = content.encode('utf-8-sig' if bom else 'utf-8')
if not all(s == key_sets[0] for s in key_sets):
    raise SystemExit('Resource keys differ between languages; no changes made.')
updates[view] = page.encode('utf-8')
for path, data in updates.items():
    if not path.exists() or path.read_bytes() != data:
        path.write_bytes(data)
        print('Updated:', path.relative_to(root))
print(f'OK: {len(key_sets[0])} matching resource keys per language.')
print('Next: dotnet build; dotnet run; test PersonalData in NL, FR and EN.')
print('Note: the existing Identity download and deletion handlers have not been changed.')
