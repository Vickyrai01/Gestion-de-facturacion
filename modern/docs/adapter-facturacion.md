# Adapter aplicado a notificaciones de facturas

Este ejemplo muestra cómo Facturación puede utilizar un proveedor externo de notificaciones simulado:

- `Domain/Ejemplos/Adapter/ServicioNotificacionesFacturacion` depende de `INotificadorFacturacion`, que es el contrato propio de Facturación.
- `ProveedorExternoNotificacionesAdapter` traduce ese contrato a la API del `ProveedorExternoMock`, cuyo método es `SendMessage` y cuyos datos tienen nombres propios (`To`, `Subject`, `Body`).
- `Domain/Ejemplos/SinAdapter/ServicioNotificacionesSinAdapter` usa directamente el proveedor externo.

## Caso erróneo: sin Adapter

La versión directa funciona, pero Facturación queda acoplada a detalles externos:

- conoce el DTO `MensajeProveedorExterno`;
- conoce el nombre y la firma de `SendMessage`;
- conoce `RespuestaProveedorExterno` y sus propiedades;
- cambiar de proveedor obliga a modificar el servicio de Facturación;
- el servicio mezcla la lógica de negocio con la traducción de una API externa.

## Caso correcto: con Adapter

El servicio de Facturación sólo conoce `INotificadorFacturacion` y sus propios modelos. El Adapter concentra la traducción entre ambos contratos. Para sustituir el proveedor, se implementa otro Adapter sin cambiar el servicio ni el resto de Facturación.
