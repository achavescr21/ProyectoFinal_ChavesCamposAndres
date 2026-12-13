$(function () {
    const lienzo = document.getElementById("grafico-matriculas");
    if (!lienzo) return;
    const estado = document.getElementById("estado-grafico");
    $.getJSON(lienzo.dataset.url)
        .done(function (datos) {
            if (datos.length === 0) {
                estado.textContent = "Todavía no hay cursos registrados.";
                return;
            }
            const tabla = document.createElement("table");
            const encabezado = tabla.createTHead().insertRow();
            ["Curso", "Matrículas"].forEach(function (texto) {
                const celda = document.createElement("th");
                celda.textContent = texto;
                encabezado.appendChild(celda);
            });
            const cuerpo = tabla.createTBody();
            datos.forEach(function (dato) {
                const fila = cuerpo.insertRow();
                fila.insertCell().textContent = dato.codigo;
                fila.insertCell().textContent = dato.cantidad;
            });
            document.getElementById("datos-grafico").appendChild(tabla);
            if (typeof Chart === "undefined") {
                estado.textContent =
                    "La información se encuentra en la tabla.";
                return;
            }
            new Chart(lienzo, {
                type: "bar",
                data: {
                    labels: datos.map(x => x.codigo),
                    datasets: [{
                        label: "Matrículas",
                        data: datos.map(x => x.cantidad),
                        backgroundColor: "#7b2432"
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: { precision: 0 }
                        }
                    }
                }
            });
        })
        .fail(function () {
            estado.textContent =
                "No se pudo consultar el resumen. Vuelve a cargar la página.";
        });
});