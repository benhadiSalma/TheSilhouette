document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("wardrobeFilter");
    const search = document.getElementById("wardrobeSearch");
    const category = document.getElementById("wardrobeCategory");
    const results = document.getElementById("wardrobeResults");
    const status = document.getElementById("wardrobeStatus");
    const reset = document.getElementById("wardrobeReset");
    const favorites = document.getElementById("wardrobeFavorites");
    if (!form || !search || !category || !results || !status || !reset) return;
    // Verberg de zoekknop alleen wanneer JavaScript actief is.
    form.querySelector("button[type=submit]")?.classList.add("d-none");
    let timer, activeRequest, revision = 0;
    // Haalt enkel de gefilterde resultaten op.
    async function loadResults(requestRevision) {
        const controller = new AbortController();
        activeRequest = controller;
        const url = new URL(form.action, window.location.origin);
        const parameters = new URLSearchParams();
        if (search.value.trim()) parameters.set("search", search.value.trim());
        if (category.value) parameters.set("categoryId", category.value);
        if (favorites?.checked) parameters.set("favoritesOnly", "true");
        url.search = parameters.toString();
        try {
            const response = await fetch(url, { method: "GET", headers: { "X-Requested-With": "XMLHttpRequest" }, credentials: "same-origin", cache: "no-store", signal: controller.signal });
            if (requestRevision !== revision) return;
            if (response.redirected) { window.location.assign(response.url); return; }
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const html = await response.text();
            if (requestRevision !== revision) return;
            results.innerHTML = html;
            window.history.replaceState(null, "", url);
            status.textContent = status.dataset.updated;
        } catch (error) {
            if (error.name === "AbortError" || requestRevision !== revision) return;
            status.textContent = status.dataset.error;
            console.error("Fout bij het zoeken:", error);
        } finally {
            if (requestRevision === revision) results.setAttribute("aria-busy", "false");
        }
    }
    function scheduleSearch(delay = 0) {
        clearTimeout(timer);
        if (activeRequest) activeRequest.abort();
        const currentRevision = ++revision;
        results.setAttribute("aria-busy", "true");
        status.textContent = status.dataset.loading;
        timer = setTimeout(() => loadResults(currentRevision), delay);
    }
    search.addEventListener("input", () => scheduleSearch(350));
    category.addEventListener("change", () => scheduleSearch());
    favorites?.addEventListener("change", () => scheduleSearch());
    form.addEventListener("submit", event => { event.preventDefault(); scheduleSearch(); });
    reset.addEventListener("click", event => { event.preventDefault(); search.value = ""; category.value = ""; if (favorites) favorites.checked = false; scheduleSearch(); });
    // Wijzigt de favorietenstatus via AJAX; het antiforgery-token zit in FormData.
    document.addEventListener("submit", async event => {
        const favoriteForm = event.target;
        if (!(favoriteForm instanceof HTMLFormElement) || !favoriteForm.matches("[data-ajax-favorite]")) return;
        event.preventDefault();
        const button = favoriteForm.querySelector("button[type='submit']");
        if (!button || button.disabled) return;
        button.disabled = true;
        try {
            const response = await fetch(favoriteForm.action, { method: "POST", headers: { "X-Requested-With": "XMLHttpRequest", "Accept": "application/json" }, credentials: "same-origin", body: new FormData(favoriteForm) });
            if (response.redirected) { window.location.assign(response.url); return; }
            const data = await response.json();
            if (!response.ok) throw new Error(data.message || `HTTP ${response.status}`);
            button.textContent = data.isFavorite ? "♥" : "♡";
            button.classList.toggle("btn-danger", data.isFavorite);
            button.classList.toggle("btn-outline-danger", !data.isFavorite);
            button.setAttribute("aria-pressed", String(data.isFavorite));
            status.textContent = data.message;
            // Herlaadt de lijst wanneer enkel favorieten getoond worden.
            if (favorites?.checked && !data.isFavorite) scheduleSearch();
        } catch (error) {
            status.textContent = status.dataset.error;
            console.error("Fout bij favorieten:", error);
        } finally {
            button.disabled = false;
        }
    });
});
