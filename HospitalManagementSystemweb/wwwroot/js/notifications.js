// App-wide toasts using the Bootstrap 5 Toast component (no CDN, no extra library).
// Server-side messages are rendered by _Notifications.cshtml from TempData;
// this script shows them and offers window.simsToast(message, type) for client-side use.
(function () {
    'use strict';

    var STYLES = {
        success: { css: ['bg-success', 'text-white'], title: 'Success' },
        update: { css: ['bg-info'], title: 'Updated' },
        delete: { css: ['bg-warning'], title: 'Deleted' },
        info: { css: ['bg-primary', 'text-white'], title: 'Notice' },
        error: { css: ['bg-danger', 'text-white'], title: 'Error' }
    };

    function getContainer() {
        var container = document.getElementById('toast-container');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container';
            container.className = 'toast-container position-fixed top-0 end-0 p-3';
            document.body.appendChild(container);
        }
        return container;
    }

    function show(el) {
        if (window.bootstrap && window.bootstrap.Toast) {
            new window.bootstrap.Toast(el).show();
            el.addEventListener('hidden.bs.toast', function () { el.remove(); });
        }
    }

    // Client-side toast. The message is set with textContent, never as HTML.
    window.simsToast = function (message, type) {
        var style = STYLES[type] || STYLES.info;
        var isError = type === 'error';
        var white = style.css.indexOf('text-white') !== -1;

        var toast = document.createElement('div');
        toast.className = 'toast align-items-center border-0 ' + style.css.join(' ');
        toast.setAttribute('role', isError ? 'alert' : 'status');
        toast.setAttribute('aria-live', isError ? 'assertive' : 'polite');
        toast.setAttribute('aria-atomic', 'true');
        toast.setAttribute('data-bs-delay', '5000');

        var row = document.createElement('div');
        row.className = 'd-flex';

        var body = document.createElement('div');
        body.className = 'toast-body';
        var title = document.createElement('strong');
        title.className = 'me-1';
        title.textContent = style.title + ':';
        body.appendChild(title);
        body.appendChild(document.createTextNode(' ' + String(message)));

        var close = document.createElement('button');
        close.type = 'button';
        close.className = (white ? 'btn-close btn-close-white' : 'btn-close') + ' me-2 m-auto';
        close.setAttribute('data-bs-dismiss', 'toast');
        close.setAttribute('aria-label', 'Close');

        row.appendChild(body);
        row.appendChild(close);
        toast.appendChild(row);
        getContainer().appendChild(toast);
        show(toast);
    };

    // Show the toasts rendered by the server.
    document.querySelectorAll('#toast-container .toast').forEach(show);
})();
