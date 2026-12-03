# Informe de Ejecución de Pruebas (PSP0.1 · Programa 2)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 · Fase de Pruebas  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Resumen Ejecutivo

- **Casos diseñados y automatizados con xUnit:** 15 pruebas (`CP-01` a `CP-15`)
- **Primera ejecución:** 12 superadas, **3 fallidas** (`CP-06`, `CP-11`, `CP-14`)
- **Defectos encontrados en Pruebas:**
  - **D3 (`70 · Datos`, 5 min):** `LimpiadorComentarios.LimpiarLinea` truncaba literales de cadena que contenían `"//"` (ej. `"https://github.com/ejemplo"`).
  - **D4 (`60 · Chequeo`, 4 min):** `ExploradorArchivosCodigo.ObtenerArchivosCSharp` no filtraba los archivos `.cs` autogenerados dentro de `obj/` y `bin/` al recorrer recursivamente.
- **Ejecución final:** **15 de 15 superadas (100 %)** en `106 ms`.

---

## 2. Matriz de Resultados (Esperado vs. Obtenido)

| Caso | Resultado Esperado | 1.ª Ejecución | Estado 1 | Defecto | Estado Final |
|:---:|---|---|:---:|:---:|:---:|
| **CP-01** | `0` LOC en vacías/comentarios/llaves | `0` LOC | ✅ Pasa | — | ✅ Pasa |
| **CP-02** | `3` LOC totales excluyendo `/* ... */` | `3` LOC | ✅ Pasa | — | ✅ Pasa |
| **CP-03** | `1` LOC en código + `//` al final | `1` LOC | ✅ Pasa | — | ✅ Pasa |
| **CP-04** | `Nodo`: `1` ítem, `6` LOC (`7` archivo) | Exacto | ✅ Pasa | — | ✅ Pasa |
| **CP-05** | `2` ítems (sin `if`/`for`/`catch`) | `2` ítems | ✅ Pasa | — | ✅ Pasa |
| **CP-06** | Preserva `"https://github.com/ejemplo"` | Truncó a `"https:"` | ❌ Falla | **D3** | ✅ Pasa |
| **CP-07** | `Resultado` (`record`), `0` ítems, `1` LOC | Exacto | ✅ Pasa | — | ✅ Pasa |
| **CP-08** | Detecta clase externa y clase interna | `2` partes | ✅ Pasa | — | ✅ Pasa |
| **CP-09** | Propiedad `=>` omitida, método `=>` contado | `1` ítem | ✅ Pasa | — | ✅ Pasa |
| **CP-10** | Ruta inexistente: `ERROR:`, código `1` | Exacto | ✅ Pasa | — | ✅ Pasa |
| **CP-11** | Excluye `bin/` y `obj/` (`1` archivo) | Devolvió `3` archivos | ❌ Falla | **D4** | ✅ Pasa |
| **CP-12** | `--anotar` imprime tabla y líneas numeradas | Exacto | ✅ Pasa | — | ✅ Pasa |
| **CP-13** | Sin argumentos pide ruta por consola | Exacto | ✅ Pasa | — | ✅ Pasa |
| **CP-14** | Programa 1: `10` archivos, `10` partes | Devolvió `13` (por `obj/`) | ❌ Falla | **D4** | ✅ Pasa |
| **CP-15** | Auto-conteo Programa 2 en `< 500 ms` | `13` partes, `384` LOC | ✅ Pasa | — | ✅ Pasa |

---

## 3. Verificación Obligatoria del Assignment Kit SEI (Conteo de P1 y P2)

### 3.1 Programa 1 (`PSP.01/src/Programa1.Estadistica`)
- **Archivos analizados:** 10 `.cs`
- **Partes detectadas:** 10 (`Aplicacion`, `CalculadoraEstadistica`, `ConsolaUI`, `DatosInsuficientesException`, `DatosInvalidosException`, `LectorArchivoNumeros`, `ListaEnlazada`, `Nodo`, `Program`, `ResultadoEstadistico`)
- **Total de Ítems:** 20 métodos/constructores
- **LOC en partes:** 132 LOC | **Total LOC (incluyendo `using`/`namespace`):** **150 LOC**
- *Evidencia completa:* `docs/pruebas/evidencias/conteo_programa1.txt`

### 3.2 Programa 2 (`src/Programa2.ContadorLoc`)
- **Archivos analizados:** 12 `.cs`
- **Partes detectadas:** 13 (12 tipos públicos + clase auxiliar interna `ParteEnConstruccion`)
- **Total de Ítems:** 27 métodos/constructores
- **LOC en partes:** 365 LOC | **Total LOC (incluyendo `using`/`namespace`):** **384 LOC**
- *Evidencia completa:* `docs/pruebas/evidencias/conteo_programa2.txt`
