# Factory Method aplicado a la emisión de facturas

Este ejemplo muestra dos formas de crear el documento que representa una factura:

- `Domain/Ejemplos/FactoryMethod/EmisorFactura` define el flujo común de emisión y deja la creación del producto en `CrearDocumento()`. `EmisorFacturaPdf` y `EmisorFacturaElectronica` deciden qué producto concreto crear.
- `Domain/Ejemplos/SinFactoryMethod/EmisorFacturaSinFactoryMethod` recibe un enum y contiene un `switch` con todos los `new`.

## Consecuencias de no usar Factory Method

La versión sin Factory Method funciona, pero concentra la creación en una sola clase:

- el emisor conoce todos los tipos concretos de documento;
- añadir un nuevo formato obliga a modificar el emisor y el enum;
- la lógica común de emisión queda mezclada con la selección de clases;
- la clase crece y acumula responsabilidades a medida que aparecen formatos nuevos.

Con Factory Method, el creador abstracto conserva el algoritmo común y las subclases encapsulan la decisión de instanciación. Para añadir un formato, se crea un nuevo producto y un nuevo creador concreto sin modificar el flujo común de `EmisorFactura`.
