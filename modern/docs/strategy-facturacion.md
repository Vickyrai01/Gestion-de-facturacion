# Strategy aplicado al cálculo de facturas

Este ejemplo contiene dos emisores dentro del módulo de Facturación:

- `Domain/Ejemplos/Strategy/EmisorFacturas` recibe un `ICalculoFactura`. Las estrategias `CalculoFacturaEstandar` y `CalculoFacturaEspecial` encapsulan sus propias reglas.
- `Domain/Ejemplos/SinStrategy/EmisorFacturasSinStrategy` concentra las reglas en un `switch` y sirve como contraste didáctico.

## Consecuencias de no usar Strategy

La versión sin Strategy funciona, pero el emisor queda acoplado a cada modalidad:

- cada nueva modalidad obliga a modificar el emisor, su enumeración y el `switch`;
- las fórmulas de negocio quedan mezcladas con la coordinación de la emisión;
- el número de casos y pruebas del emisor crece con cada variante;
- es más difícil sustituir una regla en tiempo de ejecución o probarla de forma aislada.

Con Strategy, el emisor sólo valida la entrada y delega. Para agregar una modalidad se crea otra implementación de `ICalculoFactura`, sin modificar `EmisorFacturas`.
