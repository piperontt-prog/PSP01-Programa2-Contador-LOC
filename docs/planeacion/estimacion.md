# Plan de Proyecto, Estimación de Tamaño (B/A/M/D/R/T) y Tiempo (PSP0.1)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 (Estimación de Tamaño y Tiempo basada en datos históricos del Programa 1)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Datos Históricos de Referencia (Programa 1 · PSP0)

Para planificar el Programa 2 se utiliza la base histórica real obtenida en el Programa 1:
- **Tamaño real del Programa 1 (`src/`):** `137 LOC` (10 archivos de producción)
- **Tiempo total real del Programa 1:** `342 min` (`5.7 h`) *(plan inicial 300 min, error `+14.0 %`)*
- **Productividad histórica (P1):** `137 LOC / 5.7 h = 24.0 LOC/h` (`2.50 min/LOC`)
- **Distribución porcentual real de P1 (ajustada por PIP #1):**
  - Planificación: `10 %` | Diseño: `18 %` | Código: `35 %` | Compilación: `5 %` | Pruebas: `24 %` | Post-Mortem: `8 %`

---

## 2. Medidas de Tamaño Estimadas: B / A / M / D / R / T

El Programa 2 es una aplicación construida desde cero (no modifica un programa base existente ni copia código directamente sin adaptación).

### 2.1 Desglose Conceptual por Partes Estimadas (Added)

| Parte / Clase Planeada | Capa | Ítems Estimados | Tamaño Estimado (LOC) |
|---|---|:---:|:---:|
| `LineaAnotada` + `ParteContada` + `ReporteArchivo` + `ReportePrograma` | Dominio | 4 | 25 |
| `LimpiadorComentarios` | Dominio | 3 | 35 |
| `DetectorElementosCSharp` | Dominio | 4 | 45 |
| `AnalizadorCodigoCSharp` | Dominio | 4 | 55 |
| `ExploradorArchivosCodigo` + `RutaInvalidaException` | Infraestructura | 3 | 30 |
| `ConsolaUI` | Presentación | 5 | 40 |
| `Aplicacion` + `Program` | Aplicación | 3 | 30 |
| Directivas `using` y `namespace` (nivel archivo) | General | — | 20 |
| **Total Estimado Agregado (`A`)** | **Todas** | **26** | **280 LOC** |

### 2.2 Tabla de Medidas de Tamaño B/A/M/D/R/T (Plan)

| Medida | Sigla | Plan (LOC) | Explicación |
|---|:---:|:---:|---|
| **Base** | **B** | `0` | Programa nuevo desde cero. |
| **Deleted (Eliminadas)** | **D** | `0` | No hay código base del cual eliminar líneas. |
| **Modified (Modificadas)** | **M** | `0` | No hay código base modificado. |
| **Added (Agregadas)** | **A** | `280` | Total de líneas nuevas planeadas en `src/`. |
| **Reused (Reutilizadas)** | **R** | `0` | Sin bloques reutilizados sin cambio. |
| **Added & Modified** | **A&M** | **`280`** | `A + M = 280 + 0 = 280 LOC` (base de esfuerzo). |
| **Total Size** | **T** | **`280`** | `B - D + A + R = 280 LOC`. |

---

## 3. Estimación de Tiempo por Fases (Aplicando PIP #1)

Dado que en Programa 2 aplicamos el **PIP #1** (diseño en capas ya dominado, revisión contra estándar antes de compilar y pruebas núcleo tempranas), estimamos una productividad proyectada ligeramente superior (`~48 LOC/h` o bien un presupuesto total de **330 minutos** incluyendo contingencia del 10 %), repartido con los porcentajes calibrados del Programa 1 (`Código ~35 %`, `Pruebas ~24 %`):

| Fase PSP0.1 | Tareas Principales | Plan (min) | % del Subtotal |
|---|---|:---:|:---:|
| **Planificación** | Estándares de codificación/conteo, análisis de defectos P1 (Pareto + matriz), RF/RNF, estimación B/A/M/D/R/T | 35 | 11.7 % |
| **Diseño** | Pseudocódigo del analizador de comentarios/llaves/ítems, traza manual, UML de clases, arquitectura, flujo | 55 | 18.3 % |
| **Código** | Implementación en 4 capas (Dominio, Infraestructura, Presentación, Aplicación) con revisión previa contra estándar | 105 | 35.0 % |
| **Compilación** | `dotnet build` hasta 0 errores / 0 advertencias y registro de defectos | 15 | 5.0 % |
| **Pruebas** | Casos xUnit (casos límite + conteo real de Programa 1 y Programa 2) e informe de pruebas | 65 | 21.7 % |
| **Post-Mortem** | Medidas reales B/A/M/D/R/T, resumen Plan vs Real, verificación de PIP #1 y redacción de PIP #2 | 25 | 8.3 % |
| **SUBTOTAL** | Esfuerzo técnico directo estimado | **300** | **100.0 %** |
| **Contingencia (10 %)** | Margen para registro continuo en PSP Tracker y verificación de auto-conteo | **30** | — |
| **TOTAL PLANEADO** | **Tiempo total registrado en PSP Tracker antes de diseñar** | **330 min (5.5 h)** | — |

> **Regla PSP0.1:** Tanto el **tamaño estimado (280 LOC)** como el **tiempo planeado (330 min)** quedan congelados antes de pasar a la fase de Diseño.
