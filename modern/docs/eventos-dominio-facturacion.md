# Eventos de dominio aplicados a facturación

Este ejemplo muestra el evento `FacturaEmitida`:

- `FacturaConEventos` cambia su estado y registra el evento pendiente.
- `DispatcherEventosDominio` publica los eventos fuera de la entidad.
- `FacturaEmitidaHandler` reacciona al evento y envía la notificación.

## Caso correcto

La entidad expresa un hecho de negocio sin conocer proveedores, email ni infraestructura. El evento permite que otras partes reaccionen después de que la operación de dominio se haya completado. El handler puede cambiarse o complementarse sin modificar la entidad.

## Caso erróneo: efecto secundario directo

`FacturaSinEventosDominio` recibe un notificador y lo invoca dentro de `Emitir`. Esto mezcla el cambio de estado con infraestructura externa:

- la entidad queda acoplada a notificaciones;
- es más difícil probar la regla de emisión de forma aislada;
- si la notificación falla, la operación de dominio queda ligada al fallo externo;
- añadir otra reacción obliga a modificar la entidad.

Los eventos de dominio no obligan a usar todavía una cola o un broker: este ejemplo usa un dispatcher en memoria para mostrar la separación de responsabilidades.
