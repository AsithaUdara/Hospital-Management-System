// SC-A02 (UI): live password-policy checklist and show/hide (eye) toggle.
// This is only a usability aid. The server-side Identity policy and
// CommonPasswordValidator remain the real enforcement.
(function () {
    'use strict';

    var EYE = '<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16" aria-hidden="true">' +
        '<path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.17 8a13 13 0 0 1 1.66-2.04C4.12 4.67 5.88 3.5 8 3.5s3.88 1.17 5.17 2.46A13 13 0 0 1 14.83 8a13 13 0 0 1-1.66 2.04C11.88 11.33 10.12 12.5 8 12.5s-3.88-1.17-5.17-2.46A13 13 0 0 1 1.17 8"/>' +
        '<path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/></svg>';
    var EYE_SLASH = '<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" viewBox="0 0 16 16" aria-hidden="true">' +
        '<path d="M13.36 11.24C15.06 9.72 16 8 16 8s-3-5.5-8-5.5a7 7 0 0 0-2.79.59l.77.77A6 6 0 0 1 8 3.5c2.12 0 3.88 1.17 5.17 2.46A13 13 0 0 1 14.83 8q-.09.13-.2.3c-.33.48-.81 1.12-1.43 1.76z"/>' +
        '<path d="M11.3 9.18a3.5 3.5 0 0 0-4.47-4.47l.82.82a2.5 2.5 0 0 1 2.83 2.83zm-2.94 1.29.82.82a3.5 3.5 0 0 1-4.47-4.47l.82.82a2.5 2.5 0 0 0 2.83 2.83"/>' +
        '<path d="M3.35 5.47q-.27.24-.52.49A13 13 0 0 0 1.17 8l.2.3c.33.48.81 1.12 1.43 1.76C4.12 11.33 5.88 12.5 8 12.5c.72 0 1.4-.13 2.02-.36l.77.77A7 7 0 0 1 8 13.5C3 13.5 0 8 0 8s.94-1.73 2.64-3.24zm10.3 8.89-12-12 .7-.7 12 12z"/></svg>';

    // Show/hide buttons: <button data-toggle-password="InputId">
    document.querySelectorAll('[data-toggle-password]').forEach(function (btn) {
        var input = document.getElementById(btn.getAttribute('data-toggle-password'));
        if (!input) { return; }
        btn.innerHTML = EYE;
        btn.addEventListener('click', function () {
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            btn.innerHTML = show ? EYE_SLASH : EYE;
            btn.setAttribute('aria-pressed', show ? 'true' : 'false');
            btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
            input.focus();
        });
    });

    // Live checklist: <ul id="password-rules"> with <li data-rule="...">
    var list = document.getElementById('password-rules');
    var password = document.getElementById('Password');
    if (!list || !password) { return; }
    var email = document.getElementById('Email');

    // Same rules as the Identity options in Program.cs and CommonPasswordValidator.
    var rules = {
        length: function (p) { return p.length >= 12; },
        upper: function (p) { return /[A-Z]/.test(p); },
        lower: function (p) { return /[a-z]/.test(p); },
        digit: function (p) { return /[0-9]/.test(p); },
        symbol: function (p) { return /[^A-Za-z0-9]/.test(p); },
        unique: function (p) { return new Set(p.split('')).size >= 4; },
        noemail: function (p) {
            var name = email ? (email.value.split('@')[0] || '') : '';
            return p.length > 0 && (name.length < 3 || p.toLowerCase().indexOf(name.toLowerCase()) === -1);
        }
    };

    function update() {
        var p = password.value;
        list.querySelectorAll('[data-rule]').forEach(function (li) {
            var test = rules[li.getAttribute('data-rule')];
            var ok = test ? test(p) : false;
            li.classList.toggle('text-success', ok);
            li.classList.toggle('text-muted', !ok);
            var mark = li.querySelector('.rule-mark');
            if (mark) { mark.textContent = ok ? '✔' : '✖'; }
            var status = li.querySelector('.visually-hidden');
            if (status) { status.textContent = ok ? ' (met)' : ' (not met)'; }
        });
    }

    [password, email].forEach(function (el) {
        if (el) { el.addEventListener('input', update); }
    });
    update();
})();
