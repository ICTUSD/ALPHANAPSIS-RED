$(function () {
    //window.onbeforeunload = function (e) {
    //    e = e || window.event;

    //    // For IE and Firefox prior to version 4
    //    if (e) {
    //        e.returnValue = 'Any string';
    //    }

    //    // For Safari
    //    return 'Any string';
    //};
    setTimeout(function () {
        var pgurl = window.location.href.substr(window.location.href.lastIndexOf("/"));
        $("#menu ul li").each(function () {
            if ($(this).find("a").attr("name") == pgurl || $(this).find("a").attr("name") == '') {
                $(this).addClass("active");
            }
        });

        $("#menu li").each(function () {
            if ($(this).find("a").attr("name") == pgurl || $(this).find("a").attr("name") == '') {
                $(this).addClass("active");
            }
        });
    }, 2000);

    $('a').tooltip({
        'selector': '',
        'container': 'body'
    });
    transitionPage();
    datepicker();
    inputRbt();
    href_marker();
    calendario();
    calendario2();
    calendario_pasttime();

    //$.fn.datetimepicker.dates['es'] = {
    //    days: ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo"],
    //    daysShort: ["Dom", "Lun", "Mar", "Mie", "Jue", "Vie", "Sab", "Dom"],
    //    daysMin: ["Do", "Lu", "Ma", "Mi", "Ju", "Vi", "Sa", "Do"],
    //    months: ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"],
    //    monthsShort: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
    //    today: "Hoy"
    //};

    $("[data-mask]").inputmask();

    $(".btn_cancel").click(function () {
        irListado();
    });

    $(".add_elements").click(function () {
        irRegistro();
    });

    $("#btnLimpiar").click(function () {
        $(".panel-group .collapse input").val("");
        //$(".panel-group .collapse select").val("");
        $("table").bootstrapTable('refresh');
        $("#collapse_section").removeClass("in").css("height", "41px");
        $("#collapse_section1").removeClass("in").css("height", "41px");
        $("#collapse_section2").removeClass("in").css("height", "41px");
    })

    $(".close_after_search").click(function () {
        $("#collapse_section").removeClass("in").css("height", "41px");
    })

    $(".close_after_search_tab_1").click(function () {
        $("#collapse_section1").removeClass("in").css("height", "41px");
    })

    $(".close_after_search_tab_2").click(function () {
        $("#collapse_section2").removeClass("in").css("height", "41px");
    })

})
function toDate(dateStr) {
    var parts = dateStr.split("/");
    return new Date(parts[2], parts[1] - 1, parts[0]);
}

function validate_fechaMayorQue(fechaInicial, fechaFinal) {
    valuesStart = fechaInicial.split("/");
    valuesEnd = fechaFinal.split("/");

    // Verificamos que la fecha no sea posterior a la actual
    var dateStart = new Date(valuesStart[2], (valuesStart[1] - 1), valuesStart[0]);
    var dateEnd = new Date(valuesEnd[2], (valuesEnd[1] - 1), valuesEnd[0]);
    if (dateStart >= dateEnd) {
        return 0;
    }
    return 1;
}

var pgurl = window.location.href.substr(window.location.href.lastIndexOf("/") + 1);

function href_marker() {
    $(".sidebar-menu li").removeClass("active");
    $(".sidebar-menu li").each(function () {
        if ($(this).find('a').attr("name") == pgurl || $(this).find('a').attr("name") == '') {
            $(this).addClass("active");
        }
    });
}

function irRegistro() {
    var animationClasses = 'fadeOutRightBig fadeInLeftBig animated';
    $('#view_list').removeClass(animationClasses).addClass('fadeOutRightBig animated').one('webkitAnimationEnd mozAnimationEnd MSAnimationEnd oanimationend animationend', function () {
        $('#view_list').hide();

        $("#view_register").show().removeClass(animationClasses).addClass('fadeInLeftBig animated').one('webkitAnimationEnd mozAnimationEnd MSAnimationEnd oanimationend animationend', function () {
        });
    });
}

function irListado() {
    var animationClasses = 'fadeOutRightBig fadeInLeftBig animated';
    $('#view_register').removeClass(animationClasses).addClass('fadeOutRightBig animated').one('webkitAnimationEnd mozAnimationEnd MSAnimationEnd oanimationend animationend', function () {
        $('#view_register').hide();
        $("#view_list").show().removeClass(animationClasses).one('webkitAnimationEnd mozAnimationEnd MSAnimationEnd oanimationend animationend', function () {
            
          
        });
    });

}

function inputRbt() {
    $('input[type="checkbox"].minimal, input[type="radio"].minimal').iCheck({
        checkboxClass: 'icheckbox_minimal-blue',
        radioClass: 'iradio_minimal-blue'
    });
}

function datepicker() {
    $('.date_picker').datepicker({
        autoclose: true
    });
}


function transitionPage() {
    var $body = $('html, body'),
        $main = $('#main');

    // smoothState no admite BODY como contenedor. En el layout actual #main
    // corresponde al body, por lo que se evita inicializar un plugin inválido.
    if (!$main.length || $main.is('body')) {
        return;
    }

    var options = {
            prefetch: true,
            pageCacheSize: 4,
            onStart: {
                duration: 250,
                render: function (url, $container) {
                    $body.animate({
                        scrollTop: 0
                    });
                    $main.addClass('is-exiting');
                    smoothState.restartCSSAnimations();
                }
            },
            onEnd: {
                duration: 0,
                render: function (url, $container, $content) {
                    $main.removeClass('is-exiting');
                    $main.html($content);
                    $body.css('cursor', 'auto');
                    $body.find('aside a').css('cursor', 'auto');
                }
            }
        },
        smoothState = $main.smoothState(options).data('smoothState');
}

String.Format = function (b) {
    var a = arguments;
    return b.replace(/(\{\{\d\}\}|\{\d\})/g, function (b) {
        if (b.substring(0, 2) == "{{") return b;
        var c = parseInt(b.match(/\d/)[0]);
        return a[c + 1]
    })
};



if ((screen.width >= 1024) && (screen.height >= 768)) {



    colWidths: [75, 90, 90, 90, 100, 90, 100, 100, 100, 50, 103]

};

function calendario() {
    $('.input_date').datepicker({
        setDate: new Date(),
        format: 'dd/mm/yyyy',
        autoclose: true,
        language: 'es',
        weekStart: 1
    });
}

function calendario2() {
    $('.input_date_time').datetimepicker({
        locale: 'es',
        format: "DD/MM/YYYY",
        viewMode: 'days'
    });
}

function calendario_pasttime() {
    $('.input_date_time_past').datetimepicker({
        locale: 'es',
        format: "DD/MM/YYYY",
        viewMode: 'days',
        minDate: new Date()
    });
}

