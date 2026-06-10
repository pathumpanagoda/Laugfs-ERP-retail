const clientsEnum = {
    MITL: "MITL",
    Sothys: "Sothys",
    Nemsui: "Nemsui"
};

$(function () {
    $('.kt-menu__item').find("a").filter(function () {
        if (this.href.replace(/\/+$/, '') === window.location.href.replace(/\/+$/, '')) {
            $(this).parents('li').addClass('kt-menu__item--open');
            $(this).parent('li').addClass('kt-menu__item--active');
        }
    });

    $('.kt-select2').select2({
        width: '100%'
    });

    let arrows = {
        leftArrow: '<i class="la la-angle-left"></i>',
        rightArrow: '<i class="la la-angle-right"></i>'
    }

    $('.js-datepicker').datepicker({
        todayHighlight: true,
        format: 'yyyy-mm-dd',
        autoclose: true,
        orientation: "bottom left",
        templates: arrows
    });

    $(".js-datepicker-years").datepicker({
        format: " yyyy",
        viewMode: "years",
        minViewMode: "years",
        autoclose: true,
        orientation: "bottom left",
        templates: arrows,
        todayHighlight: false,
    })
});

function generateUUID() {
    var d = new Date().getTime();
    if (Date.now) {
        d = Date.now(); //high-precision timer
    }
    var uuid = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = (d + Math.random() * 16) % 16 | 0;
        d = Math.floor(d / 16);
        return (c == 'x' ? r : (r & 0x3 | 0x8)).toString(16);
    });
    return uuid;
}

function getCurrentDate() {
    var date = new Date();

    var day = date.getDate();
    var month = date.getMonth() + 1;
    var year = date.getFullYear();

    if (month < 10) month = "0" + month;
    if (day < 10) day = "0" + day;

    var today = year + "-" + month + "-" + day;

    return today;
}

function getFormattedDate(date) {
    if (!date)
        return;

    date = moment(date);

    return date.format("YYYY-MM-DD");
}

// #region jQuery validations
$.validator.addMethod("phone", function (value, element) {
    // allow any non-whitespace characters as the host part
    return this.optional(element) || /^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$/im.test(value);
}, 'Please enter a valid phone number.');
$.validator.addMethod("customEmail", function (value, element) {
    // allow any non-whitespace characters as the host part
    return this.optional(element) || /^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/.test(value);
        }, 'Please enter a valid email address.');
// #endregion

// #region dxTreeList
function getNodeByLevel(node, level) {
    if (!node.parent) {
        return;
    }

    if (node.parent.level === level || node.parent.level === undefined) {
        return node.parent;
    } else {
        return getNodeByLevel(node.parent, level);
    }
}
// #endregion