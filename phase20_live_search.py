"""TheSilhouette: live zoeken in garderobe en lookbook. Python is enkel een ontwikkelhulpmiddel."""
from pathlib import Path
import re

root = Path.cwd()
if not (root / 'TheSilhouette.csproj').is_file():
    raise SystemExit('Open de projectmap met TheSilhouette.csproj.')
changes = {}
def read(p):
    return (root / p).read_text(encoding='utf-8-sig')
def once(s, old, new, label):
    if s.count(old) != 1:
        raise ValueError(f'{label}: verwacht precies een overeenkomst. Geen bestanden gewijzigd.')
    return s.replace(old,new,1)

ward = 'wwwroot/js/wardrobe.js'
s = read(ward)
marker = 'form.querySelector("button[type=submit]")?.classList.add("d-none");'
if marker not in s:
    s = once(s, '    let timer, activeRequest, revision = 0;', '    // Verberg de zoekknop alleen wanneer JavaScript actief is.\n    '+marker+'\n    let timer, activeRequest, revision = 0;', ward)
changes[ward] = s

view = 'Views/Outfits/Index.cshtml'
partial = 'Views/Outfits/_OutfitResults.cshtml'
s = read(view)
if 'id="outfitResults"' not in s:
    if (root / partial).exists():
        raise ValueError('De partial bestaat al. Geen bestanden gewijzigd.')
    start = s.index('    @if (!Model.Any())')
    end = s.index('\n</div>\n@section Scripts', start)
    results = s[start:end]
    changes[partial] = '@model IEnumerable<TheSilhouette.Models.Outfit>\n' + results + '\n'
    s = s[:start] + '    <div id="outfitResults" aria-busy="false"><partial name="_OutfitResults" model="Model" /></div>' + s[end:]
    s = once(s, '<form asp-action="Index" method="get" class="ts-collection-filter', '<form id="outfitFilter" asp-action="Index" method="get" class="ts-collection-filter', view)
    s = once(s, '<a asp-action="Index" class="btn btn-outline-secondary">@T["Reset"]</a>', '<a id="outfitReset" asp-action="Index" class="btn btn-outline-secondary">@T["Reset"]</a>', view)
    s = once(s, '    <div id="outfitResults"', '    <div id="outfitSearchStatus" class="text-muted" data-loading="@T["Loading"]" data-updated="@T["ResultsUpdated"]" data-error="@T["ResultsError"]" role="status" aria-live="polite"></div>\n    <div id="outfitResults"', view)
changes[view] = s

controller = 'Controllers/OutfitsController.cs'
s = read(controller)
if 'PartialView("_OutfitResults", outfits)' not in s:
    s = once(s, '            return View(outfits);', '''            // Geeft bij AJAX alleen de gefilterde resultaten terug.
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_OutfitResults", outfits);
            }

            return View(outfits);''', controller)
changes[controller] = s

js = 'wwwroot/js/outfits.js'
s = read(js)
if 'const filter = document.getElementById("outfitFilter");' not in s:
    s = once(s, '    if (!status) return;', '''    if (!status) return;
    const filter = document.getElementById("outfitFilter");
    const search = filter?.querySelector('input[name="search"]');
    const favorites = document.getElementById("favoritesOnly");
    const results = document.getElementById("outfitResults");
    const reset = document.getElementById("outfitReset");
    const searchStatus = document.getElementById("outfitSearchStatus");
    let timer, activeRequest, revision = 0, pendingFavorites = 0;

    // Houdt de bestaande serverfilters en werkt enkel de resultaten bij.
    if (filter && search && favorites && results && reset && searchStatus) {
        filter.querySelector("button[type=submit]")?.classList.add("d-none");
        function busy(value) {
            results.setAttribute("aria-busy", String(value));
            results.querySelectorAll("[data-ajax-favorite] button").forEach(button => {
                if (!button.dataset.favoritePending) button.disabled = value;
            });
        }
        async function loadResults(current) {
            if (current !== revision) return;
            // Wacht op lopende favorietenwijzigingen om oude resultaten te vermijden.
            if (pendingFavorites) {
                timer = setTimeout(() => loadResults(current), 100);
                return;
            }
            const controller = new AbortController();
            activeRequest = controller;
            const url = new URL(filter.action, location.origin);
            const params = new URLSearchParams();
            if (search.value.trim()) params.set("search", search.value.trim());
            if (favorites.checked) params.set("favoritesOnly", "true");
            url.search = params.toString();
            try {
                const response = await fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" }, credentials: "same-origin", cache: "no-store", signal: controller.signal });
                if (current !== revision) return;
                if (response.redirected) { location.assign(response.url); return; }
                if (!response.ok) throw new Error(`HTTP ${response.status}`);
                const html = await response.text();
                if (current !== revision) return;
                results.innerHTML = html;
                status.dataset.favoritesOnly = String(favorites.checked);
                history.replaceState(null, "", url);
                // Houdt de terugkeer na taalkeuze en de actieve navigatie correct.
                document.querySelectorAll('.ts-language input[name="returnUrl"]').forEach(input => { input.value = url.pathname + url.search; });
                document.querySelectorAll('.ts-studio-nav a').forEach(link => {
                    const target = new URL(link.href, location.origin);
                    if (target.pathname.replace(/\\/Index\\/?$/i, '').toLowerCase() !== url.pathname.replace(/\\/Index\\/?$/i, '').toLowerCase()) return;
                    if ((target.searchParams.get("favoritesOnly") === "true") === favorites.checked) link.setAttribute("aria-current", "page");
                    else link.removeAttribute("aria-current");
                });
                searchStatus.textContent = searchStatus.dataset.updated;
            } catch (error) {
                if (error.name === "AbortError" || current !== revision) return;
                searchStatus.textContent = searchStatus.dataset.error;
                console.error("Fout bij het zoeken van outfits:", error);
            } finally {
                if (current === revision) busy(false);
            }
        }
        function scheduleSearch(delay = 0) {
            clearTimeout(timer);
            activeRequest?.abort();
            const current = ++revision;
            busy(true);
            searchStatus.textContent = searchStatus.dataset.loading;
            timer = setTimeout(() => loadResults(current), delay);
        }
        search.addEventListener("input", () => scheduleSearch(350));
        favorites.addEventListener("change", () => scheduleSearch());
        filter.addEventListener("submit", event => { event.preventDefault(); scheduleSearch(); });
        reset.addEventListener("click", event => { event.preventDefault(); search.value = ""; favorites.checked = false; scheduleSearch(); });
    }''', js)
    s = once(s, '        button.disabled = true;', '        button.disabled = true;\n        button.dataset.favoritePending = "true";\n        pendingFavorites++;', js)
    s = once(s, '        } finally { button.disabled = false; }', '''        } finally {
            pendingFavorites--;
            delete button.dataset.favoritePending;
            button.disabled = results?.getAttribute("aria-busy") === "true";
        }''', js)
changes[js] = s

# Alle verwachte patronen zijn gecontroleerd voordat bestanden worden geschreven.
for p, content in changes.items():
    path = root / p
    if path.exists() and read(p) == content:
        continue
    path.write_text(content, encoding='utf-8')
    print('Updated:', p)
print('OK. Controleer git diff, dotnet build en de zoekfilters in de browser.')
