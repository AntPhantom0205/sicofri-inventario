# Sicofri: Sistema de Control de Inventario de Productos Congelados

Aplicación para **Pescadería Calimar** desarrollada en el curso **IF-6100 Análisis y Diseño de Sistemas** (UCR, Sede del Pacífico, II Semestre 2026).

Sicofri reemplaza el registro en papel del inventario: controla las existencias de las **6 ubicaciones** (5 congeladores en Puntarenas y 1 cámara en San José), registra los traslados entre ellas, avisa al Jefe cuando un producto está próximo a caducar y organiza los pedidos y viajes de entrega a hoteles y restaurantes.

> **Estado actual (04/12/2026):** la **API** (44 endpoints, 10 módulos) y la **aplicación móvil .NET MAUI** están completas, probadas y en funcionamiento. La API está publicada en Azure con la base de datos en Neon; la app se usa en Android (y en Windows para desarrollo).
>
> **API en producción:** `https://sicofri-api-calimar.azurewebsites.net` (Swagger en `/swagger`).

Lo más destacado de la app:

- **Inventario por lotes** en 6 ubicaciones, con traslados, bitácora y alertas de caducidad según el tipo de lote.
- **Avisos push** al celular del Jefe todos los días a las 6:00 a. m. con Firebase Cloud Messaging ([sección 13](#13-notificaciones-push-de-punta-a-punta)).
- **Mapa de clientes** de Costa Rica dibujado en la app, coloreado por entregas, con provincias táctiles ([sección 14](#14-mapa-de-clientes)).
- **Pedidos y viajes de entrega** con seguimiento de cada entrega, llamada al cliente y bitácora.
- **Diseño propio** en tema oscuro con la identidad de Calimar ([sección 15](#15-diseño-visual)).

---

## Contenido

1. [Tecnologías](#1-tecnologías)
2. [Estructura del repositorio](#2-estructura-del-repositorio)
3. [Instalación (primera vez)](#3-instalación-primera-vez)
4. [Configuración de secretos](#4-configuración-de-secretos)
5. [Firebase (notificaciones push)](#5-firebase-notificaciones-push)
6. [Crear la base de datos y ejecutar](#6-crear-la-base-de-datos-y-ejecutar)
7. [Roles y permisos](#7-roles-y-permisos)
8. [Endpoints por módulo](#8-endpoints-por-módulo)
9. [Reglas de negocio y decisiones de diseño](#9-reglas-de-negocio-y-decisiones-de-diseño)
10. [Arquitectura y convenciones](#10-arquitectura-y-convenciones)
11. [Trabajo con Git](#11-trabajo-con-git)
12. [Aplicación móvil (Sicofri.App)](#12-aplicación-móvil-sicofriapp)
13. [Notificaciones push de punta a punta](#13-notificaciones-push-de-punta-a-punta)
14. [Mapa de clientes](#14-mapa-de-clientes)
15. [Diseño visual](#15-diseño-visual)
16. [Pendientes y próximos pasos](#16-pendientes-y-próximos-pasos)
17. [Despliegue en la nube](#17-despliegue-en-la-nube)
18. [Solución de problemas comunes](#18-solución-de-problemas-comunes)
19. [Créditos y licencias](#19-créditos-y-licencias)

---

## 1. Tecnologías

| Pieza | Tecnología | Versión |
| --- | --- | --- |
| API | ASP.NET Core Web API (C#) | .NET 10 (LTS) |
| Base de datos | PostgreSQL | 18 |
| Acceso a datos | Entity Framework Core + Npgsql | 10.0.x |
| Autenticación | JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`) | 10.0.x |
| Contraseñas | BCrypt (`BCrypt.Net-Next`) | 4.2.0 |
| Notificaciones push | Firebase Cloud Messaging (`FirebaseAdmin`) | 3.6.0 |
| Documentación / pruebas | OpenAPI + Swagger UI (`Swashbuckle.AspNetCore.SwaggerUI`) | 10.3.1 |
| App móvil | .NET MAUI (MVVM) | .NET 10 |
| MVVM | `CommunityToolkit.Mvvm` | 8.4.2 |
| Cuadros de mensaje propios | `CommunityToolkit.Maui` (Popup) | 14.2.2 |
| Push en el celular | `Xamarin.Firebase.Messaging` (solo Android) | 126.0.1 |

> **Nunca instalar paquetes 11.x ni versiones "preview".** Todo lo que empieza con `Microsoft.` debe quedar en la **misma versión 10.0.x**. Visual Studio ofrece actualizar a 11.0: **ignorar** esas actualizaciones.

La app se desarrolla y demuestra en **Android**. iOS queda compatible por el código compartido, pero no se prueba (el equipo no tiene Mac ni cuenta de Apple Developer).

---

## 2. Estructura del repositorio

```
sicofri-inventario/
├── README.md
├── .gitignore
├── Sicofri.API/                      ← carpeta de la solución
│   ├── Sicofri.API.sln (o .slnx)
│   └── Sicofri.API/                  ← proyecto de la API
│       ├── Controllers/              → reciben las peticiones y revisan permisos
│       ├── Services/                 → reglas de negocio (incluye el revisor diario y Firebase)
│       │   └── Interfaces/
│       ├── Repositories/             → acceso a PostgreSQL
│       │   └── Interfaces/
│       ├── Entities/                 → las tablas como clases C#
│       ├── Data/
│       │   ├── SicofriDbContext.cs
│       │   ├── Configurations/       → reglas de cada tabla (largos, decimales, relaciones)
│       │   └── Seed/                 → datos iniciales (6 ubicaciones, configuración, Jefe)
│       ├── Migrations/               → historia de cambios de la base de datos
│       ├── Security/                 → JWT, BCrypt, eventos de autenticación
│       ├── Exceptions/               → ReglaNegocioException
│       ├── Middleware/               → manejo de errores y validación en español
│       └── Program.cs                → configuración y registro de todas las piezas
├── Sicofri.App/                      ← aplicación móvil .NET MAUI (ver sección 12)
│   ├── Views/ · ViewModels/ · Services/ · Models/
│   ├── Controls/ · Converters/ · Helpers/
│   ├── Platforms/Android/            → manifiesto, colores y google-services.json (no se sube)
│   └── Resources/                    → fuentes, imágenes, íconos y estilos
└── Sicofri.Shared/                   ← clases compartidas entre la API y la app
    ├── Dtos/                         → lo que viaja entre la app y la API
    ├── Enums/                        → Rol, EstadoPedido, EstadoViaje, TipoLote, Provincia
    └── Utilidades/                   → NumeroPedido (PE-000001), NumeroViaje (VJ-000001)
```

---

## 3. Instalación (primera vez)

### 3.1 Programas necesarios

1. **Visual Studio Community** (versión más reciente) con las cargas de trabajo:
   - **ASP.NET y desarrollo web**
   - **Desarrollo de .NET Multi-platform App UI** (para la app)
2. **.NET 10 SDK**. Comprobar con `dotnet --list-sdks`: debe aparecer una línea `10.0.x`.
3. **PostgreSQL 18** desde el instalador de **EDB** (postgresql.org → Download → Windows):
   - Componentes: PostgreSQL Server, pgAdmin 4, Command Line Tools. **Desmarcar Stack Builder.**
   - Puerto: **5432**. Anotar la contraseña del usuario `postgres`.
4. **Git** (git-scm.com).

### 3.2 Clonar el repositorio

Clonar en una carpeta **fuera de OneDrive** (OneDrive bloquea archivos de compilación y causa errores):

```
mkdir C:\Proyectos
cd C:\Proyectos
git clone https://github.com/AntPhantom0205/sicofri-inventario.git
```

Abrir en Visual Studio la solución que está en `Sicofri.API\` y compilar con `Ctrl + Shift + B`.

---

## 4. Configuración de secretos

Las contraseñas y claves **nunca** van en `appsettings.json` (ese archivo se sube a GitHub y es público). Van en los **secretos de usuario** de Visual Studio, que viven fuera del proyecto.

Clic derecho en el proyecto `Sicofri.API` → **Administrar secretos de usuario** → pegar y completar:

```json
{
  "ConnectionStrings": {
    "SicofriDb": "Host=localhost;Port=5432;Database=sicofri;Username=postgres;Password=SU_CONTRASEÑA_DE_POSTGRES"
  },
  "Jwt": {
    "Clave": "UNA_CLAVE_ALEATORIA_DE_AL_MENOS_32_CARACTERES"
  },
  "JefeInicial": {
    "Contrasena": "CONTRASEÑA_DEL_JEFE_MINIMO_8"
  },
  "Firebase": {
    "RutaCredenciales": "C:/Proyectos/Secretos/sicofri-firebase.json"
  }
}
```

| Secreto | Para qué sirve |
| --- | --- |
| `ConnectionStrings:SicofriDb` | Conexión a su PostgreSQL local. La base `sicofri` **no hay que crearla**: la crea la migración |
| `Jwt:Clave` | Firma los tokens de sesión. Mínimo 32 caracteres o la API no arranca |
| `JefeInicial:Contrasena` | Contraseña del usuario `jefe`, que se crea solo la primera vez que arranca la API |
| `Firebase:RutaCredenciales` | Ruta a la llave de Firebase (ver sección 5). Si falta, la API funciona pero no envía avisos push |

**Generar una clave JWT** (PowerShell):

```powershell
[Convert]::ToBase64String((1..48 | ForEach-Object { [byte](Get-Random -Maximum 256) }))
```

> En las rutas de JSON usar barras normales `/` (o dobles `\\`). Una sola barra invertida `\` rompe el archivo.

> Estos secretos son **solo para la computadora de desarrollo**. La API publicada en Azure usa **otros** valores (otra clave JWT, otra contraseña de Jefe y la base de Neon), configurados como variables de entorno. Ver [sección 17](#17-despliegue-en-la-nube).

---

## 5. Firebase (notificaciones push)

El proyecto de Firebase se llama **Sicofri Calimar** (console.firebase.google.com). Solo se usa **Cloud Messaging** (gratuito).

1. Pedir al dueño del proyecto que lo agregue: **Configuración del proyecto → Usuarios y permisos → Agregar miembro** (rol *Editor*).
2. En **Configuración del proyecto → Cuentas de servicio → SDK de Firebase Admin → Generar nueva clave privada**. Se descarga un JSON.
3. Moverlo a `C:\Proyectos\Secretos\` (fuera del repositorio) y renombrarlo `sicofri-firebase.json`.
   - Activar **Ver → Mostrar → Extensiones de nombre de archivo** en el Explorador. Si no, el archivo puede quedar como `sicofri-firebase.json.json` y la API no lo encuentra.
4. Poner la ruta en los secretos (sección 4).

La API acepta la llave de dos formas (ver `Services/FirebaseNotificador.cs`):

| Configuración | Dónde se usa |
| --- | --- |
| `Firebase:RutaCredenciales` | Desarrollo: ruta al archivo JSON |
| `Firebase:CredencialesBase64` | Nube: el contenido del JSON convertido a Base64, como variable de entorno (sección 17) |

Si existen las dos, se usa la de Base64.

Al arrancar la API, la consola debe mostrar `Firebase inicializado correctamente.`

> **Esa llave es un secreto.** Nunca subirla a GitHub ni enviarla por WhatsApp o correo. Cada persona genera la suya. El `.gitignore` ya excluye `*firebase-adminsdk*.json` y `sicofri-firebase.json` como protección extra.

La **app** usa el mismo proyecto de Firebase, registrada como app Android `com.calimar.sicofri`, con su archivo `google-services.json`. Ver [sección 13](#13-notificaciones-push-de-punta-a-punta).

---

## 6. Crear la base de datos y ejecutar

### 6.1 Aplicar las migraciones

1. Comprobar que PostgreSQL esté corriendo: `Windows + R` → `services.msc` → `postgresql-x64-18` **En ejecución**.
2. En Visual Studio: **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**.
3. Ejecutar:

```
Update-Database -Project Sicofri.API -StartupProject Sicofri.API
```

Esto crea la base `sicofri`, las 11 tablas, las 6 ubicaciones y la configuración inicial (10 días de anticipación).

**Migraciones existentes** (en orden):

| Migración | Qué hace |
| --- | --- |
| `Inicial` | Todas las tablas, relaciones, reglas CHECK y datos iniciales |
| `AgregaTipoLoteYCodigoLote` | Tipo de lote (Empacado/Fresco/CongeladoPropio) y código de lote en `producto` |
| `ModuloEntregas` | Tabla `viaje_encargado` (1 a 3 por viaje) y datos de bitácora en `pedido` y `viaje` |
| `NotificacionAtencion` | Quién atendió cada notificación y cuándo; una sola notificación por lote |
| `ClienteContacto` | Teléfono y persona de contacto (opcionales) en `cliente` |
| `ProductoEliminado` | Borrado lógico de lotes (`eliminado`, `fecha_hora_eliminado`) |

> Comprobar en pgAdmin: `SELECT "MigrationId" FROM "__EFMigrationsHistory";` debe listar las 6.

### 6.2 Ejecutar la API

El botón **https** (Iniciar) en Visual Studio. Se abre **Swagger** en `https://localhost:7009/swagger` (el puerto puede variar).

En la consola deben aparecer, en este orden aproximado: `Firebase inicializado correctamente`, `Now listening on: https://localhost:...`, y a los 10 segundos la primera **revisión de caducidades**.

### 6.3 Probar en Swagger

1. `POST /api/auth/login` con `{"nombreUsuario": "jefe", "contrasena": "<la de JefeInicial>"}`.
2. Copiar **solo** el valor de `token` (sin comillas, sin `",` ni la línea de `expira`).
3. Botón **Authorize** → pegar el token (sin escribir "Bearer") → *Authorize*.
4. Crear usuarios de prueba con `POST /api/usuarios` (roles `Secretaria` o `Empleado`).

---

## 7. Roles y permisos

Hay **un solo Jefe** (creado automáticamente). Las demás cuentas solo pueden ser **Secretaria** o **Empleado**.

| Funcionalidad | Jefe | Secretaria | Empleado |
| --- | :---: | :---: | :---: |
| Administrar usuarios (crear, editar, desactivar) | Sí | No | No |
| Productos: registrar, editar, consultar | Sí | Sí | Sí |
| Productos: eliminar un lote | Sí | Sí | No |
| Inventario por ubicación | Sí | Sí | Sí |
| Traslados y su bitácora | Sí | Sí | Sí |
| Ver configuración | Sí | Sí | Sí |
| Cambiar días de anticipación | Sí | No | No |
| Ver y atender notificaciones de caducidad | Sí | Sí | No |
| Ejecutar revisión manual de caducidades | Sí | No | No |
| Recibir el aviso push | Sí | No | No |
| Clientes: consultar y registrar | Sí | Sí | Sí |
| Clientes: editar y eliminar | Sí | Sí | No |
| Pedidos: consultar y armar | Sí | Sí | Sí |
| Pedidos: actualizar y cancelar | Sí | Sí | No |
| Viajes: consultar lista y detalle | Sí | Sí | Sí |
| Viajes: programar y eliminar | Sí | Sí | No |
| Viajes: modificar | Sí | Sí | Sí (solo si es encargado) |
| Viajes: iniciar y marcar entregas | Sí | No | Sí (solo si es encargado) |
| Mis entregas | No | No | Sí |
| Bitácora de entregas | Sí | Sí | No |
| Mapa de clientes | Sí | Sí | Sí |

---

## 8. Endpoints por módulo

Todos requieren token, salvo el login. Las respuestas de error siguen el formato de la [sección 10.3](#103-formato-de-errores).

### Autenticación: `api/auth`

| Método | Ruta | Descripción |
| --- | --- | --- |
| POST | `/api/auth/login` | Inicia sesión y devuelve el token JWT (válido 8 horas) |
| PUT | `/api/auth/dispositivo` | Registra (o borra con `null`) el token de Firebase del celular |

### Usuarios: `api/usuarios` (solo Jefe)

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/usuarios` | Usuarios activos |
| GET | `/api/usuarios/{id}` | Un usuario |
| POST | `/api/usuarios` | Crea Secretaria o Empleado |
| PUT | `/api/usuarios/{id}` | Edita nombre, usuario, rol y (opcional) contraseña |
| DELETE | `/api/usuarios/{id}` | Desactiva (no borra) |

### Productos: `api/productos`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/productos?nombre=&idUbicacion=&incluirAgotados=` | Busca lotes |
| GET | `/api/productos/proximos-a-caducar` | Lotes en riesgo según su tipo |
| GET | `/api/productos/{id}` | Un lote |
| POST | `/api/productos` | Registra un lote |
| PUT | `/api/productos/{id}` | Corrige un lote (no cambia la ubicación) |
| DELETE | `/api/productos/{id}` | Jefe/Secretaria. Sin historial: se borra; con historial: borrado lógico; con pedidos pendientes: 409 |

### Inventario: `api/inventario`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/inventario/ubicaciones` | Resumen de las 6 ubicaciones (lotes, kg, lotes en riesgo) |
| GET | `/api/inventario/ubicaciones/{id}/productos` | Lotes con existencia en una ubicación |

### Traslados: `api/traslados`

| Método | Ruta | Descripción |
| --- | --- | --- |
| POST | `/api/traslados` | Traslada kilos de un lote a otra ubicación |
| GET | `/api/traslados/bitacora?producto=&desde=&hasta=&pagina=&tamanoPagina=` | Bitácora de movimientos |

### Configuración: `api/configuracion`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/configuracion` | Días de anticipación y reglas de frescos |
| PUT | `/api/configuracion` | Cambia los días de anticipación (Jefe, 1 a 60) |

### Notificaciones: `api/notificaciones` (Jefe y Secretaria)

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/notificaciones?atendida=&pagina=&tamanoPagina=` | Bitácora de notificaciones, pendientes primero |
| GET | `/api/notificaciones/pendientes/cantidad` | Número para la campanita |
| PUT | `/api/notificaciones/{id}/atender` | Marca como atendida (registra quién y cuándo) |
| POST | `/api/notificaciones/revisar` | Revisión inmediata (solo Jefe) |

### Clientes: `api/clientes`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/clientes?nombre=&provincia=` | Busca clientes |
| GET | `/api/clientes/por-provincia` | Las 7 provincias con sus clientes y entregas (para el mapa) |
| GET | `/api/clientes/{id}` | Un cliente |
| POST | `/api/clientes` | Registra (todos los roles) |
| PUT | `/api/clientes/{id}` | Edita, incluso para agregar teléfono o contacto después (Jefe/Secretaria) |
| DELETE | `/api/clientes/{id}` | Solo si no tiene pedidos (Jefe/Secretaria) |

### Pedidos: `api/pedidos`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/pedidos?estado=&busqueda=&pagina=&tamanoPagina=` | Lista; `busqueda` acepta `PE-000012`, `12` o nombre del cliente |
| GET | `/api/pedidos/{id}` | Detalle con líneas y rastro |
| POST | `/api/pedidos` | Arma un pedido y descuenta los kilos |
| PUT | `/api/pedidos/{id}` | Reemplaza líneas de un pedido Armado (Jefe/Secretaria) |
| PUT | `/api/pedidos/{id}/cancelar` | Cancela y devuelve los kilos (Jefe/Secretaria) |

### Viajes: `api/viajes`

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/viajes?estado=&desde=&hasta=` | Lista (todos los roles) |
| GET | `/api/viajes/{id}` | Detalle completo (todos los roles) |
| GET | `/api/viajes/empleados` | Empleados activos que pueden ser encargados |
| GET | `/api/viajes/mis-entregas` | Viajes pendientes del empleado con sesión (Empleado) |
| GET | `/api/viajes/bitacora?desde=&hasta=&idEmpleado=&estado=` | Historial de entregas (Jefe/Secretaria) |
| POST | `/api/viajes` | Programa un viaje (Jefe/Secretaria) |
| PUT | `/api/viajes/{id}` | Edita un viaje Programado (Jefe/Secretaria, o un encargado del viaje) |
| DELETE | `/api/viajes/{id}` | Elimina un viaje Programado (Jefe/Secretaria) |
| PUT | `/api/viajes/{id}/iniciar` | Inicia el viaje (encargado o Jefe) |
| PUT | `/api/viajes/{id}/pedidos/{idPedido}/entregar` | Marca un pedido entregado (encargado o Jefe) |

---

## 9. Reglas de negocio y decisiones de diseño

Estas reglas se definieron con el equipo y con el contacto de **Pescadería Calimar**. **No cambiarlas sin consultar**, porque responden a cómo trabaja la empresa.

### 9.1 Principio general: nada que tenga historial se borra

| Entidad | "Eliminar" significa |
| --- | --- |
| Usuario | Se **desactiva**: no aparece en listas ni puede iniciar sesión, pero su nombre queda en traslados y viajes |
| Pedido | Se **cancela**: estado `Cancelado`, se registra quién y cuándo, conserva sus líneas |
| Notificación | Se **atiende** (por una persona) o se **cierra sola** si el lote se agota |
| Lote | Si nunca se trasladó ni se usó en un pedido, se borra. Si tiene historial, se marca `eliminado` (borrado lógico) y se cierran sus notificaciones. Si está en un pedido Armado o En viaje, no se puede eliminar |

### 9.2 Productos y caducidad (definido con Calimar)

Cada lote tiene un **tipo** que define cómo se obtiene su fecha de caducidad:

| Tipo | Caso real | Caducidad |
| --- | --- | --- |
| `Empacado` | Viene de otra compañía con etiqueta | Se **digita** la de la etiqueta. Código de lote **obligatorio** |
| `Fresco` | Lo prepara Calimar | **Producción + 3 días** (calculada, no se digita) |
| `CongeladoPropio` | Calimar lo congela | **Producción + N meses** (3, 6, etc., se indican al registrar) |

- **Alertas:** los frescos se avisan **1 día antes**; los demás, con los **días configurables** (10 por defecto).
- Las reglas viven en `Services/ReglasCaducidad.cs`.
- No existe tabla de tipos de producto ni de proveedores: la empresa reconoce a los proveedores solo por su nombre.

### 9.3 Traslados

- Un traslado **divide el lote**: si hay 40 kg y se mueven 15, el original queda en 25 y se crea un lote de 15 en el destino con las mismas fechas.
- Si en el destino ya existe un **lote gemelo** (mismo producto, proveedor, tipo, código y fechas), se le **suman** los kilos en vez de crear otro.
- Todo ocurre en una **transacción**, y la resta usa `UPDATE ... WHERE cantidad >= X` para evitar que dos usuarios saquen los mismos kilos.
- El responsable sale del **token**, nunca del cuerpo de la petición.

### 9.4 Notificaciones

- Un **revisor automático** (`RevisorCaducidadWorker`) revisa al arrancar la API y **todos los días a las 6:00 a. m.** (hora de Costa Rica).
- **Una sola notificación por lote** (garantizado también por un índice único en la base).
- El push llega **solo al Jefe**. Si Firebase falla o no está configurado, la notificación igual se guarda.
- Los teléfonos de Calimar son **compartidos**: al registrar un token se le quita a cualquier otro usuario que lo tuviera.
- Los tokens que Firebase rechaza se borran automáticamente.

### 9.5 Pedidos

- Se **descuentan los kilos al armar** (el pedido nace `Armado`), en una transacción.
- No se puede usar un lote vencido **ni uno que venza antes de la fecha de entrega**.
- Un mismo lote no puede aparecer dos veces en un pedido.
- **Actualizar** (solo `Armado`): devuelve los kilos viejos y descuenta los nuevos; los kilos ya apartados por el pedido cuentan como disponibles.
- **Cancelar** (solo `Armado`): devuelve cada kilo a su lote original y saca el pedido de su viaje.
- Flujo: `Armado → EnViaje → Entregado` (o `Armado → Cancelado`).

### 9.6 Viajes

- **1 a 3 empleados** encargados por viaje (por seguridad, después de un asalto a un repartidor que viajaba solo).
- Solo pedidos `Armado` y sin otro viaje.
- La fecha del viaje **no puede ser posterior** a la fecha de entrega de sus pedidos.
- Solo se edita o elimina mientras está `Programado`.
- **No se puede iniciar antes de su fecha** ni sin pedidos.
- Al iniciar: viaje `EnCurso`, pedidos `EnViaje`.
- Al entregar el **último** pedido, el viaje pasa **solo** a `Finalizado`.
- No existe flujo de "no entregado": según Calimar, las entregas siempre se completan (salida 4 a. m., última entrega 5–6 p. m.).

### 9.7 Fechas y horas

- Las **fechas** (caducidad, entrega, viaje) se guardan como `date`.
- Las **horas** (traslados, entregas, inicio y fin de viaje) se guardan en **UTC** y la API las devuelve en **hora de Costa Rica** (`-06:00`). Ver `Services/HoraCostaRica.cs`.
- "Hoy" siempre se calcula con la zona horaria de Costa Rica, sin importar dónde esté el servidor.

---

## 10. Arquitectura y convenciones

### 10.1 Capas

```
Controlador  →  recibe la petición y revisa el rol ([Authorize])
     ↓
Servicio     →  aplica las reglas de negocio; lanza ReglaNegocioException
     ↓
Repositorio  →  consulta y guarda en PostgreSQL (EF Core)
```

- Los servicios **nunca** usan el `DbContext` directamente; solo repositorios.
- Los controladores **no tienen** `try/catch`: los errores los atrapa `ExceptionMiddleware`.
- Los **DTOs** (en `Sicofri.Shared`) separan lo que se guarda de lo que se envía: por ejemplo, el hash de la contraseña y el token de Firebase nunca salen de la API.

### 10.2 Nombres

- **C#:** PascalCase (`IdProducto`, `FechaCaducidad`). Conceptos del negocio en español; palabras del framework en inglés (`Controller`, `Service`, `Repository`).
- **Base de datos:** minúscula con guion bajo (`id_producto`, `fecha_caducidad`). La conversión es **automática** en `SicofriDbContext.AplicarNombresSnakeCase()`; no hay que escribir nombres de columnas.
- **Enums:** se guardan como **texto** en la base (`Jefe`, `Armado`) y viajan como texto en el JSON.
- **Rutas REST:** en plural (`/api/pedidos`), con verbos HTTP estándar.

### 10.3 Formato de errores

Todas las respuestas de error tienen la misma forma (`ErrorResponse`):

```json
{
  "mensaje": "No hay suficiente 'Camarón jumbo' en Cámara San José. Disponible: 20 kg.",
  "errores": null,
  "detalle": null
}
```

| Código | Cuándo |
| --- | --- |
| 400 | Datos inválidos o regla de negocio (`errores` trae el detalle por campo si el JSON está mal formado) |
| 401 | Sin sesión, token vencido o mal copiado (el mensaje dice cuál) |
| 403 | El rol no tiene permiso, o el empleado no es encargado de ese viaje |
| 404 | No existe |
| 409 | Conflicto: duplicado, estado que no permite la acción, o dos usuarios a la vez |
| 500 | Error inesperado. En **Development**, `detalle` trae el error técnico exacto |

### 10.4 Agregar un módulo nuevo (receta)

1. Entidad en `Entities/` + configuración en `Data/Configurations/`.
2. `Add-Migration NombreDescriptivo` → **leer el archivo generado** → `Update-Database`.
3. DTOs en `Sicofri.Shared/Dtos/<Modulo>/` (como `record`).
4. Interfaz + repositorio.
5. Interfaz + servicio (reglas y `ReglaNegocioException`).
6. Controlador con `[Authorize]` y los roles correspondientes.
7. Registrar repositorio y servicio en `Program.cs` (sección 4).
8. Probar en Swagger **todos** los casos (éxito, errores y permisos) antes de seguir.

---

## 11. Trabajo con Git

**Antes de empezar a trabajar cada día:**

```
git pull
```

**Al terminar algo que funciona:**

```
git add .
git status        ← revisar que no aparezca ningún secreto ni archivo .json de Firebase
git commit -m "Descripción clara de lo que cambió"
git push
```

Reglas:

- **Nunca** subir secretos: contraseñas, clave JWT, llave de Firebase.
- **Nunca editar ni borrar una migración que ya está en GitHub.** Si hay que corregir algo, se crea una migración nueva.
- Después de un `git pull` que trae una migración nueva, ejecutar `Update-Database`.
- Commits pequeños y frecuentes, con mensajes que expliquen qué cambió.

---

## 12. Aplicación móvil (Sicofri.App)

La app está hecha en **.NET MAUI** con el patrón **MVVM** y consume la API publicada en Azure. Se desarrolla y demuestra en **Android** (celular físico, Android 7.0 o superior) y también corre en **Windows**, que se usa para probar rápido durante el desarrollo.

### 12.1 Ejecutar la app

1. En Visual Studio, abrir la solución y elegir **Sicofri.App** como proyecto de inicio.
2. Si es la primera vez, restaurar las cargas de trabajo de MAUI (incluida `wasm-tools`):
   ```
   dotnet workload restore --project C:\Proyectos\sicofri-inventario\Sicofri.App\Sicofri.App.csproj
   ```
3. **Windows:** elegir *Windows Machine* y ejecutar (▶).
4. **Celular Android:**
   - En el celular: **Ajustes → Acerca del teléfono** → tocar 7 veces *Número de compilación*. Después, **Opciones de desarrollador → Depuración USB**.
   - Conectarlo por cable y aceptar *"¿Permitir la depuración USB?"*.
   - En Visual Studio elegir **Dispositivos locales de Android → (el celular)** y ejecutar. La primera compilación tarda varios minutos.
5. Para compilar para Android hace falta el archivo `google-services.json` (ver [13.2](#132-configuración-de-firebase-en-la-app)). Sin él, la versión de Windows funciona igual.

La app apunta siempre a la API publicada (`Services/ConfiguracionApi.cs` → `UrlBase`), así funciona igual en Windows, en el celular y en la presentación.

### 12.2 Paquetes de la app

| Paquete | Versión | Para qué |
| --- | --- | --- |
| `Microsoft.Maui.Controls` | `$(MauiVersion)` (.NET 10) | El framework |
| `CommunityToolkit.Mvvm` | 8.4.2 | `[ObservableProperty]`, `[RelayCommand]` y `ObservableObject` (MVVM sin código repetitivo) |
| `CommunityToolkit.Maui` | 14.2.2 | `Popup` para los cuadros de mensaje con diseño propio |
| `Xamarin.Firebase.Messaging` | 126.0.1 | Token del celular para los avisos push (**solo Android**) |
| `Xamarin.AndroidX.*` (Fragment.Ktx, Collection.Ktx, Lifecycle.*) | Fijados en el `.csproj` | Alinean versiones de AndroidX que Firebase y MAUI pedían distintas (error `JAVA0000 ... defined multiple times`) |

> El bloque de Firebase y AndroidX está dentro de `<ItemGroup Condition="$(TargetFramework.Contains('-android'))">`: solo se usa al compilar para Android.

> **Android mínimo: 7.0 (API 24).** Lo exigen las bibliotecas de Firebase (`SupportedOSPlatformVersion` = 24 en el `.csproj`).

### 12.3 Estructura del proyecto

```
Sicofri.App/
├── App.xaml / AppShell.xaml        → recursos globales, menú lateral y rutas
├── MauiProgram.cs                  → inyección de dependencias, fuentes, Toolkit y personalización de controles
├── Controls/                       → EntradaSinBorde, SelectorSinBorde, BusquedaSinBorde, FechaSinBorde,
│                                     EditorSinBorde y PersonalizacionControles (quita la línea nativa)
├── Converters/                     → textos y colores de los estados de pedidos y viajes, provincias
├── Helpers/                        → Kilos, textos de estados, MapaCostaRica (formas) y MapaDrawable (dibujo)
├── Models/                         → modelos de pantalla (GrupoLote, tarjetas, opciones de los selectores)
├── Services/                       → un servicio por módulo de la API + Sesion, Navegacion, Push, ApiClient
├── ViewModels/                     → un ViewModel por pantalla; todos heredan de ViewModelBase
├── Views/                          → las pantallas (XAML) y DialogoPopup (mensajes propios)
├── Platforms/Android/              → AndroidManifest.xml, colores de la barra de estado y google-services.json
└── Resources/
    ├── Fonts/                      → Open Sans y Montserrat Bold
    ├── Images/                     → logo de Calimar, foto de fondo y los íconos SVG
    └── Styles/                     → Colors.xaml (paleta) y Styles.xaml (estilos del tema oscuro)
```

### 12.4 Arquitectura MVVM

```
View (XAML)  ──bindings──▶  ViewModel  ──▶  Servicio de la app  ──HTTP──▶  API
   ▲                            │
   └──── OnAppearing ───────────┘  (la pantalla solo avisa que apareció; no tiene lógica)
```

- **Views:** solo XAML y un code-behind mínimo (asignar el `BindingContext` y llamar a `AlAparecerAsync`). La excepción son las cosas puramente visuales, como el toque sobre el mapa o un `ToolbarItem` que se oculta por rol.
- **ViewModels:** toda la lógica de pantalla. Heredan de `ViewModelBase`, que ofrece `EjecutarAsync`:
  - Muestra el indicador de carga (`EstaOcupado`).
  - Atrapa los errores de la API (`ApiException`) y los muestra con un cuadro o en un texto rojo de la pantalla.
  - Si la sesión venció (401), avisa y vuelve al login.
  - Evita que una acción se ejecute dos veces a la vez.
- **Servicios:** uno por módulo (`ProductoService`, `PedidoService`, `ViajeService`, etc.), todos sobre `ApiClient`, que agrega el token y convierte las respuestas de error en `ApiException` con el `mensaje` de la API.
- **Navegación:** con rutas de Shell. `INavegacionService` centraliza ir a otra pantalla, volver y mostrar mensajes, para que los ViewModels nunca toquen una pantalla directamente.
- **Inyección de dependencias:** servicios como *singleton*; pantallas y ViewModels como *transient* (`MauiProgram.cs`).

### 12.5 Sesión y seguridad

- El token JWT y los datos del usuario se guardan en **`SecureStorage`** (almacenamiento cifrado del sistema operativo). Al abrir la app, si hay una sesión vigente, entra directo al Inicio.
- El menú lateral muestra u oculta opciones según el rol, pero es **solo comodidad**: la seguridad real la aplica la API (responde 403).
- En el login, un 401 significa "contraseña incorrecta" y se muestra en la misma pantalla; en el resto de la app significa "sesión vencida".

### 12.6 Pantallas por módulo

| Módulo | Pantallas | Detalles |
| --- | --- | --- |
| Inicio | Login · Inicio | Inicio con kilos totales, lotes, lotes en riesgo, notificaciones pendientes (Jefe y Secretaria) y las 6 ubicaciones; tocar una ubicación abre sus lotes |
| Productos | Lista · Registrar / Editar lote | Lotes **agrupados**: un lote repartido en varias ubicaciones se ve como una tarjeta con una línea por ubicación. El tipo de lote cambia los campos (código y caducidad de etiqueta, vida útil en meses). Desde Editar se puede trasladar o eliminar |
| Traslados | Bitácora · Nuevo traslado | Bitácora con búsqueda, fechas y **scroll infinito**. El traslado elige origen en dos pasos (ubicación → lote), con botón "Todo" y vista previa |
| Clientes | Lista · Formulario · **Mapa de clientes** | El Empleado ve los clientes en solo lectura, pero puede registrar uno nuevo |
| Pedidos | Lista · Detalle · Armar / Modificar | Búsqueda por número (`PE-12`, `12`) o cliente. Las líneas se agregan una por una; los lotes se ordenan por **el que vence primero (FEFO)** y se ocultan los que vencen antes de la fecha de entrega |
| Viajes | Lista · Detalle · Programar / Modificar · **Mis entregas** · **Bitácora de entregas** | Barra de avance de entregas; el encargado (o el Jefe) inicia el viaje y marca cada entrega; desde Mis entregas el empleado puede **llamar** al cliente |
| Notificaciones | Pendientes / Atendidas | Marcar como atendida; botón **Revisar** para el Jefe |
| Administración | Usuarios · Formulario de usuario · Configuración | Solo el Jefe; la cuenta del Jefe no se edita desde la app; "Desactivar" no se puede revertir desde la app |

### 12.7 Mensajes y confirmaciones

Todos los mensajes de la app pasan por `INavegacionService` (`MostrarMensajeAsync` y `ConfirmarAsync`), que los muestra con **`DialogoPopup`**, un Popup del **CommunityToolkit.Maui** con el diseño de Sicofri, en vez del cuadro estándar de Android o Windows.

| Tipo (`TipoDialogo`) | Ícono | Uso |
| --- | --- | --- |
| `Exito` (por defecto) | ✓ verde | "Lote registrado", "Pedido armado"... |
| `Error` | ✕ rojo claro | Errores de la API y sesión vencida |
| `Informacion` | i celeste | "¿Olvidó su contraseña?", "Llamar al cliente" |
| `Pregunta` | ? celeste | Iniciar viaje, confirmar entrega, cerrar sesión |
| `Peligro` | papelera roja, botón rojo | Eliminar, cancelar o desactivar (acciones que no se deshacen) |

- Los cuadros **no se cierran tocando afuera**: una confirmación nunca queda respondida por accidente.
- El Popup es una página modal: al cerrarse, la pantalla de atrás vuelve a ejecutar `OnAppearing`. `NavegacionService.HayDialogoAbierto` le avisa a `ViewModelBase` que omita esa recarga; si no, la acción recién confirmada se descartaba (error encontrado y corregido en el Diseño 9).

---

## 13. Notificaciones push de punta a punta

### 13.1 Cómo funciona

```
 1. El Jefe inicia sesión en el celular
 2. La app pide permiso para mostrar notificaciones (Android 13 o superior)
 3. La app le pide a Firebase el token de ese celular
 4. La app envía el token a la API: PUT /api/auth/dispositivo
 5. Todos los días a las 6:00 a. m. (o al arrancar la API, o con "Revisar"):
    RevisorCaducidadWorker encuentra lotes en riesgo → crea una notificación por lote nuevo
    → Firebase envía UN aviso al celular del Jefe ("3 productos próximos a caducar")
 6. Al cerrar sesión, la app envía token = null → ese celular deja de recibir avisos
```

**Decisiones de diseño:**

- **Solo el Jefe registra su celular**, porque la API solo le envía avisos a él. Pedirle el permiso a un empleado sería molestarlo sin motivo.
- **Solo Android toca el token.** La API guarda un token por usuario: si el Jefe cerrara sesión en Windows y la app enviara `null`, borraría el token del celular. Por eso Windows no lo registra ni lo borra (`#if ANDROID` en `PushService`).
- **Si algo falla, la app sigue funcionando.** Si Firebase no responde o el usuario niega el permiso, no llegan avisos, pero el login y todo lo demás funcionan normal. Los errores solo se escriben en la ventana Salida para el desarrollador.
- **Un aviso por lote, una sola vez.** Un lote que ya tiene notificación no genera avisos repetidos día tras día.
- **El aviso se ve con la app cerrada o en segundo plano.** Con la app abierta, Android no muestra este tipo de mensaje de Firebase (comportamiento normal); el Jefe igual ve el contador en el Inicio.
- Un lote registrado durante el día ya en riesgo genera el aviso **a las 6:00 a. m. del día siguiente**, salvo que el Jefe use **Revisar** (en Notificaciones o en Configuración).

### 13.2 Configuración de Firebase en la app

1. En la consola de Firebase (proyecto *Sicofri Calimar*): **Configuración del proyecto → General → Tus apps → Agregar app → Android**.
2. Nombre del paquete: **`com.calimar.sicofri`** (exactamente el `ApplicationId` del `.csproj`). Los pasos de Gradle que muestra Firebase se saltan: son para apps en Java o Kotlin.
3. Descargar **`google-services.json`** y copiarlo a `Sicofri.App/Platforms/Android/google-services.json`.

> `google-services.json` **no está en el repositorio** (`.gitignore`). Quien clone el proyecto tiene que descargar su copia desde Firebase. Antes de cada commit, revisar con `git status` que no aparezca.

### 13.3 Archivos involucrados

| Archivo | Qué hace |
| --- | --- |
| `Sicofri.App.csproj` | Paquete `Xamarin.Firebase.Messaging` y `GoogleServicesJson`, solo para Android |
| `Platforms/Android/AndroidManifest.xml` | Permiso `POST_NOTIFICATIONS` (y la consulta `DIAL` para el botón Llamar) |
| `Services/PushService.cs` | Pide el permiso, obtiene el token (`FirebaseMessaging.Instance.GetToken()`) y lo registra o borra en la API |
| `ViewModels/LoginViewModel.cs` | Registra el celular después de iniciar sesión, sin esperar (no frena el login) |
| `AppShell.xaml.cs` | Vuelve a registrar al abrir la app con sesión guardada (Firebase puede cambiar el token) y lo borra al cerrar sesión |
| API: `RevisorCaducidadWorker`, `NotificacionService`, `FirebaseNotificador` | Revisión diaria, creación de notificaciones y envío del aviso |

### 13.4 Probar los avisos

1. Iniciar sesión como Jefe **en el celular** y aceptar el permiso.
2. En Neon (SQL Editor): `SELECT nombre, rol, token_fcm FROM usuario WHERE rol = 'Jefe';` → `token_fcm` tiene un texto largo.
3. Registrar un lote empacado que venza en 2 días y dejar la app del celular en segundo plano.
4. Desde otra sesión de Jefe: **Notificaciones → Revisar**. El celular recibe *"Producto próximo a caducar"*.
5. Cerrar sesión en el celular: `token_fcm` queda en `NULL`.

---

## 14. Mapa de clientes

Pantalla **"Mapa de clientes"** (todos los roles): las 7 provincias de Costa Rica pintadas según la **cantidad de entregas** a sus clientes. Es un **mapa de coropletas**: cuanto más claro y brillante el azul, más entregas.

### 14.1 Origen del mapa (Fase I0)

- Base: un SVG de las provincias de Costa Rica de **MapSVG** (mapsvg.com). La app **no usa el archivo SVG**: las formas se convirtieron a coordenadas en `Helpers/MapaCostaRica.cs`.
- Conversión (hecha una sola vez con un script):
  1. Las rutas relativas del SVG se pasaron a **coordenadas absolutas** en un lienzo de 648 × 613.
  2. Se simplificaron con el algoritmo de **Douglas-Peucker**: de unos 3 100 puntos a unos 1 100, sin cambio visible y mucho más rápido de dibujar en un celular.
  3. Se quitaron las islas diminutas (Puntarenas conserva la tierra firme y las 3 islas más grandes del golfo de Nicoya).
  4. La Laguna de Arenal quedó aparte, para dibujarla como agua.
  5. El nombre de cada provincia va en un punto calculado donde **el texto entra completo** dentro de la forma.
- Cada provincia es un `ProvinciaMapa`: su valor del enum `Provincia`, el nombre, el punto de la etiqueta y sus **anillos** (polígonos `x0, y0, x1, y1, ...`).

### 14.2 La pantalla (Fase I1)

| Pieza | Qué hace |
| --- | --- |
| API `GET /api/clientes/por-provincia` | Devuelve **siempre** las 7 provincias, con sus clientes, la cantidad y el total de entregas |
| `MapaClientesViewModel` | Busca la provincia con más entregas y divide en tercios: 0 → apagado; 1, 2 y 3 → cada vez más claro. Arma la **leyenda con los rangos reales** (por ejemplo, 0 · 1–3 · 4–6 · 7–9) |
| `MapaDrawable` (`IDrawable`) | Dibuja en un `GraphicsView`: calcula una **escala** para que el mapa entre centrado en cualquier pantalla; dibuja provincias, laguna, el borde blanco de la seleccionada y los nombres |
| Toque | El evento `StartInteraction` da el punto tocado; `ProvinciaEn` hace la conversión inversa de la escala y prueba cada provincia con **punto en polígono** (*ray casting*: se cuentan los cruces de una línea imaginaria con el borde; si son impares, el punto está adentro) |
| Botones de provincia | Una fila desplazable que hace lo mismo que tocar el mapa; sirve para provincias angostas como Heredia |
| Lista de clientes | Los de la provincia elegida, ordenados por entregas; tocar uno abre su ficha |

- El ViewModel no conoce el `GraphicsView` (MVVM): avisa con el evento `MapaCambio` y la pantalla llama a `Invalidate()` para redibujar.
- No usa Google Maps ni mapas de internet: no requiere claves ni pagos y funciona igual en Windows y en Android.
- Crédito del mapa base visible en la pantalla: *"Mapa base: MapSVG (mapsvg.com)"*.

---

## 15. Diseño visual

### 15.1 Línea gráfica

- **Tema oscuro azul marino** en todas las pantallas, inspirado en el mar de Puntarenas. El **login** y el **Inicio** usan de fondo una foto aérea de Puntarenas Centro (donde está el local) con una capa azul en degradado.
- **Logo de Calimar en blanco** sobre fondo transparente (`logo_calimar_blanco.png`), generado a partir del logo original.
- **Tipografía:** Montserrat Bold para títulos y números destacados; Open Sans para el resto.
- **Íconos:** SVG propios de trazo simple (menú, campos, mensajes). MAUI los convierte a PNG al compilar, por eso en el XAML se escriben con `.png`.
- **Paleta** (`Resources/Styles/Colors.xaml`):

| Nombre | Color | Uso |
| --- | --- | --- |
| `Tertiary` | `#0B2A45` | Azul marino: barras, fondo base |
| `Primary` | `#0277BD` | Azul principal |
| `CelesteClaro` | `#9CCBEB` | Títulos de tarjetas, íconos, bordes |
| `TextoSuave` | `#A8C4D8` | Texto secundario |
| `Coral` | `#FF8A65` | Riesgo de caducidad, avisos, cerrar sesión |
| `AlertaClara` | `#EF9A9A` | Errores y vencidos |
| `ExitoClaro` | `#81C784` | Entregas y avance |

### 15.2 Estilos reutilizables (`Resources/Styles/Styles.xaml`)

| Estilo | Para qué |
| --- | --- |
| `PaginaOscura` | Fondo degradado de cada pantalla (`Style="{StaticResource PaginaOscura}"`) |
| `TarjetaOscura` | Tarjeta translúcida de las listas |
| `CampoOscuro` | Caja redondeada de cada campo |
| `EtiquetaCampo` / `EtiquetaOscura` | Títulos de campos y textos de resumen |
| `BotonPrincipal` · `BotonSecundario` · `BotonPeligro` · `BotonExito` | Azul = avanzar o guardar · Borde = acción secundaria · Rojo = eliminar o cancelar · Verde = confirmar una entrega |

**Controles "SinBorde"** (`Controls/`): `EntradaSinBorde`, `SelectorSinBorde`, `BusquedaSinBorde`, `FechaSinBorde` y `EditorSinBorde` son los controles normales de MAUI. `PersonalizacionControles` usa los **handlers** de MAUI para quitarles **solo a ellos** la línea de Android y el borde de Windows, porque el marco redondeado lo pone el `Border` con el estilo `CampoOscuro`. Los selectores llevan una flecha ⌄ y las fechas un ícono de calendario dibujados encima con `InputTransparent="True"`.

**Menú lateral:** azul marino con el logo, plantillas propias (`Shell.ItemTemplate` y `Shell.MenuItemTemplate`) con ícono por opción, la opción elegida resaltada con una barrita celeste, y "Cerrar sesión" en coral.

### 15.3 Fases del diseño

| Fase | Contenido |
| --- | --- |
| Diseño 1 | Login (foto, logo blanco, Montserrat, campos con íconos, ojo de la contraseña) y barra de estado |
| Diseño 2 | Inicio oscuro; barra superior azul marino con íconos ⟳ y + en todas las pantallas |
| Diseño 3 | Menú lateral con íconos; estilos oscuros reutilizables; Productos |
| Diseño 4 | Registrar / Editar lote |
| Diseño 5 | Mensajes y confirmaciones propios (`DialogoPopup`) |
| Diseño 6 | Traslados |
| Diseño 7 | Clientes y Mapa de clientes (colores del mapa para fondo oscuro) |
| Diseño 8 | Pedidos; buscador simétrico con lupa propia |
| Diseño 9 | Viajes, Mis entregas y Bitácora de entregas |
| Diseño 10 | Notificaciones, Usuarios y Configuración |

---

## 16. Pendientes y próximos pasos

### 16.1 Antes de la entrega (8/12/2026)

- **Limpiar los datos de prueba** en Neon (lotes, pedidos, viajes y clientes "Prueba") y volver la Configuración a **10 días**.
- Borrar `Views/PendientePage` (pantalla de relleno de las primeras fases) y el comentario suelto de `Models/EmpleadoSeleccionable.cs`.

### 16.2 Otros pendientes

- Proyecto **`Sicofri.Tests`** (xUnit) para las reglas críticas: cálculo de caducidad, traslados, descuento y devolución de kilos en pedidos.
- Reemplazar los métodos marcados como obsoletos: `GoogleCredential.FromJson`/`FromFile` y `MulticastMessage.Tokens` en la API, y `FirebaseMessaging.GetToken()` en la app. Hoy funcionan y solo generan advertencias.
- **Uso real en Calimar:** mover el hosting de Azure y Neon a una cuenta de la empresa (el crédito de Azure for Students se agota; ver 17.6) y **reemplazar la foto de fondo** por una propia o con licencia libre (la actual es de un fotógrafo y se usa solo con fines académicos).

### 16.3 Mejoras futuras (documentadas, no requeridas)

- Botón "Finalizar viaje" para registrar la hora de llegada del camión a Puntarenas.
- Reabrir una notificación si un lote agotado recupera kilos por una cancelación.
- Mostrar el aviso push también con la app abierta (hoy solo se ve con la app en segundo plano).
- Seguimiento GPS de los viajes (requiere permisos de ubicación en segundo plano y consentimiento de los empleados).

---

## 17. Despliegue en la nube

### 17.1 Arquitectura

```
App MAUI (Android)  ──HTTPS──▶  API en Azure App Service  ──SSL──▶  PostgreSQL en Neon
                                         │
                                         └──▶ Firebase Cloud Messaging (avisos al Jefe)
```

| Pieza | Servicio | Datos |
| --- | --- | --- |
| API | **Azure App Service** (suscripción *Azure for Students* de la UCR) | Grupo de recursos `sicofri-api-calimar_group`, aplicación `sicofri-api-calimar`, plan `sicofri-plan` (Linux, **B1**, región **West US**) |
| Base de datos | **Neon** (PostgreSQL, plan gratuito) | Proyecto `sicofri`, base `sicofri`, región este de EE. UU. |
| Notificaciones | **Firebase** | Proyecto *Sicofri Calimar* |

- **URL de la API:** `https://sicofri-api-calimar.azurewebsites.net`
- **Swagger:** `https://sicofri-api-calimar.azurewebsites.net/swagger`

El plan **B1** tiene la opción *Siempre activo*, necesaria para que el revisor de caducidades corra todos los días a las 6:00 a. m. Su costo se descuenta del crédito de Azure for Students.

### 17.2 Variables de entorno de la API

Se configuran en el portal de Azure: `sicofri-api-calimar` → **Configuración → Variables de entorno → Configuración de la aplicación**. En Azure, la jerarquía de configuración se escribe con **doble guion bajo** (`Jwt__Clave` equivale a `Jwt:Clave`).

| Nombre | Contenido |
| --- | --- |
| `ConnectionStrings__SicofriDb` | Cadena de conexión de Neon en formato .NET, en una sola línea y **sin comillas**: `Host=...;Database=sicofri;Username=...;Password=...;SSL Mode=Require;Channel Binding=Require` |
| `Jwt__Clave` | Clave JWT de producción (distinta a la de desarrollo) |
| `JefeInicial__Contrasena` | Contraseña del Jefe en producción (mínimo 8 caracteres) |
| `Firebase__CredencialesBase64` | Llave de Firebase convertida a Base64 |
| `HabilitarSwagger` | `true` para tener Swagger en producción; `false` para ocultarlo |

> Los valores reales **no están en este repositorio**. Se entregan en persona o por un medio privado. Nunca subirlos a GitHub ni enviarlos por grupos de chat.

Comprobar los nombres sin mostrar los valores (Cloud Shell):

```
az webapp config appsettings list --resource-group sicofri-api-calimar_group --name sicofri-api-calimar --query "[].name" -o tsv
```

Convertir la llave de Firebase a Base64 (PowerShell de Windows; se copia al portapapeles):

```powershell
[Convert]::ToBase64String([IO.File]::ReadAllBytes("C:\Proyectos\Secretos\sicofri-firebase.json")) | Set-Clipboard
```

### 17.3 Publicar una nueva versión de la API

Desde Visual Studio, con una cuenta que tenga acceso al grupo de recursos:

1. Clic derecho en `Sicofri.API` → **Publicar**.
2. Si el perfil ya existe (`Properties/PublishProfiles/`), solo presionar **Publicar**. Si no: **Azure → Azure App Service (Linux)** → suscripción *Azure for Students* → `sicofri-api-calimar` → Finalizar → Publicar.
3. En la ventana Salida debe aparecer `La implementación de ZIP se realizó correctamente.`

Al final, Visual Studio puede mostrar el error *"No se puede actualizar la configuración web de App Service..."*. **Se puede ignorar**: el código sí se publicó. El comando de inicio ya está configurado en Azure (`dotnet Sicofri.API.dll`).

### 17.4 Migraciones en producción

Las migraciones **no se aplican solas** al publicar. Cuando se agrega una migración nueva, se aplica a Neon **antes** de publicar la API que la necesita, desde la Consola del Administrador de paquetes:

```
Update-Database -Connection "CADENA_DE_NEON"
```

Esto no modifica la base local. Comprobar en el **SQL Editor** de Neon:

```sql
SELECT "MigrationId" FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
```

El usuario `jefe` **no lo crea la migración**: lo crea la API la primera vez que arranca con la base vacía, usando `JefeInicial__Contrasena`.

### 17.5 Ver los registros de la API

En **Cloud Shell** (portal de Azure, ícono `>_`):

```
az webapp log tail --resource-group sicofri-api-calimar_group --name sicofri-api-calimar
```

Al arrancar bien deben aparecer `Firebase inicializado correctamente.`, la revisión de caducidades y `Próxima revisión de caducidades en X horas`. Salir con `Ctrl + C`.

Si la API se cae al arrancar, el error completo queda en el archivo más reciente terminado en `_default_docker.log`, que se puede abrir en el navegador:

```
https://sicofri-api-calimar.scm.azurewebsites.net/api/logs/docker
```

Buscar `Unhandled exception` dentro del archivo.

Otros comandos útiles:

```
az webapp restart --resource-group sicofri-api-calimar_group --name sicofri-api-calimar
az webapp show --resource-group sicofri-api-calimar_group --name sicofri-api-calimar --query state
```

### 17.6 Reglas de la suscripción de la UCR

La suscripción *Azure for Students* de la UCR tiene restricciones que hay que respetar al crear cualquier recurso nuevo:

**Regiones permitidas** (pueden variar por cuenta; consultar con el comando de abajo): `westus`, `northcentralus`, `brazilsouth`, `spaincentral`, `belgiumcentral`. Además, el plan B1 solo tuvo **cuota** en `westus`.

```
az policy assignment list --disable-scope-strict-match --query "[].{nombre:displayName, parametros:parameters}" -o json
```

**Etiquetas obligatorias** en todo recurso (si falta una, Azure rechaza la creación):

| Etiqueta | Valor usado |
| --- | --- |
| `Proyecto` | `Sicofri` |
| `UnidadOrganizacional` | `Sede Del Pacifico` |
| `CentroCostos` | `IF-6100` |
| `ClasificacionDatos` | `Interno` |
| `Entorno` | `Produccion` |
| `FechaCreacion` | `2026-11-27` |
| `Responsable` | `Anthony Obregon` |

Crear recursos con **comandos de una sola línea** en Cloud Shell es más confiable que el formulario del portal, que borra las etiquetas al cambiar la región. Así se crearon el plan y la aplicación:

```
az appservice plan create --resource-group sicofri-api-calimar_group --name sicofri-plan --location westus --is-linux --sku B1 --tags Proyecto=Sicofri "UnidadOrganizacional=Sede Del Pacifico" CentroCostos=IF-6100 ClasificacionDatos=Interno Entorno=Produccion FechaCreacion=2026-11-27 "Responsable=Anthony Obregon"

az webapp create --resource-group sicofri-api-calimar_group --plan sicofri-plan --name sicofri-api-calimar --runtime "DOTNETCORE:10.0" --tags Proyecto=Sicofri "UnidadOrganizacional=Sede Del Pacifico" CentroCostos=IF-6100 ClasificacionDatos=Interno Entorno=Produccion FechaCreacion=2026-11-27 "Responsable=Anthony Obregon"

az webapp config set --resource-group sicofri-api-calimar_group --name sicofri-api-calimar --linux-fx-version "DOTNETCORE|10.0" --always-on true --startup-file "dotnet Sicofri.API.dll"

az webapp update --resource-group sicofri-api-calimar_group --name sicofri-api-calimar --https-only true

az webapp log config --resource-group sicofri-api-calimar_group --name sicofri-api-calimar --docker-container-logging filesystem
```

> El Cloud Shell de la cuenta abre en **PowerShell**: los comandos deben ir en **una sola línea** (la barra `\` para continuar líneas es de Bash y no funciona ahí).

### 17.7 Acceso para otros integrantes

- **Azure:** grupo de recursos `sicofri-api-calimar_group` → **Control de acceso (IAM)** → Agregar asignación de roles → **Colaborador** → correo de la UCR del integrante.
- **Neon:** en la consola de Neon, invitar al integrante al proyecto, o entregarle la cadena de conexión por un medio privado.
- **Firebase:** Configuración del proyecto → Usuarios y permisos → Agregar miembro (rol *Editor*).

---

## 18. Solución de problemas comunes

| Síntoma | Causa | Solución |
| --- | --- | --- |
| `Failed to connect to 127.0.0.1:5432` | PostgreSQL no está corriendo o no está instalado | `services.msc` → iniciar `postgresql-x64-18` |
| `password authentication failed` | Contraseña incorrecta en los secretos | Revisar `ConnectionStrings:SicofriDb` |
| `no existe la columna ...` (error 500) | Falta aplicar una migración | `Update-Database` |
| `Falta la cadena de conexión 'SicofriDb'` | Secretos sin configurar o JSON mal escrito | Revisar comas, llaves y comillas en `secrets.json` |
| `La clave 'Jwt:Clave' falta o es muy corta` | Clave JWT de menos de 32 caracteres | Generar una nueva (sección 4) |
| `Firebase no está configurado...` | Ruta incorrecta o extensión oculta (`.json.json`) | Mostrar extensiones y revisar la ruta |
| 401 *"El token está mal formado"* | Se copió el token con comillas o con `",` | Copiar solo el texto del token |
| 401 *"...su firma no coincide"* | Token viejo o se cambió la clave JWT | Iniciar sesión de nuevo |
| `CS0104 referencia ambigua` | Dos clases con el mismo nombre en carpetas distintas | Borrar la clase duplicada (ej. un `Service` dentro de `Repositories`) |
| `CS0311` en `Program.cs` | La clase no declara su interfaz | Debe decir `public class X : IX` |
| Errores raros de archivos bloqueados | Proyecto dentro de OneDrive | Moverlo a `C:\Proyectos` |
| Swagger no se abre solo | `launchBrowser` desactivado | En `launchSettings.json`: `"launchBrowser": true`, `"launchUrl": "swagger"` |
| Un filtro de Swagger pide números en vez de nombres | Falta configurar los enums para OpenAPI | Ya resuelto con `ConfigureHttpJsonOptions` en `Program.cs` |
| Azure: *"Resource ... was disallowed by Azure ... best available regions"* | Región no permitida por la suscripción | Usar una de las regiones de la sección 17.6 |
| Azure: *"La directiva no permitió el recurso ... Tag obligatoria"* | Faltan etiquetas de la UCR | Agregar las 7 etiquetas (sección 17.6) a **todos** los recursos |
| Azure: *"Operation cannot be completed without additional quota"* | Sin cuota para ese plan en esa región | Probar otra región permitida, usar el plan F1, o pedir cuota en `aka.ms/azure-quota` |
| Cloud Shell: *"Missing expression after unary operator '--'"* | Comando de Bash con `\` en PowerShell | Escribir el comando en una sola línea |
| `503 Service Unavailable` en la API publicada | La API se cae al arrancar | Revisar `_default_docker.log` (sección 17.5) y buscar `Unhandled exception` |
| *"Format of the initialization string does not conform to specification"* | La cadena de Neon en Azure tiene comillas, espacios o texto de más | Editar `ConnectionStrings__SicofriDb`: una sola línea, sin comillas |
| Visual Studio: *"No se puede actualizar la configuración web de App Service"* al publicar | Visual Studio no pudo ajustar el comando de inicio | Ignorar si dice *"La implementación de ZIP se realizó correctamente"* |
| `Could not find file ... sicofri-firebase.json` al generar el Base64 | El archivo tiene doble extensión | Usar el nombre real (`sicofri-firebase.json.json`) o renombrarlo con las extensiones visibles |
| App: `MAUIR0001 ... Falta el elemento raíz` | Un archivo `.svg` de `Resources/Images` quedó **vacío** (Visual Studio lo abre como imagen y no guarda lo pegado) | Crear los SVG con el comando de PowerShell `Set-Content` y revisar que el tamaño no sea 0 |
| App: `Invalid resource name` al compilar para Android | Una imagen con mayúsculas, espacios o guiones en el nombre | Solo minúsculas, números y `_` (ej. `fondo_login.jpg`) |
| App: `NETSDK1147` (falta la carga de trabajo `wasm-tools`) | Cargas de trabajo de MAUI incompletas | `dotnet workload restore --project ...\Sicofri.App\Sicofri.App.csproj` |
| App: `minSdk ... cannot be smaller than 23/24` | Firebase exige Android más nuevo | `SupportedOSPlatformVersion` de Android en **24** |
| App: `JAVA0000 ... FragmentKt is defined multiple times` | Versiones de AndroidX distintas entre Firebase y MAUI | Fijar los paquetes `Xamarin.AndroidX.*` del `.csproj` (sección 12.2) |
| App: `APT2260 attribute ... not found` | Restos de una compilación anterior | Cerrar Visual Studio y borrar `bin` y `obj` de `Sicofri.App` |
| App: no compila para Android por `google-services.json` | El archivo no está (no se sube a Git) | Descargarlo de Firebase (sección 13.2) |
| App: no llega el aviso push | La app está abierta en pantalla, no se aceptó el permiso o el token no se guardó | Dejar la app en segundo plano; revisar `token_fcm` en Neon; volver a iniciar sesión como Jefe |
| App: un archivo XAML se ve en blanco y no deja editar | Caché del editor de Visual Studio | Cerrar Visual Studio, borrar la carpeta oculta `.vs` de la solución y volver a abrir |
| App: el botón "Llamar" no hace nada en Windows | Windows no tiene marcador telefónico | Es normal: en Windows se muestra el número en un cuadro |

---

## 19. Créditos y licencias

| Recurso | Autor / fuente | Licencia / uso |
| --- | --- | --- |
| Mapa base de las provincias | MapSVG (mapsvg.com) | Crédito visible en la pantalla del mapa |
| Fuente Montserrat | Julieta Ulanovsky y colaboradores (Google Fonts) | SIL Open Font License 1.1 |
| Fuente Open Sans | Google Fonts (incluida en la plantilla de MAUI) | SIL Open Font License 1.1 |
| CommunityToolkit.Mvvm y CommunityToolkit.Maui | .NET Foundation / Microsoft | MIT |
| Íconos de la app | Hechos para el proyecto | Propios |
| Logo de Calimar | Pescadería Calimar | Propiedad de la empresa; usado para su propia aplicación |
| Foto de fondo (Puntarenas Centro) | Fotografía de terceros | Uso académico; reemplazar antes del uso comercial (sección 16.2) |

---

**Equipo:** Nikole Arias Zamora · Sara Benavides Murillo · Maureen Madrigal Rojas · Madelyn Medina Hernández · Anthony Yahir Obregón Antón · Emmanuel Solórzano Elizondo

**Profesora:** Mag. Karol Sugeil Sánchez Pérez
