# Cómo publicar Safety Pin en MonsterASP.NET (plan gratis)

Esta guía es para subir el sitio por primera vez. Lleva unos 30 minutos.
Todo se hace desde el navegador y desde Visual Studio.

## 1. Crear la cuenta, el sitio y la base de datos

1. Entrá a https://www.monsterasp.net y creá una cuenta con el **plan gratis** (no pide tarjeta).
2. En el panel de control, creá un **sitio web** (Websites). El nombre que elijas va a ser la dirección:
   `nombre.runasp.net`.
3. En el mismo panel, creá una **base de datos MSSQL** (Databases).
4. Abrí esa base de datos y copiá su **cadena de conexión** (Connection string).
   Usá la que sirve para el sitio, que MonsterASP llama *local*. La *remota* es solo para conectarse desde tu compu.

## 2. Preparar la configuración

1. En la carpeta `Biju2026.server/Biju2026.server` hay un archivo `appsettings.Production.example.json`.
   **Copialo** en esa misma carpeta con el nombre `appsettings.Production.json`.
2. Abrí `appsettings.Production.json` y completá:
   - `connSql`: la cadena de conexión que copiaste.
   - `Admin` → `Nombre` y `Contrasenia`: el usuario administrador y una **clave larga y propia**
     (mínimo 8 caracteres). No uses la que usabas para probar.
3. Dejá `"AplicarMigraciones": true`. Con eso el sitio crea las tablas solo la primera vez que arranca.
4. Ese archivo tiene claves, así que **nunca se sube a GitHub**: ya está en el `.gitignore`.
   Viaja al hosting con la publicación del paso siguiente.

## 3. Publicar desde Visual Studio

1. En el panel de MonsterASP: **Websites** → tu sitio → **Deploy** → tarjeta **Visual Studio access**.
   Poné **WebDeploy** en *Enabled* y tocá **Download publish profile**. Se baja un archivo `.publishSettings`.
2. En Visual Studio, clic derecho sobre el proyecto **Biju2026.server** → **Publicar**.
3. Elegí **Importar perfil** y seleccioná el archivo `.publishSettings`.
4. **No hace falta** completar las opciones de *Database* ni *Entity Framework Migrations*: el sitio crea las tablas solo.
5. Tocá **Publicar**. Cuando termina, abre el sitio en el navegador.

Si da timeout, puede ser que un firewall o antivirus bloquee el puerto 8172 que usa WebDeploy.

## 4. Primer arranque

1. La primera vez tarda un poco: está creando las tablas y el usuario administrador.
2. Entrá a `https://nombre.runasp.net/admin` con el usuario y la clave del paso 2.
3. La base empieza **vacía**: cargá los productos (Productos), creá las cuentas de las vendedoras (Usuarios)
   y el WhatsApp de cada una (botón *WhatsApp* en Usuarios).
4. Probá la tienda en `https://nombre.runasp.net/` e intentá hacer un pedido.

## Si algo sale mal

- **Error 500 al abrir el sitio:** lo primero es revisar la cadena de conexión en `appsettings.Production.json`
  (así lo indica la ayuda de MonsterASP). Corregila y publicá de nuevo.
- **No me deja entrar al admin:** revisá que `Admin:Nombre` y `Admin:Contrasenia` estén bien. Al arrancar,
  el sitio deja al administrador con esa clave. Para cambiarla, editá el archivo y publicá de nuevo.
- **El sitio carga por `http` y no por `https`:** pedí el HTTPS en el panel o a soporte de MonsterASP.
  Hasta que tenga HTTPS, no uses claves reales: viajarían sin cifrar.

## Antes de usarlo con datos reales

- El plan gratis **no hace copias de seguridad automáticas** y MonsterASP lo ofrece para pruebas.
  Para usarlo con ventas, clientes y deudas reales conviene el plan pago (Premium Single, con copias diarias),
  o sacar una copia de la base a mano cada tanto.
- El plan gratis no permite dominio propio.
