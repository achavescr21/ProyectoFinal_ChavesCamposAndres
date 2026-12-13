(() => {
    const formulario = document.getElementById("form-matricula");
    if (!formulario) return;
    const seleccion = new Map();
    const datos = entrada => ({
        id: entrada.value,
        codigo: entrada.dataset.codigo,
        nombre: entrada.dataset.nombre,
        creditos: Number(entrada.dataset.creditos)
    });
    formulario.querySelectorAll('input[name="cursoIds"]').forEach(entrada => {
        if (entrada.type === "hidden" || entrada.checked) {
            seleccion.set(entrada.value, datos(entrada));
        }
    });
    const sincronizar = () => {
        const visibles = new Set();
        formulario.querySelectorAll(".seleccionar-curso").forEach(entrada => {
            visibles.add(entrada.value);
            entrada.checked = seleccion.has(entrada.value);
        });
        const ocultos = document.getElementById("seleccion-oculta");
        ocultos.replaceChildren();
        const lista = document.getElementById("lista-seleccion");
        lista.replaceChildren();
        let creditos = 0;
        seleccion.forEach(curso => {
            creditos += curso.creditos;
            const item = document.createElement("li");
            item.textContent =
                `${curso.codigo} — ${curso.nombre} (${curso.creditos} créditos)`;
            lista.appendChild(item);
            if (!visibles.has(curso.id)) {
                const entrada = document.createElement("input");
                entrada.type = "hidden";
                entrada.name = "cursoIds";
                entrada.value = curso.id;
                ocultos.appendChild(entrada);
            }
        });
        document.getElementById("cantidad-seleccion").textContent =
            seleccion.size;
        document.getElementById("creditos-seleccion").textContent =
            creditos;
        document.getElementById("revisar-matricula").disabled =
            seleccion.size === 0;
    };
    formulario.addEventListener("change", evento => {
        const entrada = evento.target;
        if (!entrada.classList.contains("seleccionar-curso")) return;
        if (entrada.checked) {
            seleccion.set(entrada.value, datos(entrada));
        } else {
            seleccion.delete(entrada.value);
        }
        sincronizar();
    });
    window.seleccionActual = () =>
        Array.from(seleccion.keys()).join(",");
    window.sincronizarSeleccion = sincronizar;
    formulario.addEventListener("submit", sincronizar);
    sincronizar();
})();