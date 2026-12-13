document.addEventListener("DOMContentLoaded", () => {

    const form = document.getElementById("wardrobeFilter");
    const search = document.getElementById("wardrobeSearch");
    const category = document.getElementById("wardrobeCategory");
    const results = document.getElementById("wardrobeResults");
    const status = document.getElementById("wardrobeStatus");
    const reset = document.getElementById("wardrobeReset");

    if (!form || !search || !category ||
        !results || !status || !reset) {
        return;
    }

    let timer;
    let activeRequest;
    let revision = 0;

    // Haalt gefilterde kledingstukken op zonder paginavernieuwing.
    async function loadResults(requestRevision) {

        const controller = new AbortController();
        activeRequest = controller;

        const parameters = new URLSearchParams();

        if (search.value.trim()) {
            parameters.set("search", search.value.trim());
        }

        if (category.value) {
            parameters.set("categoryId", category.value);
        }

        const url = new URL(form.action, window.location.origin);
        url.search = parameters.toString();

        try {

            const response = await fetch(url, {
                method: "GET",
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                },
                credentials: "same-origin",
                cache: "no-store",
                signal: controller.signal
            });

            // Stuurt de gebruiker door indien de sessie verlopen is.
            if (response.redirected) {
                window.location.assign(response.url);
                return;
            }

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            const html = await response.text();

            // Voorkomt dat oudere zoekresultaten nieuwere vervangen.
            if (requestRevision !== revision) {
                return;
            }

            results.innerHTML = html;

            // Houdt de adresbalk gelijk aan de actieve filters.
            window.history.replaceState(null, "", url);

            status.textContent = "Resultaten bijgewerkt.";

        } catch (error) {

            if (error.name === "AbortError" ||
                requestRevision !== revision) {
                return;
            }

            status.textContent =
                "De resultaten konden niet worden geladen. Probeer opnieuw.";

            console.error("Fout bij het zoeken:", error);

        } finally {

            if (requestRevision === revision) {
                results.setAttribute("aria-busy", "false");
            }
        }
    }

    // Beperkt het aantal aanvragen tijdens het typen.
    function scheduleSearch(delay = 0) {

        clearTimeout(timer);

        if (activeRequest) {
            activeRequest.abort();
        }

        const currentRevision = ++revision;

        results.setAttribute("aria-busy", "true");
        status.textContent = "Laden...";

        timer = setTimeout(() => {
            loadResults(currentRevision);
        }, delay);
    }

    // Zoekt automatisch na 350 milliseconden.
    search.addEventListener("input", () => {
        scheduleSearch(350);
    });

    // Past de categoriefilter onmiddellijk toe.
    category.addEventListener("change", () => {
        scheduleSearch();
    });

    // Voorkomt een volledige paginavernieuwing.
    form.addEventListener("submit", event => {
        event.preventDefault();
        scheduleSearch();
    });

    // Verwijdert alle actieve filters.
    reset.addEventListener("click", event => {

        event.preventDefault();

        search.value = "";
        category.value = "";

        scheduleSearch();
    });
});