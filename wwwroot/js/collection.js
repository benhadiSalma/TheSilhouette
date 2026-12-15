// De weergave staat buiten het AJAX-resultaat en blijft behouden bij filteren.
(() => {
    'use strict';
    const wardrobe = document.querySelector('[data-ts-wardrobe]');
    if (!wardrobe) return;
    const choices = [...wardrobe.querySelectorAll('[data-ts-view-choice]')];
    const group = wardrobe.querySelector('.ts-view-switch');
    if (!group || !choices.length) return;
    const key = 'TheSilhouette.wardrobeView';
    function apply(value) {
        const mode = value === 'catalogue' ? 'catalogue' : 'cabinet';
        wardrobe.dataset.tsView = mode;
        choices.forEach(button => button.setAttribute('aria-pressed', String(button.dataset.tsViewChoice === mode)));
    }
    let saved;
    try { saved = localStorage.getItem(key); } catch { /* De standaardweergave blijft bruikbaar. */ }
    apply(saved);
    choices.forEach(button => button.addEventListener('click', () => {
        apply(button.dataset.tsViewChoice);
        try { localStorage.setItem(key, wardrobe.dataset.tsView); } catch { /* Alleen voor deze pagina. */ }
    }));
    group.hidden = false;
})();
