# Estándar de Conteo de Líneas de Código (Counting Standard · C#)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems (PSP0.1)  
**Lenguaje Objetivo:** C# (.NET 9)  
**Versión:** 1.0  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Propósito

Definir de manera objetiva, repetible y sin ambigüedad cómo se mide el tamaño de los programas en C# en **Líneas de Código (LOC)**, cómo se identifican las **Partes** y cómo se contabilizan los **Ítems**, permitiendo comparaciones históricas confiables entre el Programa 1, el Programa 2 y los programas futuros de PSP.

---

## 2. Reglas de Conteo de Líneas (LOC)

Se adopta el **conteo físico depurado** (una sentencia por línea según el Estándar de Codificación propio):

| Elemento del Código Fuente | ¿Cuenta como LOC? | Regla y Justificación |
|---|:---:|---|
| Directivas `using` y declaración de `namespace` | **Sí (1 LOC)** | Forman parte ejecutable/estructural del archivo fuente (se contabilizan en el total del programa). |
| Declaración de tipos (`class`, `record`, `struct`, `interface`) | **Sí (1 LOC)** | Inicia una **Parte** y cuenta dentro del tamaño de dicha parte. |
| Declaración de campos, propiedades y constantes | **Sí (1 LOC)** | Cuenta dentro de la parte contenedora. |
| Declaración de métodos, constructores y firmas | **Sí (1 LOC)** | Cuenta como LOC de la parte e incrementa en `+1` el contador de **Ítems**. |
| Sentencias ejecutables (`return`, `if`, `else`, `for`, `foreach`, `while`, `try`, `catch`, `throw`, asignaciones, llamadas) | **Sí (1 LOC)** | Cada línea no vacía con código ejecutable cuenta como 1 LOC. |
| Código con comentario al final de la línea (`int x = 0; // nota`) | **Sí (1 LOC)** | Contiene código efectivo antes del comentario. |
| Líneas en blanco o solo con espacios/tabulaciones | **No (0 LOC)** | No aportan lógica; se omiten. |
| Comentarios de línea (`// ...`) y documentación XML (`/// ...`) | **No (0 LOC)** | Documentación pura; se omiten. |
| Comentarios de bloque (`/* ... */`), de una o varias líneas | **No (0 LOC)** | Todo el texto dentro de `/* ... */` se elimina antes de evaluar si queda código en la línea. |
| Llaves solas (`{`, `}`, `};`, `});`, `],`) | **No (0 LOC)** | Al usar estilo Allman en C#, contar llaves aisladas inflaría artificialmente las LOC en ~30 %. |
| Atributos de compilación / prueba (`[Fact]`, `[Theory]`) | **Sí (1 LOC)** | Metadatos activos procesados por el compilador y ejecutores. |

> **Regla de Cadenas de Texto:** Los caracteres `//` o `/*` que aparezcan dentro de literales de cadena (`"http://..."`) **no** se interpretan como inicio de comentario.

---

## 3. Definición de Partes e Ítems

### 3.1 Qué es una Parte (`Part Name`)
Una **Parte** corresponde a cada tipo declarado con cualquiera de las palabras clave:
- `class`
- `record` (incluyendo `record class` y `record struct`, incluso en sintaxis posicional de una línea con `;`)
- `struct`
- `interface`

El tamaño de la parte (`Part Size`) equivale a la suma de todas las líneas efectivas (LOC) desde su línea de declaración hasta su llave de cierre `}` (o `;` en el caso de un `record` posicional).

### 3.2 Qué es un Ítem (`Number of Items`)
Dentro de una parte, cada **Ítem** representa una unidad funcional invocable:
- **Métodos** de instancia o estáticos (ej. `public static double Media(...)`, `private static double Convertir(...)`, `IEnumerator IEnumerable.GetEnumerator() => ...`).
- **Constructores** (ej. `public Nodo(double valor)`, `public ConsolaUI(TextReader entrada, TextWriter salida)`).
- **No son ítems:** Las estructuras de control (`if`, `else if`, `for`, `foreach`, `while`, `switch`, `catch`, `using`, `lock`, `return`, `throw`, `new`), los atributos, ni las propiedades simples (`{ get; set; }`).

### 3.3 Relación entre Tamaño de Partes y Tamaño Total
- **Total Size (LOC):** Suma de todas las líneas efectivas del programa (todas las líneas de las partes **más** las líneas de nivel de archivo como `using` y `namespace` fuera de clases).
- Esta definición explica de forma transparente por qué en el formato del SEI (Tabla 1 del Assignment Kit), el `Total Size` puede ser ligeramente mayor que la suma estricta de los `Part Size` individuales (por las directivas `using` y `namespace` a nivel de archivo).

---

## 4. Definición de Categorías de Tamaño PSP0.1 (B / A / M / D / R / T)

| Sigla | Categoría | Definición Operativa |
|:---:|---|---|
| **B** | **Base** | LOC de un programa existente tomado como punto de partida antes de modificarlo (`0` si es programa nuevo). |
| **D** | **Deleted (Eliminadas)** | LOC eliminadas del código Base. |
| **M** | **Modified (Modificadas)** | LOC del código Base que fueron alteradas (cada línea modificada cuenta como 1 M, no como 1 D + 1 A). |
| **A** | **Added (Agregadas)** | LOC nuevas escritas específicamente para este programa (`Total - Base + Deleted - Reused`). |
| **R** | **Reused (Reutilizadas)** | LOC tomadas intactas de bibliotecas propias o programas previos sin modificación. |
| **A&M** | **Added & Modified** | Suma `Added + Modified`: métrica principal de esfuerzo real de programación y base para productividad (`LOC/h`). |
| **T** | **Total** | Tamaño final total del producto entregado: `Base - Deleted + Added + Reused`. |
