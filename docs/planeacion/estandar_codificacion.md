# Estándar de Codificación C# (.NET 9) · Versión 1.1 (PSP0.1)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 (Actualizado aplicando PIP #1 del Programa 1)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Propósito

Establecer las convenciones de estilo, estructura, nomenclatura y calidad del código C# para mantener consistencia en el conteo de LOC (una sentencia por línea) y prevenir los defectos detectados durante el Programa 1.

---

## 2. Reglas de Codificación (E-01 a E-18)

| Regla | Categoría | Norma Obligatoria | Ejemplo Correcto | Ejemplo Incorrecto |
|:---:|---|---|---|---|
| **E-01** | Nomenclatura | Clases, records, métodos y propiedades en `PascalCase`, en español claro. | `AnalizadorCodigoCSharp.Analizar()` | `loc_cnt.run()` |
| **E-02** | Nomenclatura | Variables locales y parámetros en `camelCase` descriptivo. | `enComentarioBloque`, `nivelLlaves` | `cb`, `nl` |
| **E-03** | Nomenclatura | Campos privados con prefijo `_` en `camelCase`. | `private readonly TextWriter _salida;` | `private TextWriter salida;` |
| **E-04** | Claridad | Sin números mágicos; usar constantes con nombre. | `public const int CodigoError = 1;` | `return 1;` |
| **E-05** | Conteo LOC | **Una sola sentencia ejecutable por línea** (esencial para consistencia del Estándar de Conteo). | `a++;`<br>`b++;` | `a++; b++;` |
| **E-06** | Seguridad | `<Nullable>enable</Nullable>` obligatorio en todos los `.csproj`. | `string? nombreParte` | Supresiones `!` innecesarias |
| **E-07** | Diseño | Marcar como `sealed` toda clase no diseñada para herencia. | `public sealed class ReporteConteo` | `public class ReporteConteo` |
| **E-08** | Modularidad | Métodos de máximo **30 líneas efectivas**, con una única responsabilidad. | `LimpiarComentarios()` separado | Un método de 150 líneas |
| **E-09** | Documentación | Comentarios XML `/// <summary>` en todos los tipos y miembros públicos. | `/// <summary>Cuenta LOC...</summary>` | Miembros públicos sin doc |
| **E-10** | Robustez | Validación temprana *fail-fast* de parámetros nulos o vacíos. | `ArgumentNullException.ThrowIfNull(lineas);` | Asumir entradas no nulas |
| **E-11** | Errores | Excepciones propias de dominio/infraestructura; prohibido `catch { }` vacío. | `throw new RutaInvalidaException(...)` | `catch (Exception) { }` |
| **E-12** | Cultura | Formateo y conversión numérica siempre con `CultureInfo.InvariantCulture`. | `valor.ToString(CultureInfo.InvariantCulture)` | `double.Parse(texto)` |
| **E-13** | Tipos | Acumuladores de precisión en `double`, contadores enteros en `int`. | `int lineasEfectivas = 0;` | Tipos inconsistentes |
| **E-14** | Compilador | `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` y `<AnalysisLevel>latest-recommended</AnalysisLevel>`. | 0 advertencias, 0 errores | Ignorar warnings |
| **E-15** | Testabilidad | Inyectar `TextReader` y `TextWriter` en la capa de Presentación. | `new ConsolaUI(entrada, salida)` | Acoplar a `Console` directo |
| **E-16** | Arquitectura | La capa `Dominio/` no puede importar `System.IO` ni usar `Console`. | Recibe `IEnumerable<string>` | Leer archivos en Dominio |
| **E-17** | Llaves | Estilo **Allman** (llaves de apertura y cierre en su propia línea). | `if (cond)`<br>`{`<br>`    ...`<br>`}` | `if (cond) { ... }` |
| **E-18** | **PIP #1** | Revisar el código contra el pseudocódigo y contra E-05, E-12, E-13 antes de ejecutar la primera compilación. | Lista de chequeo completada | Compilar a ciegas |

---

## 3. Convención de Commits Git (PSP0.1)

Cada fase del proceso se cierra con un commit auditable:
1. `planeacion: ...`
2. `diseno: ...`
3. `codigo: ...`
4. `compilacion: ...`
5. `pruebas: ...`
6. `postmortem: ...`
