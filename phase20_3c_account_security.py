#!/usr/bin/env python3
"""Localise le salon Identity sans remplacer les opérations 2FA de gestion des clés."""
from pathlib import Path
import re
import xml.etree.ElementTree as ET
from xml.sax.saxutils import escape

root = Path.cwd()
if not (root / 'TheSilhouette.csproj').is_file():
    raise SystemExit('Run this script from the TheSilhouette project folder.')
base = 'Areas/Identity/Pages/Account/Manage/'
changes = {}

def read(name):
    return (root / name).read_text(encoding='utf-8-sig')

def new(name, content):
    path = root / name
    if path.exists() and read(name) != content:
        raise SystemExit(f'Existing customised file: {name}. No changes written.')
    if not path.exists():
        changes[name] = content

translations = {
    'AccountSettingsHeading': ('Accountinstellingen','Paramètres du compte','Account settings'),
    'AccountSecurityHeading': ('Accountbeveiliging','Sécurité du compte','Account security'),
    'Account2faHeading': ('Tweestapsverificatie (2FA)','Authentification à deux facteurs (2FA)','Two-factor authentication (2FA)'),
    'Account2faIntro': ('Bescherm je account met een extra verificatiecode.','Protégez votre compte avec un code de vérification supplémentaire.','Protect your account with an additional verification code.'),
    'Account2faEnabled': ('Tweestapsverificatie is actief.','L’authentification à deux facteurs est activée.','Two-factor authentication is enabled.'),
    'Account2faDisabled': ('Tweestapsverificatie is niet actief.','L’authentification à deux facteurs est désactivée.','Two-factor authentication is disabled.'),
    'Account2faRecoveryCount': ('Resterende herstelcodes: {0}.','Codes de récupération restants : {0}.','Recovery codes remaining: {0}.'),
    'Account2faRecoveryWarning': ('Genereer nieuwe herstelcodes en bewaar ze op een veilige plaats.','Générez de nouveaux codes de récupération et conservez-les en lieu sûr.','Generate new recovery codes and keep them somewhere safe.'),
    'Account2faForgetBrowser': ('Deze browser vergeten','Oublier ce navigateur','Forget this browser'),
    'Account2faBrowserForgotten': ('Deze browser is vergeten. Bij een volgende aanmelding wordt opnieuw om een verificatiecode gevraagd.','Ce navigateur a été oublié. Un code de vérification sera demandé lors de la prochaine connexion.','This browser has been forgotten. A verification code will be requested at your next sign-in.'),
    'Account2faDisable': ('Tweestapsverificatie uitschakelen','Désactiver la double authentification','Disable two-factor authentication'),
    'Account2faResetCodes': ('Herstelcodes vernieuwen','Renouveler les codes de récupération','Reset recovery codes'),
    'Account2faApp': ('Authenticator-app','Application d’authentification','Authenticator app'),
    'Account2faAddApp': ('Authenticator-app toevoegen','Ajouter une application d’authentification','Add authenticator app'),
    'Account2faSetupApp': ('Authenticator-app instellen','Configurer l’application d’authentification','Set up authenticator app'),
    'Account2faResetApp': ('Authenticator-app opnieuw instellen','Réinitialiser l’application d’authentification','Reset authenticator app'),
    'Account2faConsent': ('Accepteer eerst het cookiebeleid voordat je tweestapsverificatie instelt.','Acceptez d’abord la politique de cookies avant de configurer la double authentification.','Accept the cookie policy before setting up two-factor authentication.'),
    'Account2faMobileNotice': ('De mobiele API ondersteunt momenteel geen aanmelding met tweestapsverificatie.','L’API mobile ne prend actuellement pas en charge la connexion avec la double authentification.','The mobile API currently does not support sign-in with two-factor authentication.'),
}

layout = '''@inject Microsoft.Extensions.Localization.IStringLocalizer<TheSilhouette.SharedResource> AccountLabels
@{
    Layout = "/Views/Shared/_Layout.cshtml";
    var current = ViewContext.RouteData.Values["page"]?.ToString();
}
<div class="container mt-4">
    <h2>@AccountLabels["AccountSettingsHeading"]</h2>
    <hr />
    <div class="row">
        <div class="col-lg-3 mb-4">
            <nav class="list-group" aria-label="@AccountLabels["AccountSettingsHeading"]">
                <a asp-area="Identity" asp-page="/Account/Manage/Index" class="list-group-item list-group-item-action @(current == "/Account/Manage/Index" ? "active" : "")">@AccountLabels["Profile"]</a>
                <a asp-area="Identity" asp-page="/Account/Manage/Email" class="list-group-item list-group-item-action @(current == "/Account/Manage/Email" ? "active" : "")">@AccountLabels["Email"]</a>
                <a asp-area="Identity" asp-page="/Account/Manage/ChangePassword" class="list-group-item list-group-item-action @(current == "/Account/Manage/ChangePassword" ? "active" : "")">@AccountLabels["ChangePassword"]</a>
            </nav>
        </div>
        <div class="col-lg-9">@RenderBody()</div>
    </div>
</div>
@section Scripts {
    @await RenderSectionAsync("Scripts", required: false)
}
'''
new(base+'_Layout.cshtml',layout)

page = '''@page
@model TheSilhouette.Areas.Identity.Pages.Account.Manage.AccountSecurityModel
@using Microsoft.AspNetCore.Http.Features
@{
    ViewData["Title"] = T["AccountSecurityHeading"].Value;
    Layout = "/Areas/Identity/Pages/Account/Manage/_Layout.cshtml";
    var canTrack = HttpContext.Features.Get<ITrackingConsentFeature>()?.CanTrack ?? true;
}
<h3>@T["Account2faHeading"]</h3>
<p class="text-muted">@T["Account2faIntro"]</p>
@if (Model.BrowserForgotten)
{
    <div class="alert alert-success" role="status">@T["Account2faBrowserForgotten"]</div>
}
@if (!canTrack)
{
    <div class="alert alert-warning">@T["Account2faConsent"]</div>
}
else
{
    <p class="alert @(Model.IsEnabled ? "alert-success" : "alert-secondary")">@T[Model.IsEnabled ? "Account2faEnabled" : "Account2faDisabled"]</p>
    @if (Model.IsEnabled)
    {
        <p>@T["Account2faRecoveryCount", Model.RecoveryCodesLeft]</p>
        @if (Model.RecoveryCodesLeft <= 3)
        {
            <p class="alert alert-warning">@T["Account2faRecoveryWarning"]</p>
        }
        <div class="d-flex flex-wrap gap-2 mb-4">
            @if (Model.IsBrowserRemembered)
            {
                <form method="post" asp-page="./TwoFactorAuthentication" asp-antiforgery="true">
                    <button class="btn btn-outline-dark" type="submit">@T["Account2faForgetBrowser"]</button>
                </form>
            }
            <a asp-page="./Disable2fa" class="btn btn-outline-danger">@T["Account2faDisable"]</a>
            <a asp-page="./GenerateRecoveryCodes" class="btn btn-outline-dark">@T["Account2faResetCodes"]</a>
        </div>
    }
    <h4>@T["Account2faApp"]</h4>
    <div class="d-flex flex-wrap gap-2 mb-3">
        <a asp-page="./EnableAuthenticator" class="btn btn-dark">@T[Model.HasAuthenticator ? "Account2faSetupApp" : "Account2faAddApp"]</a>
        @if (Model.HasAuthenticator)
        {
            <a asp-page="./ResetAuthenticator" class="btn btn-outline-danger">@T["Account2faResetApp"]</a>
        }
    </div>
    <p class="text-muted small">@T["Account2faMobileNotice"]</p>
}
'''
new(base+'TwoFactorAuthentication.cshtml',page)
model = '''using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TheSilhouette.Models;

namespace TheSilhouette.Areas.Identity.Pages.Account.Manage;

// Toont de beveiligingsstatus van de aangemelde gebruiker.
// De Identity-pagina's blijven verantwoordelijk voor sleutels en herstelcodes.
[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountSecurityModel(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signInManager) : PageModel
{
    public bool IsEnabled { get; private set; }
    public bool HasAuthenticator { get; private set; }
    public bool IsBrowserRemembered { get; private set; }
    public int RecoveryCodesLeft { get; private set; }

    [TempData]
    public bool BrowserForgotten { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();

        IsEnabled = await users.GetTwoFactorEnabledAsync(user);
        HasAuthenticator = await users.GetAuthenticatorKeyAsync(user) is not null;
        IsBrowserRemembered = await signInManager.IsTwoFactorClientRememberedAsync(user);
        RecoveryCodesLeft = await users.CountRecoveryCodesAsync(user);
        return Page();
    }

    // Vergeet uitsluitend de huidige vertrouwde browser, niet de 2FA-instelling.
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Challenge();
        await signInManager.ForgetTwoFactorClientAsync();
        BrowserForgotten = true;
        return RedirectToPage();
    }
}
'''
new(base+'TwoFactorAuthentication.cshtml.cs',model)

# Verwijder enkel de dubbele beveiligingslink in het bestaande profielmenu.
name = base+'Index.cshtml'
original = read(name)
updated = re.sub(r'(?m)^[ \t]*<a\s+asp-page="\./TwoFactorAuthentication"\s+[^>]*>[^<]*</a>[ \t]*\n', '', original)
if updated != original:
    changes[name] = updated
elif 'asp-page="./TwoFactorAuthentication"' in original:
    print('WARNING: customised profile security link was not removed; inspect it manually.')

# Bewaar alle bestaande resources en voeg uitsluitend ontbrekende sleutels toe.
for idx, lang in enumerate(('nl','fr','en')):
    name = f'Resources/SharedResource.{lang}.resx'
    original = read(name)
    tree = ET.fromstring(original)
    keys = [x.attrib['name'] for x in tree.findall('data')]
    if len(keys) != len(set(keys)):
        raise SystemExit(f'Duplicate existing resource keys in {name}. No changes written.')
    additions = [f'  <data name="{key}" xml:space="preserve"><value>{escape(values[idx])}</value></data>' for key, values in translations.items() if key not in keys]
    if additions:
        if original.count('</root>') != 1:
            raise SystemExit(f'Invalid resource structure: {name}')
        changes[name] = original.replace('</root>', '\n'.join(additions)+'\n</root>')
        ET.fromstring(changes[name])
    for key in ('Profile','Email','ChangePassword'):
        if key not in keys:
            raise SystemExit(f'Missing existing resource {key} in {name}. No changes written.')

for name, content in changes.items():
    path = root / name
    path.write_text(content, encoding='utf-8')
    print('Updated:', name)
print(f'OK: {len(changes)} files changed. Run dotnet build and test all account pages.')
print('The advanced 2FA setup, reset, recovery and other Identity forms still use the existing implementation.')
