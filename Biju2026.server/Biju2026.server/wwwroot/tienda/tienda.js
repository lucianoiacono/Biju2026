// Carrito de la tienda. Se guarda en el navegador de cada persona (localStorage);
// los precios y el stock se vuelven a leer del servidor cuando se muestra el carrito
// y al enviar el pedido, así que lo que se guarda acá nunca decide cuánto se cobra.
(function () {
    'use strict';

    var CLAVE = 'safetypin.carrito';
    var MAXIMO_POR_PRODUCTO = 20;
    var enMemoria = null; // por si el navegador no deja usar localStorage

    function leer() {
        if (enMemoria) return enMemoria;
        try {
            var crudo = JSON.parse(localStorage.getItem(CLAVE) || '[]');
            if (!Array.isArray(crudo)) return [];
            return crudo.filter(function (i) {
                return i && Number.isInteger(i.id) && i.id > 0 && Number.isInteger(i.cant) && i.cant > 0;
            });
        } catch (e) {
            return [];
        }
    }

    function guardar(items) {
        try {
            localStorage.setItem(CLAVE, JSON.stringify(items));
            enMemoria = null;
        } catch (e) {
            enMemoria = items;
        }
        actualizarContador();
    }

    function actualizarContador() {
        var total = leer().reduce(function (suma, i) { return suma + i.cant; }, 0);
        var marca = document.getElementById('carrito-cantidad');
        if (!marca) return;
        marca.textContent = String(total);
        marca.hidden = total === 0;
    }

    var temporizadorAviso = null;
    function avisar(texto) {
        var caja = document.getElementById('aviso-flotante');
        if (!caja) return;
        caja.textContent = texto;
        caja.hidden = false;
        clearTimeout(temporizadorAviso);
        temporizadorAviso = setTimeout(function () { caja.hidden = true; }, 2200);
    }

    function agregar(id, stock) {
        var items = leer();
        var existente = items.filter(function (i) { return i.id === id; })[0];
        var limite = Math.min(stock > 0 ? stock : MAXIMO_POR_PRODUCTO, MAXIMO_POR_PRODUCTO);

        if (existente) {
            if (existente.cant >= limite) {
                avisar('Ya tenés el máximo disponible de este producto.');
                return;
            }
            existente.cant += 1;
        } else {
            items.push({ id: id, cant: 1 });
        }

        guardar(items);
        avisar('Agregado al carrito');
    }

    // Botones "Agregar al carrito"
    document.addEventListener('click', function (e) {
        var boton = e.target.closest ? e.target.closest('.js-agregar') : null;
        if (!boton) return;
        var id = parseInt(boton.getAttribute('data-id'), 10);
        var stock = parseInt(boton.getAttribute('data-stock'), 10) || 0;
        if (id > 0) agregar(id, stock);
    });

    // Si entró por el enlace personal de una vendedora (?v=nombre), se acuerda de ella
    var CLAVE_VENDEDORA = 'safetypin.vendedora';
    try {
        var enlace = new URLSearchParams(window.location.search).get('v');
        if (enlace && enlace.trim()) localStorage.setItem(CLAVE_VENDEDORA, enlace.trim().slice(0, 50));
    } catch (e) { /* sin almacenamiento: se usa la primera disponible */ }

    function vendedoraGuardada() {
        try { return localStorage.getItem(CLAVE_VENDEDORA) || ''; } catch (e) { return ''; }
    }

    actualizarContador();

    // ---------- Página del carrito ----------
    var app = document.getElementById('carrito-app');
    if (!app) return;

    var formatoMoneda = new Intl.NumberFormat('es-AR', { style: 'currency', currency: 'ARS' });
    function moneda(n) { return formatoMoneda.format(n); }

    var el = function (id) { return document.getElementById(id); };
    var productos = {}; // id -> datos actuales del servidor

    function mostrar(estado) {
        el('carrito-cargando').hidden = estado !== 'cargando';
        el('carrito-vacio').hidden = estado !== 'vacio';
        el('carrito-contenido').hidden = estado !== 'contenido';
        el('pedido-listo').hidden = estado !== 'listo';
    }

    function crear(etiqueta, clase, texto) {
        var nodo = document.createElement(etiqueta);
        if (clase) nodo.className = clase;
        if (texto !== undefined) nodo.textContent = texto;
        return nodo;
    }

    var vendedoraPorDefecto = '';
    var textoPrincipal = 'Enviar pedido por WhatsApp';

    // Lista de quienes atienden pedidos. Si no hay ninguna cargada, se envía como siempre.
    function cargarVendedoras() {
        fetch('/api/Tienda/vendedoras')
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (lista) {
                if (!lista.length) return;

                var guardada = vendedoraGuardada().toLowerCase();
                var elegida = lista.filter(function (v) { return v.nombre.toLowerCase() === guardada; })[0];
                var botones = el('pedido-vendedoras');
                botones.textContent = '';

                function agregarBoton(texto, vendedora) {
                    var b = crear('button', 'boton boton--claro', texto);
                    b.type = 'button';
                    b.addEventListener('click', function () { enviar(vendedora); });
                    botones.appendChild(b);
                }

                if (elegida) {
                    // Entró por el enlace de una vendedora: el botón principal es con ella
                    vendedoraPorDefecto = elegida.nombre;
                    textoPrincipal = 'Enviar pedido a ' + elegida.nombre;
                    el('pedido-eleccion-titulo').textContent = 'O si preferís, hablá con otra persona:';
                    lista.forEach(function (v) {
                        if (v.nombre !== elegida.nombre) agregarBoton('Pedir con ' + v.nombre, v.nombre);
                    });
                    agregarBoton('Pedir con la primera disponible', '');
                } else {
                    textoPrincipal = 'Enviar pedido (te atiende la primera disponible)';
                    el('pedido-eleccion-titulo').textContent = 'O elegí con quién querés hablar:';
                    lista.forEach(function (v) { agregarBoton('Pedir con ' + v.nombre, v.nombre); });
                }

                el('pedido-enviar').textContent = textoPrincipal;
                el('pedido-eleccion').hidden = false;
            })
            .catch(function () { /* sin la lista se usa la primera disponible */ });
    }

    function cargarCarrito() {
        var items = leer();
        if (items.length === 0) { mostrar('vacio'); return; }

        var ids = items.map(function (i) { return i.id; }).join(',');
        fetch('/api/Tienda/productos?ids=' + encodeURIComponent(ids))
            .then(function (r) { if (!r.ok) throw new Error(); return r.json(); })
            .then(function (lista) {
                productos = {};
                lista.forEach(function (p) { productos[p.id] = p; });

                var novedades = [];
                var depurados = [];

                items.forEach(function (i) {
                    var p = productos[i.id];
                    if (!p || p.stock <= 0) {
                        novedades.push('Un producto que tenías en el carrito ya no está disponible y lo sacamos.');
                        return;
                    }
                    var tope = Math.min(p.stock, MAXIMO_POR_PRODUCTO);
                    if (i.cant > tope) {
                        novedades.push('Ajustamos la cantidad de "' + p.nombre + '" a lo que hay en stock (' + tope + ').');
                        i.cant = tope;
                    }
                    depurados.push(i);
                });

                if (depurados.length !== items.length || novedades.length > 0) guardar(depurados);

                var aviso = el('carrito-novedades');
                aviso.hidden = novedades.length === 0;
                aviso.textContent = novedades.filter(function (t, n, todas) { return todas.indexOf(t) === n; }).join(' ');

                dibujar();
            })
            .catch(function () {
                el('carrito-cargando').textContent = 'No pudimos cargar tu carrito. Probá recargar la página.';
            });
    }

    function dibujar() {
        var items = leer();
        if (items.length === 0) { mostrar('vacio'); return; }

        var lista = el('carrito-lineas');
        lista.textContent = '';
        var total = 0;

        items.forEach(function (i) {
            var p = productos[i.id];
            if (!p) return;
            total += p.precio * i.cant;

            var li = crear('li', 'linea');

            var foto = document.createElement('img');
            foto.className = 'linea__foto';
            foto.src = p.imagenUrl;
            foto.alt = '';
            li.appendChild(foto);

            var cuerpo = crear('div');
            cuerpo.appendChild(crear('p', 'linea__nombre', p.nombre));
            cuerpo.appendChild(crear('p', 'linea__precio', moneda(p.precio) + ' c/u'));

            var fila = crear('div', 'linea__fila');

            var cantidad = crear('div', 'cantidad');
            var menos = crear('button', '', '−');
            menos.type = 'button';
            menos.setAttribute('aria-label', 'Una menos');
            menos.addEventListener('click', function () { cambiarCantidad(i.id, -1); });
            var numero = crear('span', '', String(i.cant));
            var mas = crear('button', '', '+');
            mas.type = 'button';
            mas.setAttribute('aria-label', 'Una más');
            mas.addEventListener('click', function () { cambiarCantidad(i.id, 1); });
            cantidad.appendChild(menos);
            cantidad.appendChild(numero);
            cantidad.appendChild(mas);
            fila.appendChild(cantidad);

            fila.appendChild(crear('span', 'linea__subtotal', moneda(p.precio * i.cant)));

            var quitar = crear('button', 'linea__quitar', 'Quitar');
            quitar.type = 'button';
            quitar.addEventListener('click', function () { quitarProducto(i.id); });
            fila.appendChild(quitar);

            cuerpo.appendChild(fila);
            li.appendChild(cuerpo);
            lista.appendChild(li);
        });

        el('carrito-total').textContent = moneda(total);
        mostrar('contenido');
    }

    function cambiarCantidad(id, delta) {
        var items = leer();
        var item = items.filter(function (i) { return i.id === id; })[0];
        var p = productos[id];
        if (!item || !p) return;

        var tope = Math.min(p.stock, MAXIMO_POR_PRODUCTO);
        var nueva = item.cant + delta;

        if (nueva > tope) { avisar('No hay más unidades disponibles.'); return; }
        if (nueva < 1) { quitarProducto(id); return; }

        item.cant = nueva;
        guardar(items);
        dibujar();
    }

    function quitarProducto(id) {
        guardar(leer().filter(function (i) { return i.id !== id; }));
        dibujar();
    }

    function mostrarError(texto) {
        var caja = el('pedido-error');
        caja.textContent = texto;
        caja.hidden = !texto;
    }

    function bloquearBotones(bloquear) {
        var botones = app.querySelectorAll('#pedido-form button');
        for (var n = 0; n < botones.length; n++) botones[n].disabled = bloquear;
    }

    // vendedora: nombre de quien atiende, o '' para la primera disponible (por turnos)
    function enviar(vendedora) {
        mostrarError('');

        var nombre = el('pedido-nombre').value.trim();
        var celular = el('pedido-celular').value.trim();
        var digitos = celular.replace(/\D/g, '');

        if (nombre.length < 2) { mostrarError('Escribí tu nombre.'); el('pedido-nombre').focus(); return; }
        if (digitos.length < 8) { mostrarError('Escribí tu celular con el código de área.'); el('pedido-celular').focus(); return; }

        var items = leer();
        if (items.length === 0) { mostrar('vacio'); return; }

        var principal = el('pedido-enviar');
        bloquearBotones(true);
        principal.textContent = 'Enviando...';

        fetch('/api/Tienda/pedidos', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                nombre: nombre,
                celular: celular,
                nota: el('pedido-nota').value.trim(),
                web: el('pedido-web').value,
                vendedora: vendedora || '',
                items: items.map(function (i) { return { productoId: i.id, cantidad: i.cant }; })
            })
        })
            .then(function (r) {
                if (r.ok) return r.json();
                if (r.status === 429) throw new Error('Hiciste muchos pedidos seguidos. Esperá unos minutos y probá de nuevo.');
                // Un error del servidor nunca se muestra tal cual: puede traer datos técnicos
                if (r.status >= 500) throw new Error('Tuvimos un problema para guardar tu pedido. Probá de nuevo en unos minutos.');
                return r.text().then(function (t) {
                    var texto = (t || '').replace(/^"|"$/g, '');
                    throw new Error(texto || 'No pudimos enviar el pedido. Probá de nuevo.');
                });
            })
            .then(function (res) {
                guardar([]);
                mostrarListo(res);
            })
            .catch(function (err) {
                mostrarError(err && err.message ? err.message : 'No pudimos enviar el pedido. Probá de nuevo.');
                bloquearBotones(false);
                principal.textContent = textoPrincipal;
                cargarCarrito(); // por si cambió el stock
            });
    }

    el('pedido-form').addEventListener('submit', function (e) {
        e.preventDefault();
        enviar(vendedoraPorDefecto);
    });

    function mostrarListo(res) {
        var enlace = el('pedido-whatsapp');
        var texto = el('pedido-listo-texto');

        if (res.whatsAppUrl) {
            texto.textContent = 'Tu pedido #' + res.numero + ' quedó registrado. Para terminar, mandanos el mensaje por WhatsApp y coordinamos el pago y la entrega.';
            enlace.href = res.whatsAppUrl;
            enlace.hidden = false;
        } else {
            texto.textContent = 'Tu pedido #' + res.numero + ' quedó registrado. Te vamos a escribir al número que dejaste para coordinar el pago y la entrega.';
            enlace.hidden = true;
        }

        mostrar('listo');
        window.scrollTo(0, 0);

        if (res.whatsAppUrl) {
            setTimeout(function () { window.location.href = res.whatsAppUrl; }, 700);
        }
    }

    cargarVendedoras();
    cargarCarrito();
})();
