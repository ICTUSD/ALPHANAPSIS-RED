(function (window, $) {
    "use strict";

    if (!$ || !$.fn || !$.fn.bootstrapTable) return;

    var ACTIVE_CLASS = "table-skeleton-active";
    var TIMER_KEY = "alphanapsis.tableSkeletonTimer";
    var REVEAL_DELAY = 90;

    function buildSkeletonMarkup() {
        var rows = [];
        var rowIndex;
        var cellIndex;

        for (rowIndex = 0; rowIndex < 10; rowIndex += 1) {
            rows.push("<div class='table-skeleton__row' aria-hidden='true'>");
            for (cellIndex = 0; cellIndex < 7; cellIndex += 1) {
                rows.push("<span class='table-skeleton__bar'></span>");
            }
            rows.push("</div>");
        }

        return [
            "<div class='table-skeleton' role='status' aria-live='polite'>",
            "<span class='sr-only'>Cargando registros...</span>",
            "<div class='table-skeleton__label' aria-hidden='true'><span></span>Cargando registros</div>",
            "<div class='table-skeleton__rows'>",
            rows.join(""),
            "</div>",
            "<div class='table-skeleton__footer' aria-hidden='true'>",
            "<div class='table-skeleton__pagination-info'>",
            "<span class='table-skeleton__shape table-skeleton__summary'></span>",
            "<span class='table-skeleton__shape table-skeleton__page-select'><i></i></span>",
            "</div>",
            "<div class='table-skeleton__pages'>",
            "<span class='table-skeleton__shape table-skeleton__page table-skeleton__page--arrow'></span>",
            "<span class='table-skeleton__shape table-skeleton__page'></span>",
            "<span class='table-skeleton__shape table-skeleton__page'></span>",
            "<span class='table-skeleton__shape table-skeleton__page'></span>",
            "<span class='table-skeleton__shape table-skeleton__page table-skeleton__page--arrow'></span>",
            "</div>",
            "</div>",
            "</div>"
        ].join("");
    }

    var skeletonMarkup = buildSkeletonMarkup();
    var formatLoadingMessage = function () {
        return skeletonMarkup;
    };

    $.fn.bootstrapTable.defaults.formatLoadingMessage = formatLoadingMessage;

    if ($.fn.bootstrapTable.locales) {
        $.each($.fn.bootstrapTable.locales, function (_, locale) {
            locale.formatLoadingMessage = formatLoadingMessage;
        });
    }

    function getInstance($table) {
        return $table.data("bootstrap.table");
    }

    function getContainer($table, instance) {
        if (instance && instance.$container && instance.$container.length) {
            return instance.$container;
        }

        return $table.closest(".bootstrap-table");
    }

    function clearRevealTimer($table) {
        var timer = $table.data(TIMER_KEY);

        if (timer) {
            window.clearTimeout(timer);
            $table.removeData(TIMER_KEY);
        }
    }

    function hideSkeleton(table) {
        $(table).each(function () {
            var $table = $(this);
            var instance = getInstance($table);
            var $container = getContainer($table, instance);

            clearRevealTimer($table);
            $container.removeClass(ACTIVE_CLASS);
            $table.attr("aria-busy", "false");
        });
    }

    function scheduleSkeleton(table, immediate, force) {
        var $table = $(table);

        // Cuando una tabla responde muy rápido, el setTimeout original podía
        // ejecutarse después de load-success y el skeleton no alcanzaba a
        // pintarse durante la carga. El modo forzado se aplica de inmediato
        // si bootstrap-table ya creó su contenedor.
        if (immediate) {
            var currentInstance = getInstance($table);
            var currentContainer = getContainer($table, currentInstance);
            var currentLoading = currentContainer.find(".fixed-table-loading").first();

            if (currentContainer.length && currentLoading.length) {
                clearRevealTimer($table);
                currentContainer.addClass(ACTIVE_CLASS);
                $table.attr("aria-busy", "true");
                return;
            }
        }

        window.setTimeout(function () {
            var instance = getInstance($table);
            var hasRemoteSource = instance && (instance.options.url || instance.options.ajax);
            var $container;
            var $loading;
            var reveal;
            var timer;

            if (!force && !hasRemoteSource) return;

            $container = getContainer($table, instance);
            $loading = $container.find(".fixed-table-loading").first();

            if (!$container.length || !$loading.length || (!force && !$loading.is(":visible"))) return;

            clearRevealTimer($table);

            reveal = function () {
                $table.removeData(TIMER_KEY);

                if (force || $loading.is(":visible")) {
                    $container.addClass(ACTIVE_CLASS);
                    $table.attr("aria-busy", "true");
                }
            };

            if (immediate) {
                reveal();
                return;
            }

            timer = window.setTimeout(reveal, REVEAL_DELAY);
            $table.data(TIMER_KEY, timer);
        }, 0);
    }

    $(document).on(
        "pre-body.bs.table refresh.bs.table page-change.bs.table sort.bs.table search.bs.table",
        "table",
        function () {
            scheduleSkeleton(this, false, false);
        }
    );

    $(document).on(
        "load-success.bs.table load-error.bs.table",
        "table",
        function () {
            hideSkeleton(this);
        }
    );

    window.AlphanapsisTableSkeleton = {
        show: function (selector) {
            $(selector).each(function () {
                scheduleSkeleton(this, true, true);
            });
        },
        hide: function (selector) {
            hideSkeleton($(selector));
        }
    };
}(window, window.jQuery));
