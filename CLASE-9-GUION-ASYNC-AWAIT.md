# Clase 9 — Migración a async/await en .NET 10

Guion operativo de 60 minutos para mostrar la migración del dominio de facturación desde el legacy .NET Framework 4.8 + EF6 hacia el monolito modular .NET 10 + EF Core.

## Punto de partida comprobado

| Referencia | Commit | Uso |
|---|---|---|
| Legacy de comportamiento | `0772704b68562b465d5bbd12c7ca9a7b1baec82e` (`origin/modulo-3-arquitectura`) | Código síncrono real que se abre primero. |
| Base moderna | `449faeb3b012b970cd3ce180c5e20becbdd84150` (`clase-7-monolito-modular`) | Monolito modular ejecutable; ya tenía la migración async de lectura, guardado y worker. |
| Rama inicial | `clase-9-async-inicio` | Base moderna sin la mejora nueva de esta clase; conserva `legacy/`. |
| Rama terminada | `clase-9-async-await` | Código final, streaming, pruebas, HTTP y este guion. |

La base modular contiene `modern/src/` con Clientes, Productos, Facturación y Usuarios. Facturación sólo referencia los contratos públicos de Clientes y Productos. Cada módulo tiene su propio `DbContext`, por lo que las consultas de catálogo sí pueden solaparse.

`CLASE-7-GUION-MIGRACION.md` no está presente en el checkout. El PDF de clase 9 está disponible como adjunto, pero esta máquina no tiene un conversor de texto PDF instalado; las rutas y métodos de este guion se basan en el código comprobado del repositorio, no en suposiciones.

## Qué se prepara antes de la hora

| Soporte | Ruta | Estado |
|---|---|---|
| SDK y paquetes | `global.json`, `modern/Directory.Packages.props` | SDK `10.0.403`; EF Core y ASP.NET `10.0.15`. |
| Solución | `modern/Facturacion.Modern.slnx` | Restaurar y compilar antes de la clase. |
| Persistencia | `modern/src/BuildingBlocks/Facturacion.BuildingBlocks.Infrastructure/Persistencia/PersistenciaModulosExtensions.cs` | InMemory por defecto; SQL Server opcional con configuración existente. |
| Datos demo | `modern/src/Modules/*/*Module.cs` | Clientes, productos, usuarios y tres facturas demo. |
| API | `modern/src/Facturacion.Api/Program.cs`, `appsettings.json` | URL de ejemplo `http://localhost:5246`. |
| Autenticación | `modern/src/Modules/Usuarios/` | Usuario `admin`, password didáctica definida por `UsuariosModule.PasswordDemoAdmin`. |
| Contratos ya async | `IRepositorioFacturas`, `IConsultaClientes`, `IConsultaProductos` | Se leen y explican; no se presentan como código nuevo. |
| Worker ya migrado | `ResumenPendientesWorker.cs` | Se compara con el Timer legacy; no se agrega otro worker. |

La preparación no elimina métodos ni vuelve síncrona la solución moderna. La rama inicial puede compilar. Durante el pegado se reemplazan archivos completos de la rama final, nunca fragmentos ni TODOs.

## Archivos que se pegan en vivo

Fuente: `clase-9-async-await`; destino: `clase-9-async-inicio`.

| Minutos | Acción | Archivo completo | Motivo |
|---|---|---|---|
| 5–11 | Reemplazar | `modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/Domain/IRepositorioFacturas.cs` | Contrato async y contrato de streaming. |
| 11–17 | Reemplazar | `.../Infrastructure/PersistenciaFacturas.cs` | APIs EF Core async, transacción y proyección enumerable. |
| 17–25 | Reemplazar | `.../Application/ServicioFacturacion.cs` | Async all the way, cancelación y `Task.WhenAll`. |
| 25–33 | Reemplazar | `.../Presentation/FacturasController.cs` | Propagación de token y endpoint NDJSON. |
| 33–41 | Reemplazar | `modern/src/Facturacion.Api/Facturacion.Api.http` | Peticiones reproducibles. |
| 41–52 | Reemplazar | `modern/tests/Facturacion.Tests/IntegracionMonolitoModularTests.cs` | Comprobaciones focalizadas del recorrido HTTP. |
| 52–56 | Sólo recorrer | `.../Infrastructure/ResumenPendientesWorker.cs` | `PeriodicTimer` y scope por iteración ya migrados. |
| 56–60 | Ejecutar | solución moderna y peticiones HTTP | Compilación y comprobación final. |

Las rutas abreviadas son relativas a `modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/`.

## Correspondencia legacy → moderno

| Legacy real | Moderno | Conservación o mejora |
|---|---|---|
| `legacy/legacyGestionDeFacturacion.web/Controllers/FacturasController.cs`: `Index` | `FacturasController.Consultar` | Filtros por cliente/estado; MVC/EF6 pasa a API/EF Core async. |
| El mismo controller: `Create` + `PrepararFormulario` | `FacturasController.Crear`, `ServicioFacturacion.CrearAsync`, `ObtenerCatalogoFormularioAsync` | Reglas, tasa, totales y catálogo; se agrega cancelación y concurrencia segura. |
| `legacy/FacturacionLegacy.Datos/FacturacionOperaciones.cs`: `Crear` | `RepositorioFacturasEf.CrearConNumeroCorrelativoAsync` + `ServicioFacturacion.CrearAsync` | Correlativo, transacción serializable, detalles y atomicidad. |
| `FacturacionOperaciones.Consultar` / `Obtener` | `ConsultarAsync` / `ObtenerPorIdAsync` | Proyección y materialización async; el cálculo en memoria sigue síncrono. |
| `FacturasController.Reportes` | `ReportePorEstadoAsync` | Mismo agrupamiento y totales; consulta EF Core esperable. |
| `legacy/FacturacionLegacy.WindowsService/ResumenPendientes.cs`: Timer + `ContarPendientes` | `ResumenPendientesWorker.ExecuteAsync` + `PeriodicTimer` | Scope por iteración, token y apagado ordenado; ya estaba en la base. |
| Reporte/listado materializado legacy | `GET /api/facturas/exportar.ndjson` | Mejora nueva: proyección mínima, `IAsyncEnumerable` y una factura por línea. |

## Recorrido minuto a minuto

### 0–5 — Ubicar el I/O síncrono

**Abrir:** commit legacy `0772704b`, `FacturasController.cs` y `FacturacionOperaciones.cs`.

**Mostrar:** `ToList`, `Any`, `ToDictionary`, `Single`, `SaveChanges`, `ExecuteSqlCommand` y `BeginTransaction`.

**Decir:** EF6 ejecuta I/O bloqueante en cada llamada. El I/O pasa a `Task`/`Task<T>`; validaciones, cálculos y mapeos permanecen síncronos. `await` no crea un hilo nuevo ni garantiza cambiar de hilo: permite devolver el control mientras el proveedor espera.

**Pregunta:** “¿`async` hace que el cálculo de impuestos use otro hilo?” Respuesta: no; el cálculo es CPU y sigue síncrono.

### 5–17 — Contrato, persistencia y guardado atómico

**Abrir:** contrato legacy y moderno.

**Pegar y mostrar:** `Domain/IRepositorioFacturas.cs`, luego `Infrastructure/PersistenciaFacturas.cs`.

**Señalar:** `ToListAsync`, `SingleOrDefaultAsync`, `CountAsync`, `SaveChangesAsync`, `BeginTransactionAsync`, `CommitAsync` y el token. La rama final conserva el correlativo y el aislamiento serializable. `Factura.Crear` calcula en memoria. `Task.FromResult` sólo queda en el callback legítimo que construye el agregado después de obtener el número; no simula I/O.

**Recursos vivos:** el mismo `FacturasDbContext` y la transacción viven hasta `CommitAsync`. Si hay cancelación antes del commit, no debe quedar una factura parcial. Cancelar es cooperativo y no revierte un commit terminado.

**Pregunta:** “¿Puedo lanzar en paralelo `AddAsync` y `SaveChangesAsync`?” Respuesta: no dentro de la misma unidad de trabajo; `DbContext` no es thread-safe.

### 17–33 — Servicio y controller

**Abrir:** `FacturasController.Create`, `Index` y `PrepararFormulario` legacy.

**Pegar y mostrar:** `Application/ServicioFacturacion.cs`, después `Presentation/FacturasController.cs`.

**Decir:** el controller moderno traduce HTTP y propaga `RequestAborted` mediante `CancellationToken`. El servicio conserva reglas, `Result`, estados y DTOs. `Task<T>` representa el resultado futuro. `ValueTask<T>` se explica como opción para APIs que suelen completar sincrónicamente, pero no se agrega una caché artificial.

En `ObtenerCatalogoFormularioAsync`, Clientes y Productos usan contextos independientes. Se inician las dos tareas, se espera `Task.WhenAll` y se leen los resultados.

**Pregunta:** “¿Qué diferencia hay entre la versión secuencial y esta?” Respuesta: la secuencial espera Clientes antes de iniciar Productos; la nueva solapa esperas independientes. No se promete una mejora fija: InMemory no demuestra latencia SQL.

### 33–41 — Concurrencia del catálogo

**Abrir:** `FacturasController.PrepararFormulario` legacy y `IConsultaClientes`/`IConsultaProductos`.

**Mostrar:** las dos asignaciones de tarea y `await Task.WhenAll`. Confirmar en `PersistenciaClientes.cs` y `PersistenciaProductos.cs` que cada contrato tiene su propio contexto y usa `ToListAsync`.

**Demostración:** `GET /api/facturas/formulario`; comprobar la misma tasa, clientes activos, productos activos y estados. No se crea una tarea por factura ni se consulta el mismo contexto en paralelo. Los errores llegan al `WhenAll`.

### 41–52 — Exportación NDJSON y `IAsyncEnumerable<T>`

**Abrir:** `FacturasController.Reportes` y `FacturacionOperaciones.Consultar` legacy, que materializan resultados.

**Pegar y mostrar:** `FacturaExportacionDto`, `IRepositorioFacturas.ExportarAsync` y `GET /api/facturas/exportar.ndjson`.

**Señalar:** `AsNoTracking`, proyección mínima, orden determinista, `yield return`, `[EnumeratorCancellation]`, `await foreach`, `SerializeAsync` y `FlushAsync`. El listado JSON existente no cambia.

La proyección no incluye `ClienteNombre`: Clientes vive en otro contexto y consultarlo durante el lector abierto produciría N+1 o requeriría materializar todo. El exportador entrega el identificador. Los filtros se validan antes de escribir la primera línea; después no se intenta reemplazar la respuesta por otro `ProblemDetails`.

**Pregunta:** “¿Dónde vive el DbContext mientras se enumeran las líneas?” Respuesta: el scope HTTP sigue vivo durante el `await foreach`; EF libera el enumerador al terminar o cancelar.

### 52–56 — Worker

**Abrir:** `legacy/FacturacionLegacy.WindowsService/ResumenPendientes.cs` y `modern/.../ResumenPendientesWorker.cs`.

**Mostrar:** `Timer` frente a `PeriodicTimer`, `WaitForNextTickAsync`, `CreateScope), `await servicio.ContarPendientesAsync(token)` y el filtro de `OperationCanceledException`.

**Decir:** el scope se crea dentro de cada iteración y vive hasta terminar el await. El apagado esperado se registra; los errores recuperables se registran por iteración. Esta pieza ya estaba migrada: se recorre, no se afirma que fue creada en esta clase.

### 56–60 — Verificación final

Ejecutar desde la raíz:

```bash
dotnet restore modern/Facturacion.Modern.slnx
dotnet build modern/Facturacion.Modern.slnx
dotnet test modern/Facturacion.Modern.slnx --no-build
dotnet run --project modern/src/Facturacion.Api/Facturacion.Api.csproj
```

Ejecutar las peticiones de `modern/src/Facturacion.Api/Facturacion.Api.http` en orden: estado, login, formulario, consulta filtrada, creación, detalle, reporte y exportación. Esperar `200` para consultas, `201` al crear, `409` al repetir una transición y `200` con `application/x-ndjson` para el exportador.

## Peticiones de demostración

1. `GET /` — informa `persistencia: InMemory`.
2. `POST /api/auth/login` con `admin` y `FACTURACION_ADMIN_PASSWORD`.
3. `GET /api/facturas/formulario` — catálogo activo, tasa `0.21` y tres estados.
4. `GET /api/facturas?estado=PENDIENTE` — listado filtrado.
5. `POST /api/facturas` con cliente `1`, producto `1` cantidad `2` y producto `2` cantidad `1` — factura pendiente con subtotal `400.00`, impuesto `84.00` y total `484.00` para los datos demo.
6. `GET /api/facturas/exportar.ndjson?estado=PENDIENTE` — una línea JSON por factura.
7. `GET /api/facturas/reportes` — agrupamiento por estado.
8. `GET /api/facturas/pendientes` — conteo que también usa el worker.

Para SQL Server, cambiar sólo `Persistencia:Proveedor` a `SqlServer` y usar `ConnectionStrings:FacturacionDb`. InMemory prueba flujo y forma de respuesta, pero no latencia de red, cancelación SQL ni rendimiento relacional. El legacy .NET Framework 4.8 se verifica por inspección si no está disponible MSBuild/Windows.

## Reconstrucción del pegado

Crear un worktree temporal desde `clase-9-async-inicio`, copiar los archivos completos de `clase-9-async-await` en el orden de la tabla y ejecutar restore/build/test. El resultado debe coincidir con la rama terminada. No se usan comandos Git durante la demostración frente a los asistentes; sólo en la preparación docente.

## Conceptos que deben quedar explícitos

- `async/await` evita bloquear hilos durante I/O; no crea hilos ni promete un número de usuarios o una velocidad exacta.
- Bloquear con `.Result` o `.Wait()` puede retener hilos y agotar recursos bajo carga; no se presenta como deadlock inevitable en ASP.NET Core.
- `async void`, fire-and-forget y `Task.Run` para envolver consultas no forman parte del camino ejecutable.
- `RequestAborted` solicita cancelación cooperativa; el proveedor puede tener limitaciones y no se promete abortar SQL instantáneamente.
- `ConfigureAwait(false)` no se agrega mecánicamente en código ASP.NET Core.
- `Task.WhenAll` sirve para I/O independiente; no habilita concurrencia sobre el mismo `DbContext`.
Las rutas abreviadas son relativas a `modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/`.

## Libreto literal de copiado

La regla de la clase es: se copia el archivo moderno completo desde la rama
terminada hacia la misma ruta de la rama inicial. No se copian fragmentos y no
se escribe código en vivo.

Antes de comenzar, tener dos ventanas del editor abiertas:

1. Ventana izquierda: checkout de `clase-9-async-inicio`.
2. Ventana derecha: checkout de `clase-9-async-await`.

En cada bloque:

1. Abrir en la izquierda el archivo legacy y mostrar el método síncrono real.
2. Abrir en la derecha el archivo moderno terminado.
3. Copiar el archivo completo, desde la primera línea hasta la última.
4. Reemplazar en la izquierda el archivo de la misma ruta.
5. Guardar y señalar los cambios técnicos.
6. Compilar sólo en los checkpoints; no ejecutar Git ni cambiar de rama durante
   el pegado.

### Copiado 1 — Contrato de persistencia

**Origen:** rama `clase-9-async-await`.

**Copiar completo:**

`modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/Domain/IRepositorioFacturas.cs`

**Pegar en:** la misma ruta de `clase-9-async-inicio`.

**Abrir antes:** `legacy/FacturacionLegacy.Datos/FacturacionOperaciones.cs`,
métodos `Crear`, `Consultar`, `Obtener` y `ContarPendientes`.

**Señalar después:** `Task<Factura?> ObtenerPorIdAsync`,
`Task<IReadOnlyList<Factura>> ConsultarAsync`,
`Task<int> ContarPendientesAsync`, `GuardarCambiosAsync` y
`IAsyncEnumerable<FacturaExportacionDto> ExportarAsync`.

**Decir:** “Cambiar el nombre a Async no crea asincronía. El consumidor debe
esperar el `Task` y la implementación debe llamar una API que realmente
espere I/O. `Task<T>` representa una operación que producirá un valor;
`Task` representa una operación que sólo debe terminar.”

No compilar todavía si todavía falta la implementación. El contrato declara
consumidores que el archivo anterior no conoce.

### Copiado 2 — Persistencia EF Core

**Origen:** rama `clase-9-async-await`.

**Copiar completo:**

`modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/Infrastructure/PersistenciaFacturas.cs`

**Pegar en:** la misma ruta de `clase-9-async-inicio`.

**Abrir antes:** las llamadas EF6 de `FacturacionOperaciones.Crear`:
`BeginTransaction`, `Any`, `Where`, `ToDictionary`, `SqlQuery`,
`Add`, `SaveChanges` y `Commit`.

**Mostrar esta tabla:**

| EF6 síncrono | EF Core async | Espera |
|---|---|---|
| `SingleOrDefault()` | `SingleOrDefaultAsync(token)` | Lectura de una factura. |
| `ToList()` | `ToListAsync(token)` | Materialización. |
| `Count()` | `CountAsync(token)` | Conteo en la base. |
| `BeginTransaction()` | `BeginTransactionAsync(token)` | Apertura de transacción. |
| `SaveChanges()` | `SaveChangesAsync(token)` | Escritura. |
| `Commit()` | `CommitAsync(token)` | Confirmación. |

**Decir:** “El `await` no transforma una consulta síncrona en asíncrona. La
operación deja de bloquear cuando el proveedor ofrece la API async y toda la
cadena la espera. `AsNoTracking` optimiza lectura; no es asincronía.”

**Decir sobre la transacción:** “El correlativo, la cabecera y los detalles
son una sola unidad. No paralelizamos escrituras sobre el mismo contexto. Si
la cancelación llega antes del commit, la transacción puede abortarse; si el
commit ya terminó, cancelar no lo deshace.”

**Checkpoint:** copiar primero contrato y después persistencia; ejecutar
`dotnet build modern/Facturacion.Modern.slnx`. La compilación debe pasar
antes de continuar con el servicio.

### Copiado 3 — Servicio de aplicación

**Origen:** rama `clase-9-async-await`.

**Copiar completo:**

`modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/Application/ServicioFacturacion.cs`

**Pegar en:** la misma ruta de `clase-9-async-inicio`.

**Abrir antes:** `FacturasController.cs` legacy, métodos `Index`, `Create`,
`Emitir`, `Anular`, `Reportes` y `PrepararFormulario`.

**Recorrer después de pegar:**

1. `ConsultarAsync`: valida filtros, espera la consulta y arma DTOs.
2. `ObtenerPorIdAsync`: espera factura y completa el detalle.
3. `CrearAsync`: valida en memoria, consulta dependencias, calcula y consume
   el correlativo sólo después de validar.
4. `EmitirAsync` y `AnularAsync`: espera lectura, ejecuta transición
   síncrona de dominio y espera guardado.
5. `ReportePorEstadoAsync` y `ContarPendientesAsync`: devuelven el Task
   directamente porque no tienen recursos locales ni manejo especial.
6. `ObtenerCatalogoFormularioAsync`: inicia Clientes y Productos antes de
   esperar ambas.
7. `ExportarAsync`: mantiene la enumeración diferida hasta el controller.

**Teoría para decir:** “Una función `async Task<T>` es una máquina de estados.
Ejecuta hasta un `await` incompleto, guarda el estado y devuelve un
`Task<T>`. El hilo queda disponible mientras espera I/O. Cuando termina,
continúa y produce `T`. Si la tarea ya terminó, puede continuar sin
suspenderse: async no significa cambiar de hilo.”

**Mostrar como anti-ejemplos, sin pegarlos:**

```csharp
var resultado = tarea.Result; // bloquea
tarea.Wait();                 // bloquea
Task.Run(() => consultaSíncrona()); // mueve el bloqueo, no lo elimina
```

“Bloquear puede agotar hilos bajo carga. `Task.Run` no convierte una consulta
EF síncrona en I/O asíncrono. Tampoco convertimos cálculos de impuestos,
validaciones o mapeos en async.”

### Copiado 4 — Controller y streaming

**Origen:** rama `clase-9-async-await`.

**Copiar completo:**

`modern/src/Modules/Facturacion/Facturacion.Modules.Facturacion/Presentation/FacturasController.cs`

**Pegar en:** la misma ruta de `clase-9-async-inicio`.

**Abrir antes:** el controller legacy y señalar `db` creado directamente,
`PrepararFormulario`, `Reportes` materializado y captura de
`ArgumentException`.

**Señalar después:** `CancellationToken`, `RequestAborted`,
`Task.WhenAll`, `Response.ContentType`, `await foreach`,
`WithCancellation`, `SerializeAsync` y `FlushAsync`.

**Decir:** “El controller traduce HTTP y delega. El token tiene que atravesar
controller, servicio, contrato, repositorio y EF; si una capa lo pierde,
cancelar el request ya no alcanza la consulta.”

“Primero validamos filtros. Después de escribir la primera línea, los headers
ya fueron enviados y no podemos reemplazar la respuesta por otro
`ProblemDetails`. Por eso el exportador no materializa todo ni hace consultas
N+1 mientras el lector está abierto.”

### Copiado 5 — HTTP y pruebas

**Origen:** rama `clase-9-async-await`.

Copiar completo y pegar en la misma ruta de la rama inicial:

`modern/src/Facturacion.Api/Facturacion.Api.http`

Después copiar completo:

`modern/tests/Facturacion.Tests/IntegracionMonolitoModularTests.cs`

No ejecutar Git durante la clase. Ejecutar restore, build y test sólo cuando
terminó el pegado.

## Teoría ampliada para estudiar

### I/O, CPU y ThreadPool

Una consulta SQL es espera de un recurso externo. Async permite que el hilo
atienda otra petición mientras la base procesa la solicitud. No crea capacidad
infinita, no garantiza “diez veces más usuarios” y no promete una mejora fija:
influyen red, base, pool de conexiones, tamaño de respuesta y CPU.

Cálculos de impuestos, validaciones, normalización, mapeos y trabajo sobre
colecciones ya materializadas son CPU o memoria local. Agregar async no los
hace más eficientes.

### Async all the way

El camino correcto es:

`Controller async` → `Servicio async` → `Contrato async` →
`Repositorio async` → `EF Core async`.

Si una capa usa `.Result` o `.Wait()`, la cadena vuelve a bloquear. Si usa
`Task.FromResult` para fingir una consulta, el tipo parece correcto pero el
I/O sigue siendo síncrono. En este proyecto `Task.FromResult` sólo aparece en
el callback legítimo que construye el agregado en memoria después del
correlativo.

### CancellationToken

Cancelar es una solicitud cooperativa, no matar un hilo. `RequestAborted`
se propaga a EF y el proveedor decide sus límites. No prometas abortar SQL
instantáneamente ni revertir un commit terminado. Una prueba controlada debe
usar sincronización explícita, no depender de acertar milisegundos.

### Task.WhenAll

Coordina tareas independientes y solapa esperas. No garantiza dos hilos, no
hace thread-safe a un `DbContext` y no debe usarse para paralelizar escrituras.
Aquí es seguro porque Clientes y Productos tienen contextos distintos.

### IAsyncEnumerable

`IEnumerable<T>` avanza sincrónicamente; `IAsyncEnumerable<T>` permite que
cada avance espere I/O. `yield return` evita cargar toda la colección.
`await foreach` consume cada elemento y `EnumeratorCancellation` propaga el
token. El streaming deja de ser streaming si antes se ejecuta
`ToListAsync`.

### Transacciones y lifetime

El `DbContext` es una unidad de trabajo y no recibe operaciones concurrentes.
El catálogo puede leer en paralelo porque usa dos contextos. Crear una factura
mantiene las operaciones seriales dentro de una transacción para conservar
correlativo, cabecera, detalles y atomicidad.

### ConfigureAwait y ValueTask

No agregues `ConfigureAwait(false)` mecánicamente en ASP.NET Core. Explicá
`ValueTask<T>` como una optimización para APIs que completan frecuentemente
sincrónicas, pero aclarando que introduce reglas de consumo y no se justifica
agregar una caché artificial para esta clase.
