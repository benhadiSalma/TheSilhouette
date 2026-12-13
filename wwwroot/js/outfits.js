document.addEventListener("DOMContentLoaded", () => {
    const status = document.getElementById("outfitAjaxStatus");
    if (!status) return;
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
        } finally { button.disabled = false; }
    });
});
