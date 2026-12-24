(function (window, $) {
    "use strict";

    if (!$) return;

    var modules = {
        centrosalud: {
            singular: "centro de salud",
            plural: "Centros de salud",
            newTitle: "Nuevo centro de salud",
            editTitle: "Editar centro de salud",
            icon: "fa-hospital-o",
            section: "Datos del centro de salud",
            description: "Registra la identificación, ubicación y datos de contacto del establecimiento."
        },
        consultorio: {
            singular: "consultorio",
            plural: "Consultorios",
            newTitle: "Nuevo consultorio",
            editTitle: "Editar consultorio",
            icon: "fa-hospital-o",
            section: "Datos del consultorio",
            description: "Define la información con la que se identificará el consultorio."
        },
        especialidad: {
            singular: "especialidad",
            plural: "Especialidades",
            newTitle: "Nueva especialidad",
            editTitle: "Editar especialidad",
            icon: "fa-stethoscope",
            section: "Datos de la especialidad",
            description: "Registra una especialidad para la clasificación del personal médico."
        },
        estadocivil: {
            singular: "estado civil",
            plural: "Estados civiles",
            newTitle: "Nuevo estado civil",
            editTitle: "Editar estado civil",
            icon: "fa-heart",
            section: "Datos del estado civil",
            description: "Define el nombre utilizado en los registros de personas."
        },
        factor: {
            singular: "factor sanguíneo",
            plural: "Factores sanguíneos",
            newTitle: "Nuevo factor sanguíneo",
            editTitle: "Editar factor sanguíneo",
            icon: "fa-plus-circle",
            section: "Datos del factor sanguíneo",
            description: "Configura un factor para la clasificación de grupos sanguíneos."
        },
        frecuencia: {
            singular: "frecuencia",
            plural: "Frecuencias",
            newTitle: "Nueva frecuencia",
            editTitle: "Editar frecuencia",
            icon: "fa-clock-o",
            section: "Datos de la frecuencia",
            description: "Registra una frecuencia disponible para los procesos del sistema."
        },
        grupo: {
            singular: "grupo sanguíneo",
            plural: "Grupos sanguíneos",
            newTitle: "Nuevo grupo sanguíneo",
            editTitle: "Editar grupo sanguíneo",
            icon: "fa-tint",
            section: "Datos del grupo sanguíneo",
            description: "Configura un grupo para la clasificación de donantes y receptores."
        },
        hemocomponentes: {
            singular: "hemocomponente",
            plural: "Valores de hemocomponentes",
            newTitle: "Nuevo hemocomponente",
            editTitle: "Editar hemocomponente",
            icon: "fa-tint",
            section: "Configuración del hemocomponente",
            description: "Define su identificación, vigencia y características operativas.",
            complex: true
        },
        institucion: {
            singular: "institución",
            plural: "Instituciones",
            newTitle: "Nueva institución",
            editTitle: "Editar institución",
            icon: "fa-building-o",
            section: "Datos de la institución",
            description: "Registra una institución disponible para los procesos institucionales."
        },
        medico: {
            singular: "médico",
            plural: "Médicos",
            newTitle: "Nuevo médico",
            editTitle: "Editar médico",
            icon: "fa-user-md",
            section: "Datos personales y profesionales",
            description: "Completa la identificación, contacto y perfil profesional del médico.",
            complex: true
        },
        procedencia: {
            singular: "procedencia",
            plural: "Procedencias",
            newTitle: "Nueva procedencia",
            editTitle: "Editar procedencia",
            icon: "fa-map-marker",
            section: "Datos de la procedencia",
            description: "Registra una procedencia para identificar el origen correspondiente."
        },
        prueba: {
            singular: "prueba",
            plural: "Pruebas",
            newTitle: "Nueva prueba",
            editTitle: "Editar prueba",
            icon: "fa-flask",
            section: "Datos de la prueba",
            description: "Configura una prueba disponible para los procesos de laboratorio."
        },
        servicios: {
            singular: "servicio",
            plural: "Servicios",
            newTitle: "Nuevo servicio",
            editTitle: "Editar servicio",
            icon: "fa-medkit",
            section: "Datos del servicio",
            description: "Registra un servicio disponible dentro de la institución."
        },
        tipodocumento: {
            singular: "tipo de documento",
            plural: "Tipos de documento",
            newTitle: "Nuevo tipo de documento",
            editTitle: "Editar tipo de documento",
            icon: "fa-file-text-o",
            section: "Datos del tipo de documento",
            description: "Define el nombre y la longitud permitida para el documento."
        },
        tipodonacion: {
            singular: "tipo de donación",
            plural: "Tipos de donación",
            newTitle: "Nuevo tipo de donación",
            editTitle: "Editar tipo de donación",
            icon: "fa-heartbeat",
            section: "Datos del tipo de donación",
            description: "Registra una clasificación disponible para las donaciones."
        },
        tipodonante: {
            singular: "tipo de donante",
            plural: "Tipos de donante",
            newTitle: "Nuevo tipo de donante",
            editTitle: "Editar tipo de donante",
            icon: "fa-users",
            section: "Datos del tipo de donante",
            description: "Registra una clasificación disponible para los donantes."
        },
        tipoeliminacion: {
            singular: "tipo de eliminación",
            plural: "Tipos de eliminación",
            newTitle: "Nuevo tipo de eliminación",
            editTitle: "Editar tipo de eliminación",
            icon: "fa-trash-o",
            section: "Datos del tipo de eliminación",
            description: "Configura un motivo para la eliminación de hemocomponentes."
        },
        tipofiliacion: {
            singular: "tipo de filiación",
            plural: "Tipos de filiación",
            newTitle: "Nuevo tipo de filiación",
            editTitle: "Editar tipo de filiación",
            icon: "fa-link",
            section: "Datos del tipo de filiación",
            description: "Registra una clasificación disponible para la filiación."
        },
        tipoinstruccion: {
            singular: "tipo de instrucción",
            plural: "Tipos de instrucción",
            newTitle: "Nuevo tipo de instrucción",
            editTitle: "Editar tipo de instrucción",
            icon: "fa-graduation-cap",
            section: "Datos del tipo de instrucción",
            description: "Registra un nivel de instrucción disponible para las personas."
        },
        tipopostulante: {
            singular: "tipo de postulante",
            plural: "Tipos de postulante",
            newTitle: "Nuevo tipo de postulante",
            editTitle: "Editar tipo de postulante",
            icon: "fa-user-plus",
            section: "Datos del tipo de postulante",
            description: "Configura una clasificación disponible para los postulantes."
        },
        tiporeposicion: {
            singular: "tipo de reposición",
            plural: "Tipos de reposición",
            newTitle: "Nuevo tipo de reposición",
            editTitle: "Editar tipo de reposición",
            icon: "fa-refresh",
            section: "Datos del tipo de reposición",
            description: "Registra una clasificación disponible para las reposiciones."
        },
        usuario: {
            singular: "usuario",
            plural: "Usuarios",
            newTitle: "Nuevo usuario",
            editTitle: "Editar usuario",
            icon: "fa-user",
            section: "Datos de acceso y perfil",
            description: "Completa la identificación, acceso y perfil operativo del usuario.",
            complex: true,
            permissions: true
        }
    };

    function currentModule() {
        var path = (window.location.pathname || "").replace(/\/+$/, "");
        var key = path.substring(path.lastIndexOf("/") + 1).toLowerCase();
        return { key: key, data: modules[key] };
    }

    function homeUrl() {
        return $(".main-header .logo").attr("href") || "/Mantenimiento/Bienvenido";
    }

    function iconFor(controlId, tagName) {
        var id = String(controlId || "").toLowerCase();

        if (tagName === "select") return "fa-list-alt";
        if (/codigo|correlativo/.test(id)) return "fa-hashtag";
        if (/correo|email/.test(id)) return "fa-envelope-o";
        if (/telefono|celular/.test(id)) return "fa-phone";
        if (/direccion/.test(id)) return "fa-map-marker";
        if (/fecha/.test(id)) return "fa-calendar";
        if (/apellido|nombre/.test(id)) return "fa-user";
        if (/username|userinterface/.test(id)) return "fa-user-circle-o";
        if (/documento/.test(id)) return "fa-id-card-o";
        if (/cargo/.test(id)) return "fa-briefcase";
        if (/especialidad/.test(id)) return "fa-stethoscope";
        if (/sexo/.test(id)) return "fa-venus-mars";
        if (/colegiatura/.test(id)) return "fa-id-badge";
        if (/valor|longitud/.test(id)) return "fa-calculator";
        if (/vigencia/.test(id)) return "fa-clock-o";
        if (/abreviatura/.test(id)) return "fa-font";
        return "fa-pencil";
    }

    function normalizeLabel($label, controlId) {
        var text;
        var required;

        if (!$label.length) return $label;

        text = $.trim($label.text());
        required = text.indexOf("*") >= 0;
        text = $.trim(text.replace(/\(\s*\*\s*\)/g, "").replace(/\*/g, ""));
        $label.empty().text(text + (required ? " " : ""));

        if (required) {
            $label.append($("<span/>", { "class": "cargo-required", "aria-hidden": "true" }).text("*"));
        }

        if (controlId) $label.attr("for", controlId);
        return $label;
    }

    function decorateButton($button, modifier, icon, text) {
        if (!$button.length) return;

        $button
            .removeClass("btn-primary btn-danger btn_float")
            .addClass("btn maintenance-btn maintenance-btn--" + modifier)
            .empty()
            .append($("<i/>", { "class": "fa " + icon, "aria-hidden": "true" }))
            .append(document.createTextNode(" " + text));
    }

    function buildCheckboxField($group) {
        var $checks = $("<div/>", { "class": "maintenance-register-checks" });
        var $field = $("<div/>", {
            "class": "cargo-field maintenance-standard-field maintenance-standard-field--full maintenance-standard-checkbox-field"
        });

        $group.find("input[type='checkbox']").each(function () {
            var $input = $(this).detach();
            var id = $input.attr("id");
            var label = $.trim($group.find("label[for='" + id + "']").first().text()).replace(/\?+$/, "");
            var $option = $("<label/>", { "class": "maintenance-register-check", "for": id });

            $option
                .append($input)
                .append($("<span/>", { "class": "maintenance-register-check__box", "aria-hidden": "true" }))
                .append($("<span/>", { "class": "maintenance-register-check__text" }).text(label));
            $checks.append($option);
        });

        $field
            .append($("<label/>", { "class": "maintenance-register-group-label" }).text("Características operativas"))
            .append($checks);
        return $field;
    }

    function enhanceField($group) {
        var $control = $group.find("input:not([type='hidden']):not([type='checkbox']), select, textarea").first();
        var $hidden = $group.find("input[type='hidden']").detach();
        var $label;
        var $inputGroup;
        var $controlWrap;
        var controlId;
        var isWide;

        if (!$control.length) return null;

        controlId = $control.attr("id") || "";
        $label = $group.find("label[for='" + controlId + "']").first();
        if (!$label.length) $label = $group.find("label").first();
        $label = normalizeLabel($label.detach(), controlId);
        $inputGroup = $control.closest(".input-group");
        isWide = /direccion|correo/i.test(controlId);

        $group
            .removeAttr("style")
            .removeClass("form-group btn_mod")
            .addClass("cargo-field maintenance-standard-field")
            .toggleClass("maintenance-standard-field--wide", isWide)
            .empty();

        if ($label.length) $group.append($label);

        if ($inputGroup.length) {
            $inputGroup = $inputGroup.detach().addClass("maintenance-standard-input-group");
            $control.addClass("form-control");
            $group.append($inputGroup);
        } else {
            $control = $control.detach().addClass("form-control");
            if ($control.is("input[type='text'], textarea")) $control.attr("autocomplete", "off");

            $controlWrap = $("<div/>", { "class": "cargo-input-control maintenance-standard-input" })
                .toggleClass("cargo-input-control--readonly", $control.is("[readonly]"))
                .append($("<i/>", { "class": "fa " + iconFor(controlId, $control.prop("tagName").toLowerCase()), "aria-hidden": "true" }))
                .append($control);
            $group.append($controlWrap);
        }

        if ($hidden.length) $group.append($hidden);
        if (controlId === "txtCodigo") {
            $group.append($("<small/>").text("El sistema genera este código automáticamente."));
        }

        return $group;
    }

    function extractTableFields($group) {
        var $table = $group.find("table").first();
        var fields = [];

        if ($table.find("input[type='checkbox']").length) {
            fields.push(buildCheckboxField($group));
            return fields;
        }

        $table.find("td").each(function () {
            var $cell = $(this);
            var $control = $cell.find("input:not([type='hidden']), select, textarea").first();
            var $field;

            if (!$control.length) return;
            $field = $("<div/>", { "class": "form-group" });
            $field.append($cell.find("label").first().detach());
            $field.append($control.detach());
            fields.push(enhanceField($field));
        });

        return fields;
    }

    function collectFields($scope) {
        var fields = [];
        var $columns = $scope.children("[class*='col-sm-']")
            .not(":has(#alertBoxModal)")
            .not(":has(#btnGuardar)")
            .not(":has(#btnCancelar)");

        $columns.each(function () {
            $(this).children(".form-group").each(function () {
                var $group = $(this).detach();
                var tableFields;
                var field;

                if ($group.find("table").length) {
                    tableFields = extractTableFields($group);
                    $.each(tableFields, function (_, tableField) {
                        if (tableField) fields.push(tableField);
                    });
                    return;
                }

                field = enhanceField($group);
                if (field) fields.push(field);
            });
        });

        return fields;
    }

    function buildHeader(moduleInfo) {
        var $breadcrumb = $("<nav/>", { "class": "cargo-register-breadcrumb", "aria-label": "Ruta de navegación" });
        var $content = $("<div/>", { "class": "cargo-register-hero__content" });
        var $back = $("<button/>", { type: "button", "class": "maintenance-register-back" }).text("Mantenimiento");

        $back.on("click", function () {
            if (typeof window.irListado === "function") window.irListado();
        });

        $breadcrumb
            .append(
                $("<a/>", { href: homeUrl(), title: "Ir al inicio" })
                    .append($("<i/>", { "class": "fa fa-home", "aria-hidden": "true" }))
                    .append(document.createTextNode(" Inicio"))
            )
            .append($("<span/>", { "aria-hidden": "true" }).text("/"))
            .append($back)
            .append($("<span/>", { "aria-hidden": "true" }).text("/"))
            .append($("<span/>").text(moduleInfo.plural));

        $content
            .append($breadcrumb)
            .append($("<h2/>", { id: "maintenanceRegisterTitle" }).text(moduleInfo.newTitle))
            .append($("<p/>", { id: "maintenanceRegisterSubtitle" }).text(moduleInfo.description));

        return $("<header/>", { "class": "cargo-register-hero maintenance-standard-hero" })
            .append($content)
            .append(
                $("<span/>", { "class": "cargo-register-hero__icon", "aria-hidden": "true" })
                    .append($("<i/>", { "class": "fa " + moduleInfo.icon }))
            );
    }

    function buildBody($scope, moduleInfo) {
        var $alert = $scope.find("#alertBoxModal").first().detach();
        var $save = $scope.find("#btnGuardar").first().detach();
        var $cancel = $scope.find("#btnCancelar").first().detach();
        var fields = collectFields($scope);
        var $grid = $("<div/>", { "class": "maintenance-standard-grid" });
        var $section = $("<section/>", {
            "class": "maintenance-standard-fields",
            "aria-label": moduleInfo.section
        });
        var $footer = $("<footer/>", { "class": "cargo-register-footer" });
        var $actions = $("<div/>", { "class": "cargo-register-actions" });
        var $body = $("<div/>", { "class": "cargo-register-body maintenance-standard-body" });
        var usesDenseGrid = moduleInfo.complex === true || fields.length >= 7;

        $.each(fields, function (_, field) { $grid.append(field); });
        $grid
            .toggleClass("maintenance-standard-grid--complex", usesDenseGrid)
            .toggleClass("maintenance-standard-grid--single", fields.length === 1);
        $body.toggleClass("maintenance-standard-body--dense", usesDenseGrid);
        $section.append($grid);
        decorateButton($cancel, "clear", "fa-arrow-left", "Cancelar");
        decorateButton($save, "add", "fa-floppy-o", "Guardar");
        $actions.append($cancel, $save);
        $footer
            .append(
                $("<p/>")
                    .append($("<i/>", { "class": "fa fa-info-circle", "aria-hidden": "true" }))
                    .append(document.createTextNode(" Los campos marcados con "))
                    .append($("<strong/>").text("*"))
                    .append(document.createTextNode(" son obligatorios."))
            )
            .append($actions);

        if ($alert.length) {
            $body.append($alert.addClass("maintenance-alert cargo-register-alert"));
        }

        return $body.append($section, $footer);
    }

    function enhancePermissions($view) {
        var $options = $view.find("#vistaOpciones").first();
        var $save;
        var $cancel;
        var $table;
        var $actions;
        var $card;

        if (!$options.length) return;

        $save = $options.find("#btnGrabarOpciones").first().detach();
        $cancel = $options.find("#btnCancelarOpciones").first().detach();
        $table = $options.find("#tblRegistrosOpcion").first().detach();
        $actions = $("<div/>", { "class": "maintenance-permissions-actions" });
        $card = $("<section/>", { "class": "maintenance-permissions-card" });

        decorateButton($cancel, "clear", "fa-arrow-left", "Cancelar");
        decorateButton($save, "add", "fa-floppy-o", "Guardar permisos");
        $actions.append($cancel, $save);
        $card
            .append(
                $("<header/>", { "class": "maintenance-permissions-heading" })
                    .append(
                        $("<div/>")
                            .append($("<h3/>").text("Permisos y opciones del usuario"))
                            .append($("<p/>").text("Selecciona las opciones del sistema que estarán disponibles para este usuario."))
                    )
                    .append($actions)
            )
            .append($("<div/>", { "class": "maintenance-permissions-table" }).append($table));

        $options.empty().addClass("maintenance-permissions-view").append($card);
    }

    function setMode(moduleInfo, mode) {
        var isEdit = mode === "edit";

        $("#maintenanceRegisterTitle").text(isEdit ? moduleInfo.editTitle : moduleInfo.newTitle);
        $("#maintenanceRegisterSubtitle").text(
            isEdit ? "Actualiza la información del registro seleccionado." : moduleInfo.description
        );
    }

    function enhanceForm(moduleKey, moduleInfo) {
        var $form = $("#frm_registro").first();
        var $view = $form.find("#view_register").first();
        var $registerView;
        var $header;
        var $body;
        var usesInnerView;

        if (!$form.length || !$view.length || $form.hasClass("cargo-register-form") || $view.data("maintenance-register-ready")) return;

        $registerView = $view.find("#vistaRegistro").first();
        usesInnerView = $registerView.length > 0;
        if (!usesInnerView) $registerView = $view;

        $header = buildHeader(moduleInfo);
        $body = buildBody($registerView, moduleInfo);
        $form
            .addClass("maintenance-register-form maintenance-register-form--" + moduleKey)
            .toggleClass("maintenance-register-form--dense", $body.hasClass("maintenance-standard-body--dense"));
        $view
            .data("maintenance-register-ready", true)
            .addClass("cargo-register-card maintenance-register-card maintenance-register-card--" + moduleKey)
            .attr("aria-labelledby", "maintenanceRegisterTitle");

        if (usesInnerView) {
            $registerView.empty().addClass("maintenance-standard-view").append($body);
            $view.prepend($header);
        } else {
            $view.empty().append($header, $body);
        }

        if (moduleInfo.permissions) enhancePermissions($view);

        $(document)
            .on("click.maintenanceRegisterMode", "#lnkAgregar, .add_elements", function () {
                setMode(moduleInfo, "new");
                $view.find("#vistaRegistro").css("display", "block");
                $view.find("#vistaOpciones").css("display", "none");
            })
            .on("click.maintenanceRegisterMode", "#tblRegistros a[href*='IrModificarRegistro'], #tblRegistros .editable-click", function () {
                setMode(moduleInfo, "edit");
            })
            .on("click.maintenanceRegisterMode", "#tblRegistros a[href*='ConfigurarRegistro'], #tblRegistros .maintenance-row-action--configure", function () {
                $("#maintenanceRegisterTitle").text("Permisos de usuario");
                $("#maintenanceRegisterSubtitle").text("Define las opciones del sistema habilitadas para el usuario seleccionado.");
            });
    }

    var selected = currentModule();
    if (!selected.data) return;
    enhanceForm(selected.key, selected.data);
}(window, window.jQuery));
