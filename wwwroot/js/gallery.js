// Bewaar de gekozen sfeer en synchroniseer de visuele themakiezer.
(() => {
    'use strict';
    const key = 'TheSilhouette.theme';
    const allowed = new Set(['champagne', 'onyx', 'bordeaux', 'olive', 'rose']);
    const root = document.documentElement;
    let theme = 'champagne';
    try { const saved = localStorage.getItem(key); if (allowed.has(saved)) theme = saved; } catch { /* Opslag is optioneel. */ }
    root.dataset.tsTheme = theme;
    document.addEventListener('DOMContentLoaded', () => {
        const controls = [...document.querySelectorAll('.ts-theme-control')];
        const buttons = [...document.querySelectorAll('[data-ts-theme-value]')];
        function apply(value) {
            if (!allowed.has(value)) return;
            theme = value;
            root.dataset.tsTheme = theme;
            buttons.forEach(button => button.setAttribute('aria-pressed', String(button.dataset.tsThemeValue === theme)));
            const current = buttons.find(button => button.dataset.tsThemeValue === theme);
            if (current) document.querySelectorAll('[data-ts-current-theme]').forEach(label => {
                label.textContent = current.querySelector('[data-ts-theme-name]').textContent;
            });
        }
        apply(theme);
        controls.forEach(control => {
            control.hidden = false;
            const summary = control.querySelector('summary');
            control.querySelector('[data-ts-theme-close]').addEventListener('click', () => { control.open = false; summary.focus(); });
            control.addEventListener('keydown', event => {
                if (event.key === 'Escape' && control.open) { event.preventDefault(); control.open = false; summary.focus(); }
            });
        });
        buttons.forEach(button => button.addEventListener('click', () => {
            apply(button.dataset.tsThemeValue);
            try { localStorage.setItem(key, theme); } catch { /* Opslag is optioneel. */ }
        }));
        document.addEventListener('click', event => controls.forEach(control => {
            if (control.open && !control.contains(event.target)) control.open = false;
        }));
        window.addEventListener('storage', event => { if (event.key === key) apply(allowed.has(event.newValue) ? event.newValue : 'champagne'); });
    });
})();
