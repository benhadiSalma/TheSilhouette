document.addEventListener("DOMContentLoaded", () => {
    const status = document.getElementById("outfitAjaxStatus");
    if (!status) return;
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
                    if (target.pathname.replace(/\/Index\/?$/i, '').toLowerCase() !== url.pathname.replace(/\/Index\/?$/i, '').toLowerCase()) return;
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
    }
    function showMessage(message, success) {
        status.textContent = message;
        status.className = success ? "alert alert-success mb-3" : "alert alert-danger mb-3";
    }
    // Behoudt het antiforgery-token via FormData.
    document.addEventListener("submit", async event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.matches("[data-ajax-favorite]")) return;
        event.preventDefault();
        const button = form.querySelector("button[type='submit']");
        if (!button || button.disabled) return;
        button.disabled = true;
        button.dataset.favoritePending = "true";
        pendingFavorites++;
        try {
            const response = await fetch(form.action, { method: "POST", headers: { "X-Requested-With": "XMLHttpRequest", "Accept": "application/json" }, credentials: "same-origin", body: new FormData(form) });
            if (response.redirected) { window.location.assign(response.url); return; }
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const data = await response.json();
            button.textContent = data.isFavorite ? "♥" : "♡";
            button.classList.toggle("btn-danger", data.isFavorite);
            button.classList.toggle("btn-outline-danger", !data.isFavorite);
            button.setAttribute("aria-pressed", String(data.isFavorite));
            showMessage(data.message, true);
            if (status.dataset.favoritesOnly === "true" && !data.isFavorite) {
                form.closest("[data-outfit-card]")?.remove();
                if (!document.querySelector("[data-outfit-card]")) showMessage(status.dataset.empty, true);
            }
        } catch (error) {
            showMessage(status.dataset.error, false);
            console.error("Fout bij favorieten:", error);
        } finally {
            pendingFavorites--;
            delete button.dataset.favoritePending;
            button.disabled = results?.getAttribute("aria-busy") === "true";
        }
    });
});
