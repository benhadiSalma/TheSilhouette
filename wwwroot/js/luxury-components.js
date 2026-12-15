// Decoratieve pictogrammen. Geen wijziging van tekst, URL, formulier of AJAX-handler.
(() => {
    'use strict';
    const root = document.querySelector('.ts-studio-main');
    if (!root) return;
    const selector = 'a.btn,button.btn,button.ts-plaque-button,a.ts-plaque-button,a.ts-outline-button,button.ts-outline-button';
    const normalize = s => s.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().trim().replace(/^\+\s*/, '');
    const patterns = [
        ['delete', /^(delete|supprimer|verwijderen|wissen)(\b|$)/],
        ['edit', /^(edit|modifier|bewerken|aanpassen)(\b|$)/],
        ['details', /^(details?|view|voir|bekijken|search|rechercher|zoeken)(\b|$)/],
        ['create', /^(create|add|ajouter|creer|composer|toevoegen|maken|samenstellen)(\b|$)/],
        ['save', /^(save|enregistrer|opslaan|bewaren|update|confirmer|bevestigen)(\b|$)/],
        ['back', /^(back|cancel|retour|annuler|terug|annuleren|reset|reinitialiser)(\b|$)/],
        ['lock', /^(block|unblock|bloquer|debloquer|blokkeren|deblokkeren|lock|unlock)(\b|$)/]
    ];
    function decorate(el) {
        if (el.matches('.btn-close,[aria-pressed],[data-demo-page],[data-demo-heart]') || el.closest('[data-ajax-favorite]')) return;
        if (!el.textContent.trim()) return;
        let kind = null;
        const raw = el.getAttribute('href') || el.getAttribute('formaction') || '';
        if (raw && raw !== '#') {
            try {
                const url = new URL(raw, location.href);
                if (url.origin === location.origin) {
                    const parts = url.pathname.toLowerCase().split('/');
                    kind = ['details','edit','delete','create'].find(p => parts.includes(p)) || null;
                }
            } catch { /* Decoratie mag navigatie nooit blokkeren. */ }
        }
        if (!kind) kind = patterns.find(([,regex]) => regex.test(normalize(el.textContent)))?.[0];
        if (!kind && el.closest('.ts-piece-actions')) {
            kind = el.classList.contains('btn-outline-danger') ? 'delete' : el.classList.contains('btn-outline-primary') ? 'edit' : 'details';
        }
        el.dataset.lcAction = kind || 'generic';
    }
    function scan(node) {
        if (!(node instanceof Element)) return;
        if (node.matches(selector)) decorate(node);
        node.querySelectorAll(selector).forEach(decorate);
    }
    scan(root);
    // Ook nieuw gerenderde resultaten na een AJAX-filter krijgen dezelfde decoratie.
    const observer = new MutationObserver(records => records.forEach(record => record.addedNodes.forEach(scan)));
    observer.observe(root, {childList:true, subtree:true});
})();
