document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("wardrobeFilter");
    const search = document.getElementById("wardrobeSearch");
    const category = document.getElementById("wardrobeCategory");
    const results = document.getElementById("wardrobeResults");
    const status = document.getElementById("wardrobeStatus");
    const reset = document.getElementById("wardrobeReset");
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
    form.addEventListener("submit", event => { event.preventDefault(); scheduleSearch(); });
    reset.addEventListener("click", event => { event.preventDefault(); search.value = ""; category.value = ""; scheduleSearch(); });
});
