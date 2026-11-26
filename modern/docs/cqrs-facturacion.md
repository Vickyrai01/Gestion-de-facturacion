# CQRS aplicado a facturación

Este ejemplo separa las operaciones de escritura y lectura de facturas:

- `Domain/Ejemplos/Cqrs/RegistrarFacturaCommand` representa una intención de modificar el sistema. Su handler valida y registra mediante `IRepositorioEscrituraFacturas`.
- `Domain/Ejemplos/Cqrs/ObtenerFacturaQuery` representa una consulta. Su handler usa `IRepositorioLecturaFacturas` y devuelve `FacturaResumenCqrs`, una proyección específica para lectura.
- `RepositorioFacturasMemoria` implementa ambos puertos sólo para que el ejemplo sea ejecutable; en una aplicación real podrían usar almacenamientos o modelos distintos.

## Caso erróneo: sin CQRS

`ServicioFacturacionSinCqrs` mezcla en la misma clase:

- validación de comandos;
- escritura de facturas;
- almacenamiento;
- consultas;
- devolución del modelo completo de escritura.

Esto acopla las necesidades de lectura y escritura, hace crecer el servicio y dificulta optimizar o escalar cada operación por separado.

## Caso correcto: con CQRS

CQRS separa las responsabilidades y los modelos. Los comandos modifican el estado mediante handlers de escritura, mientras que las queries sólo leen proyecciones optimizadas. La separación no obliga a introducir mensajería o dos bases de datos: puede aplicarse inicialmente con handlers y repositorios en memoria, como en este ejemplo.
