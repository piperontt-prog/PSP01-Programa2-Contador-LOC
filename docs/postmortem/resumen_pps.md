# Resumen del Plan de Proyecto · PSP0.1 (Project Plan Summary)

**Proyecto:** Programa 2 · Contador de Líneas de Código (LOC), Partes e Ítems  
**Proceso:** PSP0.1 (Evidencia de Producto P2 · RA1 + RA3)  
**Fecha de cierre:** 3 de diciembre de 2026  

---

## 1. Resumen Ejecutivo de Métricas (Plan vs. Real)

| Indicador Clave | Planificado | Real Medido | Variación / Error |
|---|:---:|:---:|:---:|
| **Tiempo Total** | `330 min` (`5.50 h`) | `315 min` (`5.25 h`) | **`-4.5 %`** *(dentro de ±15 %)* |
| **Tamaño A&M (`src/`)** | `280 LOC` | `384 LOC` | `+37.1 %` *(por manejo léxico de cadenas)* |
| **Defectos Totales** | — | `4 defectos` (`12 min`) | `-36.8 %` tiempo reparación vs. P1 |
| **Productividad (`src/`)** | `50.9 LOC/h` | **`73.1 LOC/h`** | Supera P1 (`24.0 LOC/h`) |
| **Densidad de Defectos** | — | **`10.4 def / KLOC`** | Gran mejora frente a P1 (`29.2 def/KLOC`) |

---

## 2. Medidas de Tamaño B / A / M / D / R / T (Estimadas vs. Reales)

Medición ejecutada automáticamente mediante el propio **Programa 2** sobre `src/Programa2.ContadorLoc` aplicando `docs/planeacion/estandar_conteo.md`:

| Medida | Sigla | Plan (LOC) | Real (LOC) | Diferencia | Observación |
|---|:---:|:---:|:---:|:---:|---|
| **Base** | **B** | `0` | `0` | `0` | Programa nuevo desde cero |
| **Deleted (Eliminadas)** | **D** | `0` | `0` | `0` | Sin código base |
| **Modified (Modificadas)** | **M** | `0` | `0` | `0` | Sin código base |
| **Added (Agregadas)** | **A** | `280` | **`384`** | `+104` | Mayor detalle en `LimpiadorComentarios` (92 LOC) y `AnalizadorCodigoCSharp` (87 LOC) |
| **Reused (Reutilizadas)** | **R** | `0` | `0` | `0` | Sin bloques reutilizados sin cambio |
| **Added & Modified** | **A&M** | `280` | **`384`** | `+104` | `A + M = 384 LOC` |
| **Total Size (`src/`)** | **T** | `280` | **`384`** | `+104` | `12` archivos `.cs`, `13` partes, `27` ítems |

> **Tamaño de la suite de pruebas (`tests/Programa2.ContadorLoc.Tests`):** `2` archivos `.cs`, `2` partes, `15` ítems, **`241 LOC`** (total proyecto `src/ + tests/` = **`625 LOC`**).

---

## 3. Distribución de Tiempo por Fase (Plan vs. Real)

| Fase PSP0.1 | Plan (min) | Real (min) | % Real | Inyectados | Eliminados |
|---|:---:|:---:|:---:|:---:|:---:|
| **Planificación** | 35 | 40 | 12.7 % | 0 | 0 |
| **Diseño** | 55 | 58 | 18.4 % | 0 | 0 |
| **Código** | 105 | 112 | 35.6 % | 4 | 0 |
| **Compilación** | 15 | 12 | 3.8 % | 0 | 2 |
| **Pruebas** | 65 | 68 | 21.6 % | 0 | 2 |
| **Post-Mortem** | 25 | 25 | 7.9 % | 0 | 0 |
| **Contingencia (10 %)** | 30 | — | — | — | — |
| **TOTAL** | **330** | **315** | **100.0 %** | **4** | **4** |

---

## 4. Defect Recording Log del Programa 2

| # | Tipo PSP | Fase Inyección | Fase Remoción | Min Rep. | Fix Ref | Descripción y Solución |
|:---:|---|---|:---:|:---:|:---:|---|
| **D1** | `30 · Construcción` | Código | Compilación | 2 | — | `CS0246`: faltó `using System.Text.RegularExpressions;` en `DetectorElementosCSharp.cs`.<br>✔ *Solución:* Se agregó la directiva `using`. |
| **D2** | `20 · Sintaxis` | Código | Compilación | 1 | — | `CS0103`: error tipográfico `totalLocArchvio` en lugar de `totalLocArchivo` en `AnalizadorCodigoCSharp.cs`.<br>✔ *Solución:* Se corrigió el identificador. |
| **D3** | `70 · Datos` | Código | Pruebas | 5 | — | `CP-06` falló: `LimpiadorComentarios.LimpiarLinea` truncó `"https://github.com/ejemplo"` al interpretar `//` dentro de comillas como comentario.<br>✔ *Solución:* Se agregó control de estado para literales `"..."`, `@"..."`, `'...'` y escapes `\"`. |
| **D4** | `60 · Chequeo` | Código | Pruebas | 4 | — | `CP-11` y `CP-14` fallaron: `ExploradorArchivosCodigo` incluía archivos `.cs` generados en `obj/` y `bin/` (devolvió 13 archivos del P1 en vez de 10).<br>✔ *Solución:* Se agregó `PerteneceACarpetaExcluida()` filtrando `bin`, `obj`, `TestResults`, `.git`, `.vs`. |
| **TOTAL** | — | — | — | **12 min** | — | **4 defectos (3 min en Compilación · 9 min en Pruebas)** |

---

## 5. Evolución Comparativa: Programa 1 (PSP0) vs. Programa 2 (PSP0.1)

| Métrica | Programa 1 (PSP0) | Programa 2 (PSP0.1) | Tendencia |
|---|:---:|:---:|:---:|
| **Error de estimación de tiempo** | `+14.0 %` | **`-4.5 %`** | ✅ Mejora significativa |
| **Tiempo de reparación en Pruebas** | `14 min` (`7.0 min/def`) | **`9 min`** (`4.5 min/def`) | ✅ Reducción de 35.7 % |
| **Defectos tipo 70/80 en Pruebas** | `2` (D3, D4) | **`1`** (solo D3) | ✅ Meta PIP #1 cumplida |
| **Densidad de defectos** | `29.2 def/KLOC` | **`10.4 def/KLOC`** | ✅ Mejora de 64.4 % |
