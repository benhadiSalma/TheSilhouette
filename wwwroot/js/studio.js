// Houd het mobiele menu ook zonder JavaScript toegankelijk.
(() => {
    'use strict';
    const toggle = document.querySelector('[data-ts-menu-toggle]');
    const sidebar = document.getElementById('studio-sidebar');
    if (!toggle || !sidebar) return;
    const mobile = window.matchMedia('(max-width: 860px)');
    const setOpen = open => {
        sidebar.classList.toggle('ts-menu-closed', !open);
        toggle.setAttribute('aria-expanded', String(open));
    };
    const sync = () => { toggle.hidden = !mobile.matches; setOpen(!mobile.matches); };
    toggle.addEventListener('click', () => setOpen(toggle.getAttribute('aria-expanded') !== 'true'));
    sidebar.addEventListener('keydown', event => {
        if (mobile.matches && event.key === 'Escape') { setOpen(false); toggle.focus(); }
    });
    mobile.addEventListener('change', sync);
    sync();
})();
