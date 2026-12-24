(function (window, $) {
    "use strict";

    if (!$) return;

    var modules = {
        cargo: { title: "Cargos", list: "Listado de cargos", existing: true },
        centrosalud: { title: "Centros de salud", list: "Listado de centros de salud" },
        procedencia: { title: "Procedencias", list: "Listado de procedencias" },
        consultorio: { title: "Consultorios", list: "Listado de consultorios" },
        especialidad: { title: "Especialidades", list: "Listado de especialidades" },
        estadocivil: { title: "Estados civiles", list: "Listado de estados civiles" },
        factor: { title: "Factores sanguíneos", list: "Listado de factores sanguíneos" },
        frecuencia: { title: "Frecuencias", list: "Listado de frecuencias" },
        grupo: { title: "Grupos sanguíneos", list: "Listado de grupos sanguíneos" },
        servicios: { title: "Servicios", list: "Listado de servicios" },
        tipodocumento: { title: "Tipos de documento", list: "Listado de tipos de documento" },
        tipodonante: { title: "Tipos de donante", list: "Listado de tipos de donante" },
        tipodonacion: { title: "Tipos de donación", list: "Listado de tipos de donación" },
        medico: { title: "Médicos", list: "Listado de médicos", dense: true },
        tipofiliacion: { title: "Tipos de filiación", list: "Listado de tipos de filiación" },
        tipoinstruccion: { title: "Tipos de instrucción", list: "Listado de tipos de instrucción" },
        tipopostulante: { title: "Tipos de postulante", list: "Listado de tipos de postulante" },
        tiporeposicion: { title: "Tipos de reposición", list: "Listado de tipos de reposición" },
        hemocomponentes: { title: "Valores de hemocomponentes", list: "Listado de hemocomponentes" },
        institucion: { title: "Instituciones", list: "Listado de instituciones" },
        tipoeliminacion: { title: "Tipos de eliminación", list: "Listado de tipos de eliminación" },
        usuario: { title: "Usuarios", list: "Listado de usuarios", existing: true, searchPlaceholder: "Busca por código, usuario, nombres o apellidos" }
    };

    function currentModule() {
        var path = (window.location.pathname || "").replace(/\/+$/, "");
        var segment = path.substring(path.lastIndexOf("/") + 1).toLowerCase();
        return { key: segment, data: modules[segment] };
    }

    function homeUrl() {
        var href = $(".main-header .logo").attr("href");
        return href || "/Mantenimiento/Bienvenido";
    }

    function decorateButton($button, modifier, icon, text) {
        if (!$button.length) return $button;

        $button
            .removeClass("btn-primary btn-danger btn_float")
            .addClass("maintenance-btn maintenance-btn--" + modifier)
            .attr("title", text)
            .empty()
            .append($("<i/>", { "class": "fa " + icon, "aria-hidden": "true" }))
            .append(document.createTextNode(" " + text));

        return $button;
    }

    function buildField($group) {
        var $control = $group.find(".form-control").first().detach();
        var $label = $group.find("label").first().detach();
        var controlId = $control.attr("id");
        var $field = $("<div/>", { "class": "maintenance-field" });

        if (!$control.length) return null;

        if ($label.length) {
            if (controlId) $label.attr("for", controlId);
            $label.text($.trim($label.text()));
            $field.append($label);
        }

        $control.attr("autocomplete", "off");
        $field.append($control);
        return $field;
    }

    function getGeneralSearchPlaceholder($sourceFields, moduleInfo) {
        var labels = [];

        $sourceFields.find("label").each(function () {
            var label = $.trim($(this).text()).replace(/\s+/g, " ");
            if (label && $.inArray(label.toLowerCase(), labels) === -1) {
                labels.push(label.toLowerCase());
            }
        });

        if (moduleInfo && moduleInfo.searchPlaceholder) return moduleInfo.searchPlaceholder;
        if (!labels.length) return "Busca por cualquier dato";
        if (labels.length > 4) return "Busca por nombres, códigos, lotes o números";
        return "Busca por " + labels.join(", ");
    }

    function compactSearchFields($filterGrid, moduleInfo, $scope) {
        var $sourceControls = $filterGrid.find("input[type='text'][id^='ptxt']:not([readonly]):not(:disabled)");
        var $sourceFields = $sourceControls.closest(".maintenance-field");
        var usesServerGeneral = $filterGrid.attr("data-general-search-server") === "true";
        var placeholder = moduleInfo.searchPlaceholder || (moduleInfo.key === "medico"
            ? "Busca por código, código interno, documento o nombres"
            : "Busca por código o nombre");
        placeholder = getGeneralSearchPlaceholder($sourceFields, moduleInfo);
        var $generalField;
        var $generalInput;
        var $clearButton;

        if (!$sourceControls.length || $filterGrid.find("#ptxtBusquedaGeneral").length) return;

        $generalField = $("<div/>", { "class": "maintenance-field maintenance-field--general-search" });
        $generalField.append($("<label/>", { "for": "ptxtBusquedaGeneral" }).text("Búsqueda general"));
        $generalInput = $("<input/>", {
            id: "ptxtBusquedaGeneral",
            type: "search",
            "class": "form-control",
            maxlength: 100,
            placeholder: placeholder,
            "aria-label": placeholder
        }).attr("autocomplete", "off");
        $clearButton = $("<button/>", {
            type: "button",
            "class": "maintenance-general-search__clear",
            title: "Borrar búsqueda",
            "aria-label": "Borrar búsqueda"
        }).append($("<i/>", { "class": "fa fa-times", "aria-hidden": "true" }));

        $generalField.append(
            $("<span/>", { "class": "maintenance-general-search__icon", "aria-hidden": "true" })
                .append($("<i/>", { "class": "fa fa-search" }))
        ).append($generalInput, $clearButton);

        function synchronizeSearch() {
            var value = $.trim($generalInput.val() || "");
            $sourceControls.val(usesServerGeneral ? "" : value);
            $clearButton.toggleClass("is-visible", value.length > 0);
        }

        $sourceFields.addClass("maintenance-search-source-field");
        $sourceControls.attr({ tabindex: "-1", "aria-hidden": "true" });
        $filterGrid.prepend($generalField);

        $generalInput.on("input change", synchronizeSearch);
        $generalInput.on("keydown", function (event) {
            if (event.which === 13) {
                event.preventDefault();
                synchronizeSearch();
                $scope.find("#btnConsultar").trigger("click");
            }
        });
        $scope.find("#btnConsultar").on("click.maintenanceMultiSearch", synchronizeSearch);
        $clearButton.on("click", function () {
            $generalInput.val("");
            synchronizeSearch();
            $generalInput.focus();
            $scope.find("#btnConsultar").trigger("click");
        });
        $scope.find("#btnLimpiar").remove();
    }

    function addInlineClear($field, $input, $scope) {
        var $wrap;
        var $clear;

        if (!$field.length || !$input.length || $field.find(".maintenance-inline-clear").length) return;
        if ($input.closest(".maintenance-field--general-search").length) return;

        $wrap = $("<span/>", { "class": "maintenance-inline-clear-wrap" });
        $input.wrap($wrap);
        $wrap = $input.parent();
        $clear = $("<button/>", {
            type: "button",
            "class": "maintenance-inline-clear",
            title: "Borrar filtro",
            "aria-label": "Borrar filtro"
        }).append($("<i/>", { "class": "fa fa-times", "aria-hidden": "true" }));

        $wrap.append($clear);
        $field.addClass("maintenance-field--inline-clear");

        function refreshClear() {
            $clear.toggleClass("is-visible", $.trim($input.val() || "").length > 0);
        }

        $input.on("input change", refreshClear);
        $clear.on("click", function () {
            $input.val("").trigger("input").focus();
            $scope.find("#btnConsultar").trigger("click");
        });
        refreshClear();
    }

    function enhanceCustomListings() {
        var $view = $("#view_list").first();

        if (!$view.length) return;

        $view.find(".maintenance-hero .maintenance-hero__controls > [class*='filter-grid']").each(function () {
            var $filterGrid = $(this);
            var $sourceInputs = $filterGrid.find("input[type='text'][id^='ptxt']:not([readonly]):not(:disabled)");
            var $textInputs = $filterGrid.find("input[type='text']:not([readonly]):not(:disabled)");
            var customInfo = {
                key: "custom-listing",
                searchPlaceholder: "Busca por nombres, códigos, lotes o números"
            };

            if (!$textInputs.length) return;

            if ($sourceInputs.length > 1) {
                if (!$filterGrid.find("#ptxtBusquedaGeneral").length) {
                    $filterGrid.attr("data-general-search-server", "true");
                }
                compactSearchFields($filterGrid, customInfo, $view);
                $view.addClass("maintenance-page--single-search");
            } else {
                var $singleInput = $sourceInputs.length ? $sourceInputs.first() : $textInputs.first();
                addInlineClear($singleInput.closest(".maintenance-field"), $singleInput, $view);
                $view.find("#btnLimpiar").remove();
            }
        });

        $view.find(".maintenance-hero__controls #btnLimpiar").remove();
    }

    $(document).off("ajaxSend.maintenanceGeneralSearch").on("ajaxSend.maintenanceGeneralSearch", function (event, jqXHR, settings) {
        var $generalInput = $("#ptxtBusquedaGeneral").first();
        var $filterGrid = $generalInput.closest("[class*='filter-grid']");
        var value;

        if (!$generalInput.length || !$filterGrid.length || $filterGrid.attr("data-general-search-server") !== "true") return;
        if (!settings || !settings.url || !/Listar/i.test(settings.url)) return;

        value = $.trim($generalInput.val() || "");
        if (!value) return;

        if (typeof settings.data === "string") {
            // Bootstrap Table envía POST como JSON. Concatenar "&campo=valor"
            // a ese texto produce JSON inválido y el servidor pierde los filtros.
            if ((settings.contentType || "").toLowerCase().indexOf("application/json") !== -1) {
                try {
                    var parametros = JSON.parse(settings.data || "{}");
                    parametros.busquedaGeneral = value;
                    settings.data = JSON.stringify(parametros);
                } catch (error) {
                    // No modificar una carga desconocida; la vista conserva sus
                    // propios parámetros y evita enviar contenido malformado.
                    return;
                }
            } else {
                settings.data += (settings.data ? "&" : "") + "busquedaGeneral=" + encodeURIComponent(value);
            }
        } else {
            settings.data = settings.data || {};
            settings.data.busquedaGeneral = value;
        }
    });

    function enhanceExistingListing(moduleInfo) {
        var $view = $("#view_list").first();
        var $filterGrid = $view.find(".maintenance-filter-grid").first();

        if (!$view.length || !$filterGrid.length) return;

        compactSearchFields($filterGrid, moduleInfo, $view);
        $view.addClass("maintenance-page--single-search");
    }

    function enhancePeriodFilters() {
        var $view = $("#view_list").first();
        var $periodApi = window.AlphanapsisUnifiedPeriodFilter;

        if (!$view.length) return;
        if (!$.isFunction($periodApi)) {
            $view.find(".applicant-filters-pending").removeClass("applicant-filters-pending");
            return;
        }

        try {
            $view.find(".maintenance-hero .maintenance-hero__controls > [class*='filter-grid']").each(function () {
                var $filterGrid = $(this);

                if ($filterGrid.find("#ddlAnio").length) {
                    $periodApi($view, $filterGrid, ".maintenance-field", {
                        fieldClass: "maintenance-field"
                    });
                }
            });
        } finally {
            $view.find(".applicant-filters-pending").removeClass("applicant-filters-pending");
        }
    }

    function formatOptions(originalFormatter) {
        return function (value, row, index) {
            var html = originalFormatter.call(this, value, row, index);
            var $holder = $("<div/>").html(html || "");
            var active = row && (
                row.FlagActivo === true || row.FlagActivo === 1 || String(row.FlagActivo).toLowerCase() === "true" ||
                String(row.Estado || value).toLowerCase() === "activo"
            );

            $holder.find("a").each(function () {
                var $action = $(this);
                var href = $action.attr("href") || "";
                var isDelete = /EliminarRegistro/i.test(href);
                var isPassword = /ModalCambiarContrasena/i.test(href) || $action.hasClass("maintenance-row-action--password");
                var isPermissions = /ConfigurarRegistro/i.test(href) || $action.hasClass("maintenance-row-action--configure");
                var label = isDelete ? "Eliminar" : (isPassword ? "Cambiar clave" : (isPermissions ? "Permisos" : (active ? "Desactivar" : "Activar")));
                var modifier = isDelete ? "delete" : (isPassword ? "password" : (isPermissions ? "configure" : (active ? "deactivate" : "activate")));
                var icon = isDelete ? "fa-trash-o" : (isPassword ? "fa-key" : (isPermissions ? "fa-cog" : (active ? "fa-power-off" : "fa-check")));

                $action
                    .removeClass("editable")
                    .addClass("maintenance-row-action maintenance-row-action--" + modifier)
                    .attr({ title: label + " registro", "aria-label": label + " registro" })
                    .empty()
                    .append($("<i/>", { "class": "fa " + icon, "aria-hidden": "true" }))
                    .append($("<span/>").text(label));
            });

            return $("<div/>", { "class": "maintenance-row-actions" }).append($holder.contents()).prop("outerHTML");
        };
    }

    window.maintenanceStandardStatusFormatter = function (value, row) {
        var stateText = String(row && row.Estado != null ? row.Estado : value == null ? "" : value);
        var active = row && (row.FlagActivo === true || row.FlagActivo === 1 || String(row.FlagActivo).toLowerCase() === "true");

        if (!active) {
            active = stateText.toLowerCase() === "activo" || stateText.toLowerCase() === "true";
        }

        return "<span class='maintenance-status maintenance-status--" + (active ? "active" : "inactive") + "'>" +
            (active ? "Activo" : "Inactivo") + "</span>";
    };

    function enhanceListing(moduleInfo) {
        var $view = $("#view_list").first();
        var $legacyHeader = $view.prevAll(".content-header").first();
        var $form = $view.children("form").first();
        var $collapse = $form.find("#collapse_section").first();
        var $table = $form.find("#tblRegistros").first();
        var $add = $view.children("#lnkAgregar").first().detach();
        var $search = $collapse.find("#btnConsultar").first().detach();
        var $alert = $form.find("#alertBox").first().detach();
        var $filterGrid = $("<div/>", { "class": "maintenance-filter-grid" });
        var $actions = $("<div/>", { "class": "maintenance-actions" });
        var $intro = $("<div/>", { "class": "maintenance-hero__intro" });
        var $controls = $("<div/>", {
            "class": "maintenance-hero__controls",
            "aria-label": "Filtros del listado"
        });
        var $hero = $("<section/>", {
            "class": "maintenance-hero",
            "aria-labelledby": "maintenanceStandardTitle"
        });
        var $card = $("<section/>", {
            "class": "maintenance-table-card modern-table-card",
            "aria-labelledby": "maintenanceStandardListTitle"
        });
        var $cardHeader = $("<header/>", { "class": "maintenance-table-card__header" });
        var $cardHeading = $("<div/>");
        var $count = $("<span/>", {
            id: "maintenanceStandardResultCount",
            "class": "donor-result-count",
            "aria-live": "polite"
        }).text("0 registros");
        var fieldCount = 0;

        if (!$view.length || !$form.length || !$collapse.length || !$table.length || $view.hasClass("maintenance-page")) return;

        $collapse.find(".form-group").each(function () {
            var $field = buildField($(this));
            if ($field) {
                $filterGrid.append($field);
                fieldCount += 1;
            }
        });

        decorateButton($search, "search", "fa-search", "Consultar");
        decorateButton($add, "add", "fa-plus", "Agregar")
            .attr("role", "button")
            .on("click.maintenanceStandard", function (event) { event.preventDefault(); });
        $actions.append($search, $add);

        $intro
            .append(
                $("<nav/>", { "class": "maintenance-breadcrumb", "aria-label": "Ruta de navegación" })
                    .append(
                        $("<a/>", { href: homeUrl(), title: "Ir al inicio" })
                            .append($("<i/>", { "class": "fa fa-home", "aria-hidden": "true" }))
                            .append(document.createTextNode(" Inicio"))
                    )
                    .append($("<span/>", { "class": "maintenance-breadcrumb__separator", "aria-hidden": "true" }).text("/"))
                    .append($("<span/>").text("Mantenimiento"))
            )
            .append($("<h1/>", { id: "maintenanceStandardTitle" }).text(moduleInfo.title));

        $controls.append($filterGrid, $actions);
        $hero.append($intro, $controls);

        $table
            .removeClass("table-responsive")
            .find("th[data-field='Estado']")
            .not("[data-formatter='Opciones']")
            .attr("data-formatter", "maintenanceStandardStatusFormatter");
        $table.find("th[data-formatter='Opciones']").attr("data-width", "195");

        $cardHeading
            .append($("<h2/>", { id: "maintenanceStandardListTitle" }).text(moduleInfo.list))
            .append($("<p/>").text("Consulta y administra los registros existentes."));
        $cardHeader.append($cardHeading, $count);
        $card.append($cardHeader, $("<div/>", { "class": "maintenance-table-card__body" }).append($table.detach()));

        $form
            .empty()
            .addClass("maintenance-list-form")
            .append($hero, $alert.addClass("maintenance-alert"), $card);

        $view
            .addClass("maintenance-page maintenance-page--standard maintenance-page--" + moduleInfo.key)
            .toggleClass("maintenance-page--dense", moduleInfo.dense === true || fieldCount > 3);

        compactSearchFields($filterGrid, moduleInfo, $view);
        $view.addClass("maintenance-page--single-search");

        $legacyHeader.remove();

        $table.on("load-success.bs.table", function (event, response) {
            var total = response && typeof response.total !== "undefined" ? response.total : 0;
            $count.text(total + (Number(total) === 1 ? " registro" : " registros"));
        });

        $table.on("load-error.bs.table", function () {
            $count.text("0 registros");
        });
    }

    var selected = currentModule();

    if (selected.data) {
        selected.data.key = selected.key;

        if ($.fn && $.fn.bootstrapTable && $.fn.bootstrapTable.defaults) {
            $.fn.bootstrapTable.defaults.pageList = [10, 25, 50, 100];
        }

        if (typeof window.Opciones === "function") {
            window.Opciones = formatOptions(window.Opciones);
        }

        if (selected.data.existing) {
            enhanceExistingListing(selected.data);
        } else {
            enhanceListing(selected.data);
        }
    }

    enhanceCustomListings();

    // Se ejecuta después de cargar bootstrap-datepicker, que se incluye en el
    // layout inmediatamente después de este archivo.
    $(function () {
        enhancePeriodFilters();
    });
}(window, window.jQuery));
