document.addEventListener("DOMContentLoaded", () => {

    const status = document.getElementById("outfitAjaxStatus");

    if (!status) {
        return;
    }

    // Toont een melding zonder de pagina opnieuw te laden.
    function showMessage(message, success) {

        status.textContent = message;

        status.className = success
            ? "alert alert-success mb-3"
            : "alert alert-danger mb-3";
    }

    // Onderschept enkel de formulieren voor favorieten.
    document.addEventListener("submit", async event => {

        const form = event.target;

        if (!(form instanceof HTMLFormElement) ||
            !form.matches("[data-ajax-favorite]")) {
            return;
        }

        event.preventDefault();

        const button = form.querySelector("button[type='submit']");

        if (!button || button.disabled) {
            return;
        }

        // Voorkomt dubbele aanvragen.
        button.disabled = true;

        try {

            // Bevat ook het automatisch gegenereerde CSRF-token.
            const formData = new FormData(form);

            const response = await fetch(form.action, {

                method: "POST",

                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    "Accept": "application/json"
                },

                credentials: "same-origin",

                body: formData
            });

            if (response.redirected) {
                window.location.assign(response.url);
                return;
            }

            if (!response.ok) {
                throw new Error(`HTTP ${response.status}`);
            }

            const data = await response.json();

            // Past het hartje aan volgens de serverresponse.
            button.textContent = data.isFavorite ? "♥" : "♡";

            button.classList.toggle(
                "btn-danger", data.isFavorite);

            button.classList.toggle(
                "btn-outline-danger", !data.isFavorite);

            button.setAttribute(
                "aria-pressed", String(data.isFavorite));

            showMessage(data.message, true);

            // Verwijdert de kaart wanneer enkel favorieten zichtbaar zijn.
            const favoritesOnly =
                status.dataset.favoritesOnly === "true";

            if (favoritesOnly && !data.isFavorite) {

                const card = form.closest("[data-outfit-card]");

                if (card) {
                    card.remove();
                }

                const remainingCards =
                    document.querySelectorAll("[data-outfit-card]");

                if (remainingCards.length === 0) {
                    showMessage(
                        "Geen favoriete outfits gevonden.", true);
                }
            }

        } catch (error) {

            showMessage(
                "De favorietenstatus kon niet worden bijgewerkt. Probeer opnieuw.",
                false);

            console.error("Fout bij favorieten:", error);

        } finally {

            button.disabled = false;
        }
    });
});