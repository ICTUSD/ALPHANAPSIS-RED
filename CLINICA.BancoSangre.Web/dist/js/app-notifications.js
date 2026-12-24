(function (window, document) {
    'use strict';

    var activeToasts = [];
    var recentMessages = {};
    var toastSequence = 0;
    var nativeAlert = window.alert;
    var TYPE_ALIASES = {
        danger: 'error',
        error: 'error',
        warning: 'warning',
        warn: 'warning',
        success: 'success',
        info: 'info',
        question: 'question'
    };

    function normalizeType(type) {
        var normalized = String(type || '').toLowerCase().replace('alert-', '').trim();
        return TYPE_ALIASES[normalized] || 'info';
    }

    function textFromHtml(value) {
        if (value === undefined || value === null) {
            return '';
        }

        if (value.nodeType) {
            return String(value.textContent || value.innerText || '').replace(/\s+/g, ' ').trim();
        }

        var decoder = document.createElement('div');
        decoder.innerHTML = String(value);
        return String(decoder.textContent || decoder.innerText || '').replace(/\s+/g, ' ').trim();
    }

    function inferType(message) {
        var value = textFromHtml(message).toLowerCase();

        if (/error|no se pudo|no se ha podido|no fue posible|fall[oó]|incorrect|inv[aá]lid|denegad|problema/.test(value)) {
            return 'error';
        }
        if (/advert|advent|debe |debes |seleccion|no puede|requerid|pendiente|cuidado/.test(value)) {
            return 'warning';
        }
        if (/[eé]xito|correctamente|registrad|guardad|actualizad|modificad|eliminad|completad/.test(value)) {
            return 'success';
        }
        return 'info';
    }

    function defaultTitle(type) {
        return {
            success: 'Operación exitosa',
            warning: 'Advertencia',
            error: 'Ocurrió un problema',
            info: 'Información',
            question: 'Consulta'
        }[type] || 'Información';
    }

    function defaultTimer(type) {
        return {
            success: 3600,
            info: 4400,
            question: 4800,
            warning: 5600,
            error: 6500
        }[type] || 4400;
    }

    function cleanLeadingTitle(message) {
        return String(message || '')
            .replace(/^(error|advertencia|adventencia|informaci[oó]n|[eé]xito)\s*[!:\-–—]*\s*/i, '')
            .trim();
    }

    function createDeferred() {
        if (window.jQuery && window.jQuery.Deferred) {
            var deferred = window.jQuery.Deferred();
            return { promise: deferred.promise(), resolve: deferred.resolve };
        }

        var callbacks = [];
        var resolved = false;
        var result;
        return {
            promise: {
                then: function (callback) {
                    if (typeof callback !== 'function') {
                        return this;
                    }
                    if (resolved) {
                        callback(result);
                    } else {
                        callbacks.push(callback);
                    }
                    return this;
                }
            },
            resolve: function (value) {
                resolved = true;
                result = value;
                while (callbacks.length) {
                    callbacks.shift()(value);
                }
            }
        };
    }

    function ensureRegion() {
        var region = document.getElementById('appToastRegion');
        if (region) {
            return region;
        }

        if (!document.body) {
            return null;
        }

        region = document.createElement('section');
        region.id = 'appToastRegion';
        region.className = 'app-toast-region';
        region.setAttribute('aria-label', 'Notificaciones del sistema');
        document.body.appendChild(region);
        return region;
    }

    function normalizeOptions(input, text, icon, argumentCount) {
        var options = {};

        if (input && typeof input === 'object' && !input.nodeType) {
            for (var property in input) {
                if (Object.prototype.hasOwnProperty.call(input, property)) {
                    options[property] = input[property];
                }
            }
        } else if (argumentCount > 1) {
            options.title = input;
            options.text = text;
            options.icon = icon;
        } else {
            options.text = input;
        }

        var rawMessage = options.text !== undefined ? options.text :
            (options.html !== undefined ? options.html : options.message);
        var message = textFromHtml(rawMessage);
        var type = normalizeType(options.icon || options.type || inferType(message || options.title));
        var explicitTitle = textFromHtml(options.title);

        if (!explicitTitle) {
            message = cleanLeadingTitle(message);
        }

        return {
            type: type,
            title: explicitTitle || defaultTitle(type),
            message: message,
            timer: Math.max(1200, parseInt(options.timer, 10) || defaultTimer(type)),
            onClose: options.onClose || options.didClose,
            source: options.source || 'app'
        };
    }

    function iconForType(type) {
        return {
            success: '✓',
            warning: '!',
            error: '×',
            info: 'i',
            question: '?'
        }[type] || 'i';
    }

    function removeActive(toast) {
        for (var index = activeToasts.length - 1; index >= 0; index--) {
            if (activeToasts[index] === toast) {
                activeToasts.splice(index, 1);
            }
        }
    }

    function show(input, text, icon) {
        var options = normalizeOptions(input, text, icon, arguments.length);
        var deferred = createDeferred();
        var region = ensureRegion();

        if (!region) {
            window.setTimeout(function () {
                show(input, text, icon).then(deferred.resolve);
            }, 0);
            return deferred.promise;
        }

        var dedupeKey = options.type + '|' + options.title + '|' + options.message;
        var now = new Date().getTime();
        if (recentMessages[dedupeKey] && now - recentMessages[dedupeKey] < 700) {
            deferred.resolve({ isDismissed: true, dismiss: 'duplicate' });
            return deferred.promise;
        }
        recentMessages[dedupeKey] = now;

        while (activeToasts.length >= 5) {
            activeToasts[0].dismiss('queue');
        }

        var toast = document.createElement('article');
        var toastId = 'appToast' + (++toastSequence);
        var iconNode = document.createElement('span');
        var content = document.createElement('span');
        var titleNode = document.createElement('strong');
        var messageNode = document.createElement('span');
        var closeButton = document.createElement('button');
        var progress = document.createElement('span');
        var progressBar = document.createElement('span');
        var closed = false;
        var timerId = null;
        var startedAt = 0;
        var remaining = options.timer;

        toast.id = toastId;
        toast.className = 'app-toast app-toast--' + options.type;
        toast.setAttribute('role', options.type === 'error' || options.type === 'warning' ? 'alert' : 'status');
        toast.setAttribute('aria-live', options.type === 'error' || options.type === 'warning' ? 'assertive' : 'polite');
        toast.setAttribute('aria-atomic', 'true');

        iconNode.className = 'app-toast__icon';
        iconNode.setAttribute('aria-hidden', 'true');
        iconNode.textContent = iconForType(options.type);

        content.className = 'app-toast__content';
        titleNode.className = 'app-toast__title';
        titleNode.textContent = options.title;
        messageNode.className = 'app-toast__message';
        messageNode.textContent = options.message || options.title;
        content.appendChild(titleNode);
        content.appendChild(messageNode);

        closeButton.type = 'button';
        closeButton.className = 'app-toast__close';
        closeButton.setAttribute('aria-label', 'Cerrar notificación');
        closeButton.innerHTML = '&times;';

        progress.className = 'app-toast__progress';
        progressBar.style.animationDuration = options.timer + 'ms';
        progress.appendChild(progressBar);

        toast.appendChild(iconNode);
        toast.appendChild(content);
        toast.appendChild(closeButton);
        toast.appendChild(progress);
        region.appendChild(toast);

        function finish(reason) {
            if (closed) {
                return;
            }
            closed = true;
            window.clearTimeout(timerId);
            toast.classList.remove('is-visible', 'is-paused');
            toast.classList.add('is-closing');
            removeActive(api);

            window.setTimeout(function () {
                if (toast.parentNode) {
                    toast.parentNode.removeChild(toast);
                }
            }, 220);

            if (typeof options.onClose === 'function') {
                window.setTimeout(function () { options.onClose(); }, 0);
            }
            deferred.resolve({ isDismissed: true, dismiss: reason || 'timer' });
        }

        function startTimer() {
            startedAt = new Date().getTime();
            timerId = window.setTimeout(function () { finish('timer'); }, remaining);
        }

        function pauseTimer() {
            if (closed) {
                return;
            }
            window.clearTimeout(timerId);
            remaining = Math.max(250, remaining - (new Date().getTime() - startedAt));
            toast.classList.add('is-paused');
        }

        function resumeTimer() {
            if (closed) {
                return;
            }
            toast.classList.remove('is-paused');
            startTimer();
        }

        var api = { element: toast, dismiss: finish, promise: deferred.promise };
        activeToasts.push(api);
        closeButton.addEventListener('click', function () { finish('close'); });
        toast.addEventListener('mouseenter', pauseTimer);
        toast.addEventListener('mouseleave', resumeTimer);
        toast.addEventListener('focusin', pauseTimer);
        toast.addEventListener('focusout', resumeTimer);

        window.setTimeout(function () { toast.classList.add('is-visible'); }, 16);
        startTimer();
        return deferred.promise;
    }

    function fromAlertClass(alertClass, message) {
        var type = normalizeType(alertClass || inferType(message));
        return show({ icon: type, text: message, source: 'bootstrap-alert' });
    }

    function closeAll() {
        var copy = activeToasts.slice(0);
        for (var index = 0; index < copy.length; index++) {
            copy[index].dismiss('close-all');
        }
    }

    function patchBootbox() {
        if (!window.bootbox || !window.bootbox.alert || window.bootbox.alert.__appNotifyPatched) {
            return;
        }

        var originalBootboxAlert = window.bootbox.alert;
        var adapter = function (message, callback) {
            var options = message && typeof message === 'object' ? message : { message: message, callback: callback };
            var alertMessage = options.message !== undefined ? options.message : options.text;
            var result = show({
                icon: options.icon || options.type || inferType(alertMessage),
                title: options.title,
                text: alertMessage,
                timer: options.timer,
                source: 'bootbox'
            });
            var onClose = options.callback || callback;

            if (typeof onClose === 'function') {
                result.then(function () { onClose(); });
            }

            return {
                modal: function () { return this; },
                on: function () { return this; },
                data: function () { return this; }
            };
        };

        adapter.__appNotifyPatched = true;
        adapter.__original = originalBootboxAlert;
        window.bootbox.alert = adapter;
    }

    function closestStaticAlert(node) {
        var element = node && node.nodeType === 1 ? node : node && node.parentNode;
        while (element && element !== document.body) {
            var id = element.id || '';
            if (/^alertBox/i.test(id) || (element.classList && element.classList.contains('alert') &&
                (element.classList.contains('alert-success') || element.classList.contains('alert-warning') ||
                 element.classList.contains('alert-danger') || element.classList.contains('alert-info')))) {
                return element;
            }
            element = element.parentNode;
        }
        return null;
    }

    function processStaticAlert(element) {
        if (!element ||
            element.getAttribute('data-app-notify-static') === 'true' ||
            (element.closest && element.closest('.app-toast-region'))) {
            return;
        }

        var message = textFromHtml(element.innerHTML);
        if (!message) {
            element.removeAttribute('data-app-notify-message');
            return;
        }

        var type = element.classList.contains('alert-success') ? 'success' :
            (element.classList.contains('alert-warning') ? 'warning' :
                (element.classList.contains('alert-danger') ? 'error' : 'info'));
        var signature = type + '|' + message;
        if (element.getAttribute('data-app-notify-message') === signature) {
            return;
        }

        element.setAttribute('data-app-notify-message', signature);
        element.setAttribute('aria-hidden', 'true');
        element.classList.add('app-static-alert-converted');
        show({ icon: type, text: message, source: 'static-alert' });
    }

    function observeStaticAlerts() {
        var alerts = document.querySelectorAll('[id^="alertBox"], .alert.alert-success, .alert.alert-warning, .alert.alert-danger, .alert.alert-info');
        for (var index = 0; index < alerts.length; index++) {
            processStaticAlert(alerts[index]);
        }

        if (!window.MutationObserver || !document.body) {
            return;
        }

        var observer = new MutationObserver(function (mutations) {
            for (var mutationIndex = 0; mutationIndex < mutations.length; mutationIndex++) {
                var mutation = mutations[mutationIndex];
                var targetAlert = closestStaticAlert(mutation.target);
                if (targetAlert) {
                    processStaticAlert(targetAlert);
                }
                for (var nodeIndex = 0; nodeIndex < mutation.addedNodes.length; nodeIndex++) {
                    var addedAlert = closestStaticAlert(mutation.addedNodes[nodeIndex]);
                    if (addedAlert) {
                        processStaticAlert(addedAlert);
                    }
                }
            }
        });

        observer.observe(document.body, { childList: true, subtree: true, characterData: true, attributes: true, attributeFilter: ['class'] });
    }

    var AppNotify = {
        show: show,
        success: function (message, title) { return show({ icon: 'success', title: title, text: message }); },
        warning: function (message, title) { return show({ icon: 'warning', title: title, text: message }); },
        error: function (message, title) { return show({ icon: 'error', title: title, text: message }); },
        danger: function (message, title) { return show({ icon: 'error', title: title, text: message }); },
        info: function (message, title) { return show({ icon: 'info', title: title, text: message }); },
        question: function (message, title) { return show({ icon: 'question', title: title, text: message }); },
        fromAlertClass: fromAlertClass,
        inferType: inferType,
        closeAll: closeAll,
        patchBootbox: patchBootbox
    };

    window.AppNotify = AppNotify;
    window.Swal = window.Swal || {};
    window.Swal.fire = function (input, text, icon) { return show(input, text, icon); };
    window.Swal.mixin = function (defaults) {
        return {
            fire: function (options) {
                var merged = {};
                var property;
                for (property in defaults) {
                    if (Object.prototype.hasOwnProperty.call(defaults, property)) {
                        merged[property] = defaults[property];
                    }
                }
                if (options && typeof options === 'object') {
                    for (property in options) {
                        if (Object.prototype.hasOwnProperty.call(options, property)) {
                            merged[property] = options[property];
                        }
                    }
                } else {
                    merged.text = options;
                }
                return show(merged);
            }
        };
    };
    window.swal = function (input, text, icon) { return show(input, text, icon); };
    window.alert = function (message) { return show({ icon: inferType(message), text: message, source: 'native-alert' }); };
    window.alert.nativeAlert = nativeAlert;

    function initialize() {
        ensureRegion();
        patchBootbox();
        observeStaticAlerts();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initialize);
    } else {
        initialize();
    }
})(window, document);
