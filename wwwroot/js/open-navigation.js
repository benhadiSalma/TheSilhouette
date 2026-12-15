(() => {
    'use strict';
    // Alleen de aangemelde werkruimte; de publieke entree blijft ongewijzigd.
    const root = document.querySelector('.ts-studio-signed');
    if (!root) return;
    const toggle = root.querySelector('[data-ts-preferences-toggle]');
    const controls = root.querySelector('#ts-studio-preferences');
    const bar = toggle?.closest('.ts-studio-topbar');
    const key = 'thesilhouette.preferences.collapsed';
    if (toggle && controls && bar) {
        let collapsed = false;
        try { collapsed = localStorage.getItem(key) === '1'; } catch { /* Opslag kan geblokkeerd zijn. */ }
        const apply = () => {
            if (collapsed) controls.querySelectorAll('details[open]').forEach(x => { x.open = false; });
            controls.hidden = collapsed;
            bar.classList.toggle('ts-preferences-folded', collapsed);
            toggle.setAttribute('aria-expanded', String(!collapsed));
            const label = collapsed ? toggle.dataset.showLabel : toggle.dataset.hideLabel;
            toggle.setAttribute('aria-label', label);
            toggle.title = label;
        };
        toggle.hidden = false;
        apply();
        toggle.addEventListener('click', () => {
            collapsed = !collapsed;
            apply();
            try { localStorage.setItem(key, collapsed ? '1' : '0'); } catch { /* Geen invloed op de bediening. */ }
        });
    }
    // Alleen op het profiel: behoud de semantische paginatitel, maar toon geen dubbele kop.
    if (!/\/Identity\/Account\/Manage(?:\/Index)?\/?$/i.test(location.pathname)) return;
    const account = root.querySelector('.ts-account-content');
    if (!account) return;
    const normalize = value => value.trim().replace(/\s+/g, ' ').toLowerCase();
    const personal = ['persoonlijke gegevens','persoonlijke informatie','informations personnelles','personal information','personal details'];
    const profile = ['mijn profiel','mon profil','my profile','profiel','profil','profile'];
    const heading = Array.from(account.querySelectorAll('h2,h3')).find(h => personal.includes(normalize(h.textContent)));
    const title = Array.from(account.querySelectorAll('h1,h2')).find(h => profile.includes(normalize(h.textContent)));
    if (heading && title && heading !== title) {
        title.classList.add('ts-redundant-title');
        const description = title.nextElementSibling;
        if (description?.tagName === 'P' && ['beheer je persoonlijke gegevens en instellingen.','gérez vos informations personnelles et vos paramètres.','manage your personal information and settings.'].includes(normalize(description.textContent))) {
            description.classList.add('ts-redundant-description');
        }
    }
})();
