// Ayudas para subir la foto de un producto desde el panel.
// La foto se achica en el navegador (máximo 1000 px) antes de enviarla, así el sitio carga rápido.
window.safetyPin = {
    // Devuelve una dirección temporal para mostrar la vista previa, o null si no hay foto elegida
    previa: function (idInput) {
        var input = document.getElementById(idInput);
        if (!input || !input.files || !input.files[0]) return null;
        return URL.createObjectURL(input.files[0]);
    },

    limpiar: function (idInput) {
        var input = document.getElementById(idInput);
        if (input) input.value = "";
    },

    // Achica y envía la foto. Devuelve "" si salió bien, o el mensaje del problema.
    subirFoto: async function (idInput, url) {
        try {
            var input = document.getElementById(idInput);
            if (!input || !input.files || !input.files[0]) return "No hay ninguna foto elegida.";

            var archivo = input.files[0];
            var maximo = 1000;

            var imagen;
            try {
                imagen = await createImageBitmap(archivo, { imageOrientation: "from-image" });
            } catch (e) {
                return "No se pudo leer la foto. Probá con una foto JPG o PNG.";
            }

            var escala = Math.min(1, maximo / Math.max(imagen.width, imagen.height));
            var lienzo = document.createElement("canvas");
            lienzo.width = Math.max(1, Math.round(imagen.width * escala));
            lienzo.height = Math.max(1, Math.round(imagen.height * escala));
            var ctx = lienzo.getContext("2d");
            ctx.fillStyle = "#ffffff"; // si la foto tiene fondo transparente, queda blanco
            ctx.fillRect(0, 0, lienzo.width, lienzo.height);
            ctx.drawImage(imagen, 0, 0, lienzo.width, lienzo.height);

            var blob = await new Promise(function (resolver) {
                lienzo.toBlob(resolver, "image/jpeg", 0.85);
            });
            if (!blob) return "No se pudo preparar la foto.";

            var datos = new FormData();
            datos.append("foto", blob, "foto.jpg");

            var respuesta = await fetch(url, { method: "POST", body: datos, credentials: "same-origin" });
            if (!respuesta.ok) {
                if (respuesta.status === 401) return "Se cerró la sesión. Entrá de nuevo.";
                if (respuesta.status >= 500) return "Hubo un problema en el servidor. Probá de nuevo en unos minutos.";
                var texto = await respuesta.text();
                return texto || "No se pudo subir la foto.";
            }

            input.value = "";
            return "";
        } catch (e) {
            return "No se pudo subir la foto. Revisá la conexión e intentá de nuevo.";
        }
    }
};
