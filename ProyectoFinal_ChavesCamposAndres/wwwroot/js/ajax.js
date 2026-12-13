(($) => {
    let peticion;
    const cargar = (direccion, datos = "") => {
        const url = new URL(direccion, window.location.origin);
        new URLSearchParams(datos).forEach((valor, clave) => {
            url.searchParams.set(clave, valor);
        });
        if (window.seleccionActual) {
            url.searchParams.set("seleccion", window.seleccionActual());
        }
        if (peticion) peticion.abort();
        $("#error-ajax").text("");
        $("#resultados").attr("aria-busy", "true");
        peticion = $.ajax({
            url: url.pathname + url.search,
            method: "GET",
            dataType: "html"
        })
            .done(html => {
                $("#resultados").html(html);

                if (window.sincronizarSeleccion) {
                    window.sincronizarSeleccion();
                }
                window.history.replaceState(
                    {},
                    "",
                    url.pathname + url.search
                );
            })
            .fail((respuesta, estado) => {
                if (estado === "abort") return;
                if (respuesta.status === 401) {
                    window.location.href = "/Cuenta/Ingresar";
                    return;
                }
                $("#error-ajax").text(
                    "No pudimos actualizar la lista. Intenta nuevamente."
                );
            })
            .always(() => {
                $("#resultados").attr("aria-busy", "false");
            });
    };
    $(document).on("submit", "form[data-filtro-ajax]", function (evento) {
        evento.preventDefault();
        cargar(this.action, $(this).serialize());
    });
    $(document).on("click", "#resultados a[data-pagina]", function (evento) {
        if (evento.ctrlKey || evento.metaKey || evento.shiftKey) return;
        evento.preventDefault();
        cargar(this.href);
    });
})(jQuery);