//Crear toasts alerts
var toastID = 0;
function generarToastAlert(tipo, mensaje) {
    $('body').append('<div style="display: none;" class="alert alert-' + tipo + '" id=toastN' + toastID + '>' + mensaje + "</div>");
    idToast = "toastN" + toastID.toString();
    $("#" + idToast).hide().fadeIn(300);

    toastID++;

    deleteToast(idToast);
}
//Borrar toasts alerts
function deleteToast(idToast) {
    $('.alert').click(function () {
        $(this).fadeOut(300, function () { $(this).remove(); });
    });

    setTimeout(function () {
        $('#' + idToast).fadeOut(300, function () { $(this).remove(); });
    }, 5000);
}

//Crear ventana modal simple
var modalSimpleID = 0;
function generarModalSimple(title, text, size) {
    $('body').append('<div class="modal" id="modalSimpleN' + modalSimpleID + '"> <div class="modal-container" style="width: ' + size + 'px;"> <span class="modal-close fa fa-times-circle"></span> <div class="modal-header"><h2>' + title + '</h2></div> <div class="modal-content"><p>' + text + '</p></div> </div></div>');
    idModalSimple = "modalSimpleN" + modalSimpleID.toString();
    $('body').addClass('blur');

    $(".modal-close").click(function () {
        $('#' + idModalSimple).remove();
        $('body').removeClass('blur');
    });

    modalSimpleID++;
}

//Modal con Boton
function modalBoton(title, text, size, boton, botonID, background, btnSize) {
    $('body').append('<div class="modal '+ botonID +'"> <div class="modal-container" style="width: ' + size + 'px;"> <div class="modal-header"><h2>' + title + '</h2></div> <div class="modal-content"><p>' + text + '</p></div> <div class="modal-footer"><button class="bg-'+ background +' btn-'+ btnSize +'">'+ boton +'</button></div> </div></div>');
    idModalSimple = "modalSimpleN" + modalSimpleID.toString();
    $('body').addClass('blur');
}

//Acordeon
function acordeon() {
    $(".acordeon-header").click(function () {
        var contenido = $(this).next(".acordeon-content");
        contenido.slideToggle(300);
    });
}

//Preloader Simple
function preloaderSimple(id) {
    $('body').addClass("blur");
    $('body').append("<div class='modal'><div id='" + id + "' class='preloader'></div></div>");
}

//Preloader Cuadrados
function preloaderSquares(id) {
    $('body').addClass("blur");
    $('body').append("<div class='modal'><div id='" + id + "' class='preloader-squares'> <div class='load1'></div><div class='load2'></div><div class='load3'></div> </div></div>");
}

//Preloader Barras
function preloaderBars(id) {
    $('body').addClass("blur");
    $('body').append('<div class="modal"><div id="' + id + '" class="preloader-bars"><div class="rect1"></div><div class="rect2"></div><div class="rect3"></div><div class="rect4"></div><div class="rect5"></div></div></div>');
}

//Eliminar Preloader
function preloaderRemove(id) {
    $('#' + id).parent(".modal").remove();
    $('body').removeClass('blur');
}