(function (window, $) {
    "use strict";

    if (!$) return;

    var modules = {
        listadodonantes: {
            title: "Donantes",
            description: "Consulta y exporta el historial de donaciones registradas.",
            list: "Listado de donantes",
            group: "Reportes"
        },
        listadohemocomponentesvencidos: {
            title: "Hemocomponentes",
            description: "Revisa la vigencia y el estado de los hemocomponentes.",
            list: "Listado de hemocomponentes",
            group: "Reportes"
        },
        listadostockhemocomponentes: {
            title: "Stock de hemocomponentes",
            description: "Consulta existencias, vigencia y disponibilidad por componente.",
            list: "Stock disponible",
            group: "Reportes"
        },
        listadoreceptorsalida: {
            title: "Receptor transfusiones",
            description: "Consulta los hemocomponentes entregados a cada receptor.",
            list: "Transfusiones por receptor",
            group: "Reportes"
        },
        listadoreceptordevolucion: {
            title: "Receptor reposición",
            description: "Consulta las reposiciones asociadas a cada receptor.",
            list: "Reposiciones por receptor",
            group: "Reportes"
        },
        listadopostulantesporreceptor: {
            title: "Donantes por receptor",
            description: "Relaciona donantes, receptores y donaciones registradas.",
            list: "Donantes relacionados",
            group: "Reportes"
        },
        listadohemocomponentestransfundidos: {
            title: "Hemocomponentes transfundidos",
            description: "Consulta el movimiento de los componentes transfundidos.",
            list: "Hemocomponentes transfundidos",
            group: "Reportes"
        },
        listadotrazabilidadtamizaje: {
            title: "Trazabilidad de tamizaje",
            description: "Sigue el recorrido de cada muestra durante el tamizaje.",
            list: "Trazabilidad de muestras",
            group: "Reportes"
        },
        listadotrazabilidadhemocomponentes: {
            title: "Trazabilidad de hemocomponentes",
            description: "Consulta el historial clínico y operativo de cada componente.",
            list: "Trazabilidad integral",
            group: "Reportes",
            extraWide: true
        },
        listadocondicionpostulante: {
            title: "Condición del postulante",
            description: "Analiza la condición y el resultado de los postulantes evaluados.",
            list: "Condición de postulantes",
            group: "Reportes estadísticos"
        },
        listadomuestrasevaluadas: {
            title: "Muestras evaluadas",
            description: "Consulta los resultados de las muestras procesadas.",
            list: "Muestras evaluadas",
            group: "Reportes estadísticos"
        },
        listadoreactividadmuestras: {
            title: "Reactividad de muestras",
            description: "Analiza la reactividad registrada por tipo de prueba.",
            list: "Resultados de reactividad",
            group: "Reportes estadísticos"
        },
        listadounidadesaptas: {
            title: "Unidades aptas",
            description: "Consulta las unidades habilitadas según su evaluación.",
            list: "Unidades aptas",
            group: "Reportes estadísticos"
        },
        listadounidadesdespachadas: {
            title: "Unidades transfundidas",
            description: "Consulta los componentes entregados y transfundidos.",
            list: "Unidades transfundidas",
            group: "Reportes estadísticos"
        },
        listadounidadeseliminadas: {
            title: "Unidades eliminadas",
            description: "Consulta las unidades retiradas y sus motivos de eliminación.",
            list: "Unidades eliminadas",
            group: "Reportes estadísticos"
        },
        estadisticapronahebas: {
            title: "Estadística PRONAHEBAS",
            description: "Genera el consolidado estadístico para el período seleccionado.",
            group: "Reportes estadísticos",
            exportOnly: true
        }
    };

    function selectedModule() {
        var path = (window.location.pathname || "").replace(/\/+$/, "");
        var parts = path.split("/");
        var controller = String(parts[parts.length - 2] || "").toLowerCase();
        var key = String(parts[parts.length - 1] || "").toLowerCase();

        if (controller !== "reportes") return null;
        return modules[key] ? { key: key, data: modules[key] } : null;
    }

    function homeUrl() {
        var href = $(".main-header .logo").attr("href");
        return href || "/Mantenimiento/Bienvenido";
    }

    function escapeHtml(value) {
        return $("<div/>").text(value == null ? "" : String(value)).html();
    }

    function normalizeValue(value) {
        var normalized = String(value == null ? "" : value).toLowerCase();

        if (normalized.normalize) {
            normalized = normalized.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
        }

        return $.trim(normalized);
    }

    window.reportStandardStatusFormatter = function (value) {
        var text = $.trim(String(value == null ? "" : value));
        var normalized = normalizeValue(text);
        var tone = "neutral";

        if (!text || text === "-") return text || "-";

        if (/^(apto|activo|vigente|aceptado|negativo|no reactivo|compatible|conforme|si)$/.test(normalized)) {
            tone = "success";
        } else if (/pendiente|temporal|proceso|observado|por vencer/.test(normalized)) {
            tone = "warning";
        } else if (/no apto|inactivo|vencido|reactivo|eliminado|rechazado|positivo|incompatible|definitivo/.test(normalized)) {
            tone = "danger";
        } else if (/transfundido|entregado|repuesto|almacenado|procesado/.test(normalized)) {
            tone = "info";
        }

        return "<span class='report-status report-status--" + tone + "'>" + escapeHtml(text) + "</span>";
    };

    function buttonType($button) {
        var id = String($button.attr("id") || "").toLowerCase();
        var text = normalizeValue($button.text());

        if (id.indexOf("consultar") >= 0 || text.indexOf("consultar") >= 0) return "search";
        if (id.indexOf("limpiar") >= 0 || text.indexOf("limpiar") >= 0) return "clear";
        if (id.indexOf("descarga") >= 0 || text.indexOf("exportar") >= 0) return "export";
        return "secondary";
    }

    function buttonLabel($button, type) {
        var id = String($button.attr("id") || "").toLowerCase();
        var original = $.trim($button.text());

        if (type === "search") return "Consultar";
        if (type === "clear") return "Limpiar";
        if (id.indexOf("res") >= 0) return "Exportar resumen";
        if (type === "export") return original && original.toLowerCase() !== "exportar lista" ? original : "Exportar";
        return original || "Acción";
    }

    function decorateButton($button) {
        var type = buttonType($button);
        var label = buttonLabel($button, type);
        var icon = type === "search" ? "fa-search" :
            type === "clear" ? "fa-eraser" :
                type === "export" ? "fa-file-excel-o" : "fa-arrow-right";

        return $button
            .removeClass("btn btn-primary btn-danger close_after_search")
            .addClass("maintenance-btn maintenance-btn--" + type + " report-action")
            .attr({ title: label, "aria-label": label })
            .empty()
            .append($("<i/>", { "class": "fa " + icon, "aria-hidden": "true" }))
            .append(document.createTextNode(" " + label));
    }

    function buildField($group) {
        var $control = $group.find(".form-control").first();
        var $label = $group.find("label").first();
        var $hidden = $group.find("input[type='hidden']");
        var $field;
        var controlId;

        if (!$control.length) return null;

        controlId = $control.attr("id");
        $control = $control.detach();
        $label = $label.detach();
        $hidden = $hidden.detach();
        $field = $("<div/>", { "class": "maintenance-field report-field" });

        if ($label.length) {
            if (controlId) $label.attr("for", controlId);
            $label.text($.trim($label.text()));
            $field.append($label);
        }

        $control.attr("autocomplete", "off");
        $field.append($control, $hidden);
        return $field;
    }

    function optionValue($select, value) {
        var expected = String(value == null ? "" : value);
        var $option = $select.find("option").filter(function () {
            return String($(this).val()) === expected;
        }).first();

        return $option.length ? $option.val() : null;
    }

    function emptyOptionValue($select) {
        var empty = optionValue($select, "");
        if (empty !== null) return empty;

        // Los reportes heredados usan 0 como equivalente a "todos los dÃ­as".
        return optionValue($select, "0");
    }

    function setSelectValue($select, value, done, attempt) {
        var target = value == null || value === "" ? emptyOptionValue($select) : optionValue($select, value);
        var retries = attempt || 0;

        if (!$select.length) {
            if (done) done();
            return;
        }

        if (target === null && retries < 18) {
            window.setTimeout(function () {
                setSelectValue($select, value, done, retries + 1);
            }, 80);
            return;
        }

        if (target !== null && String($select.val()) !== String(target)) {
            $select.val(target).trigger("change");
        }

        if (done) done();
    }

    function parsePeriod(value, withDay, hasMonth) {
        var text = $.trim(String(value || ""));
        var match;
        var year;
        var month;
        var day;

        if (!text) return { empty: true };

        if (withDay && hasMonth) {
            match = /^(\d{1,2})[\/.-](\d{1,2})[\/.-](\d{4})$/.exec(text);
            if (match) {
                day = parseInt(match[1], 10);
                month = parseInt(match[2], 10);
                year = parseInt(match[3], 10);
                if (month >= 1 && month <= 12 && day >= 1 && day <= new Date(year, month, 0).getDate()) {
                    return { year: year, month: month, day: day };
                }
            }
        }

        if (hasMonth) {
            match = /^(\d{1,2})[\/.-](\d{4})$/.exec(text);
            if (match) {
                month = parseInt(match[1], 10);
                year = parseInt(match[2], 10);
                if (month >= 1 && month <= 12) return { year: year, month: month };
            }
        }

        match = /^(\d{4})$/.exec(text);
        if (match) return { year: parseInt(match[1], 10) };

        return null;
    }

    function periodText(year, month, day, withDay) {
        if (!year) return "";
        if (!month) return String(year);

        var prefix = ("0" + month).slice(-2) + "/" + year;
        return withDay && day ? ("0" + day).slice(-2) + "/" + prefix : prefix;
    }

    function refreshReport($scope) {
        window.setTimeout(function () {
            $scope.find("#btnConsultar, #btnActualizarPronahebas").first().trigger("click");
        }, 90);
    }

    function addClearButton($input, $scope) {
        var $wrapper;
        var $clear;

        if (!$input.length || $input.attr("type") === "hidden") return;

        $wrapper = $input.closest(".report-input-clear-wrap");
        if (!$wrapper.length) {
            $input.wrap($("<span/>", { "class": "report-input-clear-wrap" }));
            $wrapper = $input.parent();
        }
        if ($wrapper.find(".report-input-clear").length) return;
        $clear = $("<button/>", {
            type: "button",
            "class": "report-input-clear",
            title: "Borrar filtro",
            "aria-label": "Borrar filtro"
        }).append($("<i/>", { "class": "fa fa-times", "aria-hidden": "true" }));

        function toggle() {
            $clear.toggleClass("is-visible", $.trim($input.val() || "").length > 0);
        }

        $input.on("input.reportClear change.reportClear", toggle);
        $clear.on("click", function () {
            var clearHandler = $input.data("reportClearHandler");

            $input.val("").trigger("input").focus();
            $input.closest(".report-field, .pronahebas-filter").find("input[type='hidden']").val("");

            if ($.isFunction(clearHandler)) clearHandler();
            else $input.trigger("change");
            refreshReport($scope);
        });

        $wrapper.append($clear);
        toggle();
    }

    function addClearButtons($scope) {
        $scope.find("input.form-control").each(function () {
            var $input = $(this);
            if ($input.attr("type") !== "hidden" && !$input.closest(".report-search-source-field").length) {
                addClearButton($input, $scope);
            }
        });
    }

    function compactReportSearchFields($filterGrid, $scope) {
        var $sourceControls = $filterGrid.find("input[type='text']:not(#reportPeriodFilter):not([readonly]):not(:disabled)");
        var $sourceFields = $sourceControls.closest(".report-field");
        var labels = [];
        var $generalField;
        var $generalInput;
        var $clearButton;

        if ($sourceControls.length < 2 || $filterGrid.find("#reportBusquedaGeneral").length) return;

        $sourceFields.find("label").each(function () {
            var label = $.trim($(this).text()).replace(/\s+/g, " ");
            if (label && $.inArray(label.toLowerCase(), labels) === -1) labels.push(label.toLowerCase());
        });

        $generalField = $("<div/>", { "class": "maintenance-field report-field report-general-search-field" })
            .append($("<label/>", { "for": "reportBusquedaGeneral" }).text("B\u00fasqueda general"));
        $generalInput = $("<input/>", {
            id: "reportBusquedaGeneral",
            type: "search",
            "class": "form-control",
            maxlength: 100,
            placeholder: labels.length ? "Busca por " + labels.join(", ") : "Busca por cualquier dato",
            "aria-label": "B\u00fasqueda general"
        }).attr("autocomplete", "off");
        $clearButton = $("<button/>", {
            type: "button",
            "class": "report-input-clear",
            title: "Borrar b\u00fasqueda",
            "aria-label": "Borrar b\u00fasqueda"
        }).append($("<i/>", { "class": "fa fa-times", "aria-hidden": "true" }));

        $generalField.append(
            $("<span/>", { "class": "maintenance-general-search__icon", "aria-hidden": "true" })
                .append($("<i/>", { "class": "fa fa-search" })),
            $("<span/>", { "class": "report-input-clear-wrap" }).append($generalInput, $clearButton)
        );

        function synchronizeSearch() {
            var value = $.trim($generalInput.val() || "");
            // Los reportes envían el criterio una sola vez como busquedaGeneral;
            // dejar los controles originales vacíos evita que un texto general
            // termine convertido accidentalmente en NroLote o en un ID.
            $sourceControls.val("");
            $sourceFields.find("input[type='hidden']").val("");
            $clearButton.toggleClass("is-visible", value.length > 0);
        }

        $filterGrid.attr("data-general-search-server", "true");
        $sourceFields.addClass("report-search-source-field");
        $sourceControls.attr({ tabindex: "-1", "aria-hidden": "true" });
        $filterGrid.prepend($generalField);

        $generalInput.on("input.reportGeneralSearch change.reportGeneralSearch", synchronizeSearch);
        $generalInput.on("keydown.reportGeneralSearch", function (event) {
            if (event.which === 13) {
                event.preventDefault();
                synchronizeSearch();
                $scope.find("#btnConsultar").trigger("click");
            }
        });
        $scope.find("#btnConsultar").on("click.reportGeneralSearch", synchronizeSearch);
        $clearButton.on("click.reportGeneralSearch", function () {
            $generalInput.val("");
            synchronizeSearch();
            $generalInput.focus();
            $scope.find("#btnConsultar").trigger("click");
        });

        $scope.addClass("report-page--single-search");
    }

    $(document).off("ajaxSend.reportGeneralSearch").on("ajaxSend.reportGeneralSearch", function (event, jqXHR, settings) {
        var $generalInput = $("#reportBusquedaGeneral").first();
        var $filterGrid = $generalInput.closest(".report-filter-grid");
        var value;

        if (!$generalInput.length || !$filterGrid.length || $filterGrid.attr("data-general-search-server") !== "true") return;
        if (!settings || !settings.url || !/Listar/i.test(settings.url)) return;

        value = $.trim($generalInput.val() || "");
        if (!value) return;

        if (typeof settings.data === "string") {
            // Las grillas Bootstrap Table usan application/json. Se actualiza
            // el objeto serializado sin corromper el cuerpo de la solicitud.
            if ((settings.contentType || "").toLowerCase().indexOf("application/json") !== -1) {
                try {
                    var parametros = JSON.parse(settings.data || "{}");
                    parametros.busquedaGeneral = value;
                    settings.data = JSON.stringify(parametros);
                } catch (error) {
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

    function setupPeriodFilter($scope, $target, sourceClass, options) {
        var $year = $scope.find("#ddlAnio").first();
        var $month = $scope.find("#pddlMes").first();
        var $day = $scope.find("#pddlDias").first();
        var hasMonth = $month.length > 0;
        var withDay = $day.length > 0;
        var fieldClass = options && options.fieldClass ? options.fieldClass : "maintenance-field report-field";
        var autoApply = !!(options && options.autoApply);
        var $sources;
        var $field;
        var $input;
        var $periodPicker;
        var $periodTrigger;
        var $firstSelectField;
        var $firstTrailingElement;
        var syncing = false;
        var pickerSelection = null;
        var suppressPickerInputChange = false;

        if (!$year.length || (!hasMonth && withDay) || $target.find(".report-period-field").length) return;

        $sources = $year.closest(sourceClass);
        if (hasMonth) $sources = $sources.add($month.closest(sourceClass));
        if (withDay) $sources = $sources.add($day.closest(sourceClass));

        $sources.addClass("report-period-source");
        $target.addClass("has-unified-period");
        $field = $("<div/>", { "class": fieldClass + " report-period-field" })
            .append($("<label/>", { "for": "reportPeriodFilter" }).text("Per\u00edodo"));
        $input = $("<input/>", {
            id: "reportPeriodFilter",
            type: "text",
            "class": "form-control",
            placeholder: !hasMonth ? "aaaa" : (withDay ? "aaaa, mm/aaaa o dd/mm/aaaa" : "aaaa o mm/aaaa")
        }).attr("autocomplete", "off");
        $periodTrigger = $("<button/>", {
            type: "button",
            "class": "report-period-trigger",
            title: "Abrir calendario",
            "aria-label": "Abrir calendario"
        }).append($("<i/>", { "class": "fa fa-calendar", "aria-hidden": "true" }));
        $periodPicker = $("<span/>", { "class": "report-input-clear-wrap report-period-picker" })
            .append($input, $periodTrigger);
        var $periodClear = $("<button/>", {
            type: "button",
            "class": "report-input-clear",
            title: "Borrar período",
            "aria-label": "Borrar período"
        }).append($("<i/>", { "class": "fa fa-times", "aria-hidden": "true" }));
        $periodPicker.append($periodClear);

        $field
            .append($periodPicker);

        // Conserva un orden natural: bÃºsquedas de texto, perÃ­odo y luego listas.
        // En PRONAHEBAS el bloque de acciones se conserva al extremo derecho.
        $firstSelectField = $target.children(sourceClass).not(".report-period-source").filter(function () {
            return $(this).find("select").length > 0;
        }).first();
        $firstTrailingElement = $target.children().not(sourceClass).first();
        if ($firstSelectField.length) $field.insertBefore($firstSelectField);
        else if ($firstTrailingElement.length) $field.insertBefore($firstTrailingElement);
        else $target.append($field);

        function currentPeriod() {
            return {
                year: $year.val(),
                month: hasMonth ? $month.val() : null,
                day: withDay ? $day.val() : null
            };
        }

        function updateInput() {
            var values = currentPeriod();
            var value = periodText(values.year, values.month, values.day, withDay);

            if (syncing) return;
            if ($input.val() !== value) $input.val(value).trigger("input");
        }

        function completePeriodApplication(refreshAfterApply) {
            syncing = false;
            window.setTimeout(function () {
                updateInput();
                if (autoApply && refreshAfterApply) refreshReport($scope);
            }, 100);
        }

        function applyPeriod(parts, refreshAfterApply) {
            syncing = true;

            if (parts.empty) {
                $year.val("").trigger("change");
                if (hasMonth) $month.val("").trigger("change");
                if (withDay) $day.val("").trigger("change");
                completePeriodApplication(false);
                return;
            }

            setSelectValue($year, parts.empty ? null : parts.year, function () {
                var applyMonth = function () {
                    if (withDay) {
                        setSelectValue($day, parts.empty ? null : parts.day, function () {
                            completePeriodApplication(refreshAfterApply);
                        });
                    } else {
                        completePeriodApplication(refreshAfterApply);
                    }
                };

                if (hasMonth) setSelectValue($month, parts.empty ? null : parts.month, applyMonth);
                else applyMonth();
            });
        }

        function pickerViewParts() {
            var picker = $input.data("datepicker");
            var date = picker && picker.viewDate instanceof Date ? picker.viewDate : new Date();

            return {
                year: date.getUTCFullYear(),
                month: date.getUTCMonth() + 1,
                day: date.getUTCDate()
            };
        }

        function selectionForPickerView() {
            var picker = $input.data("datepicker");
            var parts = pickerViewParts();

            if (picker && picker.viewMode >= 2) {
                return { year: parts.year, month: null, day: null };
            }
            if (hasMonth && picker && picker.viewMode === 1) {
                return { year: parts.year, month: parts.month, day: null };
            }
            return pickerSelection || { year: parts.year, month: null, day: null };
        }

        function selectedPeriodParts() {
            var values = currentPeriod();
            var year = parseInt(values.year, 10);
            var month = hasMonth ? parseInt(values.month, 10) : null;
            var day = parseInt(values.day, 10);

            if (!year) return null;
            return {
                year: year,
                month: month || null,
                day: withDay && hasMonth && month && day ? day : null
            };
        }

        function pickerSelectionText(parts) {
            if (!parts || !parts.year) return "Selecciona un período";
            if (parts.day) return "Fecha: " + periodText(parts.year, parts.month, parts.day, true);
            if (parts.month) return "Año y mes: " + periodText(parts.year, parts.month, null, false);
            return "Solo año: " + parts.year;
        }

        function updatePickerConfirmation() {
            var picker = $input.data("datepicker");
            var $popup;
            var $confirmation;
            var isValid = !!(pickerSelection && pickerSelection.year);

            if (!picker || !picker.picker || !picker.picker.length) return;

            $popup = picker.picker;
            if (autoApply) {
                $popup.children(".report-period-confirm").remove();
                return;
            }
            $confirmation = $popup.children(".report-period-confirm");
            if (!$confirmation.length) {
                $confirmation = $("<footer/>", {
                    "class": "report-period-confirm",
                    "aria-label": "Confirmar período"
                })
                    .append($("<span/>", { "class": "report-period-confirm__summary" }))
                    .append(
                        $("<button/>", {
                            type: "button",
                            "class": "report-period-confirm__button",
                            title: "Aplicar período seleccionado",
                            "aria-label": "Aplicar período seleccionado"
                        }).append($("<i/>", { "class": "fa fa-check", "aria-hidden": "true" }))
                    );

                $confirmation.on("click.reportPeriod", ".report-period-confirm__button", function (event) {
                    event.preventDefault();
                    if (!pickerSelection || !pickerSelection.year) return;
                    $input.datepicker("hide");
                    applyPeriod(pickerSelection);
                });
                $popup.append($confirmation);
            }

            $confirmation.find(".report-period-confirm__summary").text(pickerSelectionText(pickerSelection));
            $confirmation.find(".report-period-confirm__button")
                .prop("disabled", !isValid)
                .attr("title", isValid ? "Aplicar: " + pickerSelectionText(pickerSelection) : "Selecciona un período primero")
                .attr("aria-label", isValid ? "Aplicar: " + pickerSelectionText(pickerSelection) : "Selecciona un período primero");
        }

        function acceptTypedPeriod() {
            var parts = parsePeriod($input.val(), withDay, hasMonth);
            if (!parts) {
                $input.addClass("has-period-error");
                return;
            }

            $input.removeClass("has-period-error");
            applyPeriod(parts, true);
        }

        $input.data("reportClearHandler", function () { applyPeriod({ empty: true }); });
        $periodClear.on("click.reportPeriod", function () {
            applyPeriod({ empty: true });
            $input.val("").removeClass("has-period-error").focus();
            refreshReport($scope);
        });
        $input.on("input.reportPeriodClear", function () {
            $periodClear.toggleClass("is-visible", $.trim($input.val() || "").length > 0);
        });
        $input.on("change.reportPeriod", function () {
            if (suppressPickerInputChange) {
                suppressPickerInputChange = false;
                return;
            }
            acceptTypedPeriod();
        }).on("blur.reportPeriod", acceptTypedPeriod);
        $periodTrigger.on("click", function () {
            if ($.fn && $.fn.datepicker) $input.datepicker("show");
        });
        $year.add($month).add($day).on("change.reportPeriod", function () {
            window.setTimeout(updateInput, 130);
        });

        $(function () {
            var pickerOptions;

            if ($.fn && $.fn.datepicker) {
                pickerOptions = {
                    language: "es",
                    autoclose: false,
                    todayHighlight: true,
                    clearBtn: false,
                    container: "body",
                    // Esta versiÃ³n heredada invierte los nombres de orientaciÃ³n:
                    // "top" posiciona el popup debajo del campo.
                    orientation: "top auto",
                    format: "dd/mm/yyyy",
                    startView: !hasMonth ? 2 : (withDay ? 0 : 1),
                    minViewMode: !hasMonth ? 2 : (withDay ? 0 : 1)
                };
                $input.datepicker(pickerOptions)
                    .on("show.reportPeriod", function () {
                        var picker = $input.data("datepicker");
                        var selected = selectedPeriodParts();

                        if (picker && selected) {
                            picker.viewDate = new Date(Date.UTC(selected.year, (selected.month || 1) - 1, selected.day || 1));
                            picker.fill();
                        }

                        pickerSelection = selected || (function () {
                            var visiblePeriod = pickerViewParts();
                            return { year: visiblePeriod.year, month: null, day: null };
                        }());
                        if (picker && picker.picker) {
                            picker.picker.off("click.reportPeriodView").on("click.reportPeriodView", ".datepicker-switch", function () {
                                window.setTimeout(function () {
                                    pickerSelection = selectionForPickerView();
                                    updatePickerConfirmation();
                                }, 0);
                            });
                            if (autoApply) {
                                picker.picker.off("click.reportPeriodAutoApply").on("click.reportPeriodAutoApply", "span.month, span.year", function () {
                                    var $option = $(this);
                                    var isYear = $option.hasClass("year");
                                    var selectedYear = parseInt($option.text(), 10);
                                    // bootstrap-datepicker 1.6 no coloca data-month en cada celda.
                                    // El índice visual es la única fuente estable del mes elegido.
                                    var selectedMonth = $option.parent().find("span.month").index($option);

                                    if ($option.hasClass("disabled")) return;
                                    window.setTimeout(function () {
                                        var parts = pickerViewParts();
                                        if (isYear && !isNaN(selectedYear)) {
                                            parts.year = selectedYear;
                                            parts.month = null;
                                        } else if (!isYear && selectedMonth >= 0) {
                                            parts.month = selectedMonth + 1;
                                        }
                                        parts.day = null;
                                        pickerSelection = parts;
                                        $input.datepicker("hide");
                                        applyPeriod(parts, true);
                                    }, 0);
                                });
                            }
                        }
                        window.setTimeout(updatePickerConfirmation, 0);
                    })
                    .on("changeYear.reportPeriod", function () {
                        var parts = pickerViewParts();
                        pickerSelection = { year: parts.year, month: null, day: null };
                        window.setTimeout(updatePickerConfirmation, 0);
                    })
                    .on("changeMonth.reportPeriod", function () {
                        var parts = pickerViewParts();
                        pickerSelection = { year: parts.year, month: parts.month, day: null };
                        window.setTimeout(updatePickerConfirmation, 0);
                    })
                    .on("changeDate.reportPeriod", function (event) {
                        var date = event.date;
                        if (!date) return;
                        $input.removeClass("has-period-error");
                        pickerSelection = {
                            year: date.getFullYear(),
                            month: hasMonth ? date.getMonth() + 1 : null,
                            day: withDay && hasMonth ? date.getDate() : null
                        };
                        suppressPickerInputChange = true;
                        updatePickerConfirmation();
                    });
            }

            updateInput();
            $periodClear.toggleClass("is-visible", $.trim($input.val() || "").length > 0);
            window.setTimeout(updateInput, 300);
            window.setTimeout(updateInput, 900);
        });
    }

    // API compartida para los listados operativos que necesitan el mismo
    // selector compacto de año, mes y día que usan los reportes.
    window.AlphanapsisUnifiedPeriodFilter = function ($scope, $target, sourceClass, options) {
        setupPeriodFilter($scope, $target, sourceClass, options || {});
    };

    function decorateStatusColumns($table) {
        $table.find("th").each(function () {
            var $header = $(this);
            var label = normalizeValue($header.text()).replace(/\s+/g, " ");
            var isStatus = /^(estado|estado\?|condicion|reactividad|vigente\?|resultado.*)$/.test(label);

            if (isStatus && !$header.attr("data-formatter")) {
                $header.attr("data-formatter", "reportStandardStatusFormatter");
            }
        });
    }

    function buildBreadcrumb(moduleInfo) {
        return $("<nav/>", { "class": "maintenance-breadcrumb", "aria-label": "Ruta de navegación" })
            .append(
                $("<a/>", { href: homeUrl(), title: "Ir al inicio" })
                    .append($("<i/>", { "class": "fa fa-home", "aria-hidden": "true" }))
                    .append(document.createTextNode(" Inicio"))
            )
            .append($("<span/>", { "class": "maintenance-breadcrumb__separator", "aria-hidden": "true" }).text("/"))
            .append($("<span/>").text(moduleInfo.group));
    }

    function buildExportPanel(moduleInfo) {
        return $("<section/>", { "class": "report-export-card", "aria-label": "Generación del reporte" })
            .append(
                $("<span/>", { "class": "report-export-card__icon", "aria-hidden": "true" })
                    .append($("<i/>", { "class": "fa fa-file-excel-o" }))
            )
            .append(
                $("<div/>")
                    .append($("<h2/>").text("Reporte listo para generar"))
                    .append($("<p/>").text("Selecciona el año, mes y día; luego usa Exportar para descargar el consolidado " + moduleInfo.title + "."))
            );
    }

    function totalFromResponse(response) {
        if (response && typeof response.total !== "undefined") return Number(response.total) || 0;
        if ($.isArray(response)) return response.length;
        if (response && $.isArray(response.rows)) return response.rows.length;
        return 0;
    }

    function enhanceReport(moduleKey, moduleInfo) {
        var $view = $("#view_list").first();
        var $legacyHeader = $view.prevAll(".content-header").first();
        var $form = $view.children("form").first();
        var $collapse = $form.find("#collapse_section").first();
        var $table = $form.find("#tblRegistros").first();
        var $buttons = $collapse.find("button[id], a[id]").detach();
        var $filterGrid = $("<div/>", { "class": "maintenance-filter-grid report-filter-grid" });
        var $actions = $("<div/>", { "class": "maintenance-actions report-actions" });
        var $intro = $("<div/>", { "class": "maintenance-hero__intro" });
        var $controls = $("<div/>", { "class": "maintenance-hero__controls", "aria-label": "Filtros del reporte" });
        var $hero = $("<section/>", { "class": "maintenance-hero report-hero", "aria-labelledby": "reportStandardTitle" });
        var $card;
        var $count;
        var fieldCount = 0;
        var columnCount = 0;

        if (!$view.length || !$form.length || !$collapse.length || $view.hasClass("report-page")) return;

        $collapse.find(".form-group").each(function () {
            var $field = buildField($(this));

            if ($field) {
                $filterGrid.append($field);
                fieldCount += 1;
            }
        });

        // Cada filtro de texto se limpia de forma puntual desde su propia X; ya no
        // se muestra un botÃ³n global que borre criterios que el usuario desea conservar.
        $buttons.filter(function () {
            return buttonType($(this)) === "clear";
        }).remove();

        ["search", "export", "secondary"].forEach(function (type) {
            $buttons.each(function () {
                var $button = $(this);
                if (buttonType($button) === type) $actions.append(decorateButton($button));
            });
        });

        $intro
            .append(buildBreadcrumb(moduleInfo))
            .append($("<h1/>", { id: "reportStandardTitle" }).text(moduleInfo.title))
            .append($("<p/>").text(moduleInfo.description));
        $controls.append($filterGrid, $actions);
        $hero.append($intro, $controls);

        $form.empty().addClass("maintenance-list-form report-list-form").append($hero);
        setupPeriodFilter($form, $filterGrid, ".report-field");
        compactReportSearchFields($filterGrid, $form);
        addClearButtons($form);

        if ($table.length) {
            columnCount = $table.find("thead th").length;
            decorateStatusColumns($table);
            $table
                .removeClass("table-responsive")
                .addClass("report-table")
                .css("min-width", Math.min(Math.max(columnCount * 116, 760), moduleInfo.extraWide ? 2900 : 2100) + "px");

            $count = $("<span/>", {
                id: "reportStandardResultCount",
                "class": "donor-result-count",
                "aria-live": "polite"
            }).text("0 registros");

            $card = $("<section/>", {
                "class": "maintenance-table-card modern-table-card report-table-card",
                "aria-labelledby": "reportStandardListTitle"
            })
                .append(
                    $("<header/>", { "class": "maintenance-table-card__header" })
                        .append(
                            $("<div/>")
                                .append($("<h2/>", { id: "reportStandardListTitle" }).text(moduleInfo.list))
                                .append($("<p/>").text("Consulta, filtra y exporta la información disponible."))
                        )
                        .append($count)
                )
                .append($("<div/>", { "class": "maintenance-table-card__body report-table-card__body" }).append($table.detach()));

            $form.append($card);

            $table.one("post-header.bs.table.reportStandard", function () {
                if (window.AlphanapsisTableSkeleton) {
                    window.AlphanapsisTableSkeleton.show(this);
                }
            });

            $table.on("load-success.bs.table.reportStandard", function (event, response) {
                var total = totalFromResponse(response);
                $count.text(total + (total === 1 ? " registro" : " registros"));
            });

            $table.on("load-error.bs.table.reportStandard", function () {
                $count.text("0 registros");
            });
        } else if (moduleInfo.exportOnly) {
            $form.append(buildExportPanel(moduleInfo));
        }

        $view
            .addClass("maintenance-page maintenance-page--standard report-page report-page--" + moduleKey)
            .toggleClass("maintenance-page--dense report-page--dense", fieldCount > 3);

        $legacyHeader.remove();
    }

    var selected = selectedModule();

    if (!selected) return;

    if ($.fn && $.fn.bootstrapTable && $.fn.bootstrapTable.defaults) {
        $.fn.bootstrapTable.defaults.pageList = [10, 25, 50, 100];
    }

    if (selected.key === "estadisticapronahebas") {
        $(function () {
            var $dashboard = $("#pronahebasDashboard").first();

            if (!$dashboard.length) return;

            // PRONAHEBAS conserva filtros explÃ­citos para evitar consultas costosas
            // mientras el usuario ajusta aÃ±o, mes y dÃ­a.
            $dashboard.addClass("pronahebas-dashboard--unified-period");

            if ($.isFunction(window.AlphanapsisUnifiedPeriodFilter)) {
                window.AlphanapsisUnifiedPeriodFilter(
                    $dashboard,
                    $dashboard.find(".pronahebas-filters").first(),
                    ".pronahebas-filter",
                    { fieldClass: "pronahebas-filter", autoApply: true }
                );
            }
        });
        return;
    }

    enhanceReport(selected.key, selected.data);
}(window, window.jQuery));
