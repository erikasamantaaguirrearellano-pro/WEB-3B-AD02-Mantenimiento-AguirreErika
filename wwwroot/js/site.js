// =========================================================
// Interacción visual (JavaScript NO se usa como almacenamiento:
// todos los datos se guardan en SQL Server).
// =========================================================
document.addEventListener("DOMContentLoaded", function () {

    // 1. Cerrar automáticamente los mensajes de éxito después de 5 segundos
    document.querySelectorAll(".alerta-auto").forEach(function (alerta) {
        setTimeout(function () {
            if (window.bootstrap && document.body.contains(alerta)) {
                bootstrap.Alert.getOrCreateInstance(alerta).close();
            }
        }, 5000);
    });

    // 2. Buscador del listado (filtra las filas visibles de la tabla)
    var buscador = document.getElementById("buscar");
    if (buscador) {
        buscador.addEventListener("input", function () {
            var texto = buscador.value.trim().toLowerCase();
            var visibles = 0;

            document.querySelectorAll(".fila-mantenimiento").forEach(function (fila) {
                var coincide = fila.textContent.toLowerCase().indexOf(texto) !== -1;
                fila.classList.toggle("d-none", !coincide);
                if (coincide) visibles++;
            });

            var sinResultados = document.getElementById("filaSinResultados");
            if (sinResultados) {
                sinResultados.classList.toggle("d-none", visibles !== 0);
            }
        });
    }

    // 3. Modal de confirmación de eliminación: carga los datos del registro elegido
    var modalEliminar = document.getElementById("modalEliminar");
    if (modalEliminar) {
        modalEliminar.addEventListener("show.bs.modal", function (evento) {
            var boton = evento.relatedTarget;
            if (!boton) return;

            document.getElementById("idEliminar").value = boton.getAttribute("data-id");
            document.getElementById("detalleEliminar").textContent =
                boton.getAttribute("data-placa") + " · " +
                boton.getAttribute("data-tipo") + " · " +
                boton.getAttribute("data-fecha");
        });
    }

    // 4. Formulario: contador de observaciones y validación rápida del kilometraje
    var formulario = document.getElementById("formMantenimiento");
    if (formulario) {
        var observaciones = document.getElementById("Observaciones");
        var contador = document.getElementById("contadorObs");

        var actualizarContador = function () {
            if (observaciones && contador) {
                contador.textContent = observaciones.value.length;
            }
        };
        if (observaciones) {
            observaciones.addEventListener("input", actualizarContador);
            actualizarContador();
        }

        var kilometraje = document.getElementById("Kilometraje");
        if (kilometraje) {
            kilometraje.addEventListener("input", function () {
                var valor = Number(kilometraje.value);
                if (kilometraje.value !== "" && (isNaN(valor) || valor < 0)) {
                    kilometraje.setCustomValidity("El kilometraje no puede ser negativo.");
                } else {
                    kilometraje.setCustomValidity("");
                }
            });
        }

        // Evita doble envío del formulario
        formulario.addEventListener("submit", function () {
            var botonGuardar = formulario.querySelector("button[type='submit']");
            if (botonGuardar && formulario.checkValidity()) {
                botonGuardar.disabled = true;
                botonGuardar.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span> Guardando...';
            }
        });
    }
});
