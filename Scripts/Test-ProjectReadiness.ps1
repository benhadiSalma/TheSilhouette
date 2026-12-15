# Alleen lokale, statische controles. Geen database/API-aanroepen of geheime waarden afdrukken.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not (Test-Path (Join-Path $root 'TheSilhouette.csproj') -PathType Leaf)) { throw 'Project niet gevonden.' }
function Read-Local([string]$rel) {
    $path = Join-Path $root $rel
    if (Test-Path -LiteralPath $path -PathType Leaf) { return [IO.File]::ReadAllText($path) }
    return ''
}
function Check([string]$name, [bool]$found) {
    if ($found) { Write-Host "[GEVONDEN] $name" -ForegroundColor Green }
    else { Write-Host "[NAKIJKEN] $name" -ForegroundColor Yellow }
}
$program = Read-Local 'Program.cs'
$project = Read-Local 'TheSilhouette.csproj'
$db = Read-Local 'Data/ApplicationDbContext.cs'
Write-Host '=== TheSilhouette | statische projectcontrole ==='
Write-Host 'GEVONDEN betekent alleen dat een code-indicatie aanwezig is; geen geslaagde functionele test.'
Check '.NET 11' ($project -match '<TargetFramework>net11\.0</TargetFramework>')
Check 'EF Core en Identity' ($project -match 'EntityFrameworkCore' -and $project -match 'Identity')
Check 'Relationele modellen' ($db -match 'ClothingItem' -and $db -match 'Outfit' -and $db -match 'Category' -and $db -match 'OutfitItem')
Check 'Uitgebreide seeding (bestand)' ((Test-Path (Join-Path $root 'Data/DbSeeder.cs')) -and (Test-Path (Join-Path $root 'Data/DemoDataSeeder.cs')))
Check 'Eigen IdentityUser' ((Read-Local 'Models/ApplicationUser.cs') -match 'IdentityUser')
Check 'Rollen in Identity' ($program -match 'AddRoles')
Check 'Bevestigd account/e-mail' ($program -match 'RequireConfirmedAccount\s*=\s*true|RequireConfirmedEmail\s*=\s*true')
Check 'Gebruikersbeheer' (Test-Path (Join-Path $root 'Controllers/UsersController.cs'))
Check 'Eigen loggingmiddleware' (Test-Path (Join-Path $root 'Middleware/RequestLoggingMiddleware.cs'))
Check 'Beveiligingsmiddleware aangesloten' ($program -match 'UseMiddleware<TheSilhouette\.Middleware\.SecurityHeadersMiddleware>')
Check 'Bearer-authenticatie' ($program -match 'AddBearerToken')
Check 'API-authenticatiecontroller' (Test-Path (Join-Path $root 'Controllers/Api/AuthController.cs'))
foreach ($controller in @('Categories','ClothingItems','Outfits')) {
    $source = Read-Local "Controllers/$($controller)Controller.cs"
    Check "CRUD $controller (async/antiforgery-indicatie)" ($source -match 'async' -and $source -match 'ValidateAntiForgeryToken')
}
Check 'AJAX dressing en outfits' ((Read-Local 'wwwroot/js/wardrobe.js') -match 'fetch' -and (Read-Local 'wwwroot/js/outfits.js') -match 'fetch')
Check 'Lens Gemini' (Test-Path (Join-Path $root 'Services/LensVisionService.cs'))
Check 'Lens Google Lens' (Test-Path (Join-Path $root 'Services/LensShoppingService.cs'))
Check 'Match My Wardrobe' (Test-Path (Join-Path $root 'Services/LensWardrobeMatcher.cs'))
Check 'User Secrets ID' ($project -match '<UserSecretsId>[^<]+</UserSecretsId>')
Check 'Documentatie AI en bronnen' ((Test-Path (Join-Path $root 'Documentation/AI-Gebruik.md')) -and (Test-Path (Join-Path $root 'Documentation/Bronnen.md')))
Write-Host "`n=== Resourcebestanden ==="
$keys = @{}
foreach ($lang in @('nl','fr','en')) {
    try {
        [xml]$xml = Read-Local "Resources/SharedResource.$lang.resx"
        $names = @($xml.SelectNodes('/root/data') | ForEach-Object { $_.GetAttribute('name') })
        $duplicates = @($names | Group-Object | Where-Object { $_.Count -gt 1 })
        $keys[$lang] = @($names | Sort-Object -Unique)
        Check "$lang : $($names.Count) sleutels, geen duplicaten" ($names.Count -gt 0 -and $duplicates.Count -eq 0)
    } catch { Check "$lang : geldige XML" $false }
}
if ($keys.ContainsKey('nl')) {
    foreach ($lang in @('fr','en')) {
        if ($keys.ContainsKey($lang)) {
            $diff = @(Compare-Object -ReferenceObject $keys['nl'] -DifferenceObject $keys[$lang])
            Check "NL/$lang : gelijke vertaalset" ($diff.Count -eq 0)
        }
    }
}
Write-Host "`n=== Lokale bestandscontrole ==="
# Alleen verdachte bestandsnamen tonen, nooit de inhoud of gevonden sleutel.
Push-Location $root
try {
    $files = @(git -c core.quotepath=false ls-files --cached --others --exclude-standard | Sort-Object -Unique)
    if ($LASTEXITCODE -ne 0) { throw 'Git-bestandslijst mislukt.' }
    $hits = @()
    foreach ($rel in $files) {
        if ($rel -match '(^|/)(bin|obj|App_Data|node_modules|lib)(/|$)' -or $rel -notmatch '\.(cs|cshtml|json|xml|resx|config|js|ps1|md|txt|env|yml|yaml)$') { continue }
        $path = Join-Path $root $rel
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }
        if ((Get-Item -LiteralPath $path).Length -gt 2000000) { continue }
        $content = [IO.File]::ReadAllText($path)
        if ($content -cmatch 'AIza[0-9A-Za-z_-]{35}|(?<![0-9A-Fa-f])[0-9A-Fa-f]{64}(?![0-9A-Fa-f])|-----BEGIN (RSA |EC |OPENSSH )?PRIVATE KEY-----') { $hits += $rel }
    }
    if ($hits.Count) {
        Write-Host '[NAKIJKEN] Mogelijke sleutel/hash in onderstaande bestanden (kan vals positief zijn):' -ForegroundColor Yellow
        $hits | ForEach-Object { Write-Host $_ }
    } else { Write-Host '[GEVONDEN] Geen matches voor de beperkte sleutelpatronen.' -ForegroundColor Green }
    foreach ($rel in @('dir','dotnet','move')) { if (Test-Path -LiteralPath $rel -PathType Leaf) { Write-Host "[NAKIJKEN] Mogelijk tijdelijk bestand: $rel" -ForegroundColor Yellow } }
} finally { Pop-Location }
Write-Host "`nGeen volledige secretscan of beveiligingsaudit. Bekijk ook de staged diff lokaal, zonder sleutels te delen."
Write-Host 'Runtime, database, externe API, autorisatie, publiek hosting en MAUI blijven afzonderlijke tests.'
