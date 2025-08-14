$(document).ready(function () {
    $(".cerrar-menu").click(function () {
        $("#m-lateral").toggleClass("lateral-activo");
        $("#cabecera-info").toggleClass("cabecera-activo");
        $("#contenedor-principal").toggleClass("contenedor-activo");
    });

    $(".items-menu").hover(function () {
        $(".items-menu").toggleClass("scroll-y");
    });
    
    if (!jQuery.browser.webkit) {
        $('.items-menu').jScrollPane();
    }
});