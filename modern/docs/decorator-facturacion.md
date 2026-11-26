# Decorator aplicado a notificaciones de facturas

Este ejemplo reutiliza el contrato `INotificadorFacturacion` del ejemplo Adapter. La versión correcta compone responsabilidades alrededor del notificador:

- `NotificadorConValidacion` comprueba los datos antes de delegar.
- `NotificadorConAuditoria` registra los envíos realizados después de delegar.
- `ProveedorExternoNotificacionesAdapter` sigue siendo el componente base que envía mediante el proveedor externo.

La composición se puede construir sin cambiar ninguna de esas clases:

`Auditoria(Validacion(Adapter(Proveedores)))`

## Caso erróneo: sin Decorator

`ServicioNotificacionesSinDecorator` concentra en una única clase la validación, la creación del mensaje externo, el envío y la auditoría. Aunque funciona, cada nueva responsabilidad o variante aumenta el tamaño y el acoplamiento del servicio.

## Caso correcto: con Decorator

Cada decorador implementa el mismo contrato que el objeto original y contiene una responsabilidad adicional. Se pueden añadir, quitar o reordenar validación, auditoría, métricas o reintentos sin modificar el servicio de Facturación ni el proveedor externo.
