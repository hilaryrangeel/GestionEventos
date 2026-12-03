// Confirmación previa en formularios que lo piden (data-confirm="¿Seguro?").
document.addEventListener('submit', function (evento) {
    var formulario = evento.target;
    var mensaje = formulario.getAttribute && formulario.getAttribute('data-confirm');
    if (mensaje && !window.confirm(mensaje)) {
        evento.preventDefault();
    }
});
