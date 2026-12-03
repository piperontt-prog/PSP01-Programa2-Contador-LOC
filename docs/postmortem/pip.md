# Evidencia de Aplicación del PIP #1 y Propuesta de Mejora (PIP #2)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems (PSP0.1 · RA3)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Evidencia Verificable de Cómo se Aplicó el PIP #1

Al finalizar el Programa 1 se formularon 4 propuestas de mejora en el **PIP #1**. A continuación se documenta cómo se aplicó cada una en el Programa 2 y el resultado medido:

| # | Compromiso del PIP #1 | Acción Aplicada en Programa 2 | Meta Fijada | Resultado Medido en P2 | Estado |
|:---:|---|---|---|---|:---:|
| **1** | Codificar con el pseudocódigo en paralelo y revisar contra reglas del estándar (`E-12`, `E-13`) antes de compilar. | Se mantuvo `docs/diseno/pseudocodigo.md` abierto durante la codificación y se agregó la regla `E-18` en `estandar_codificacion.md`. No ocurrió ningún error de cultura regional (`CultureInfo`) ni de tipo de acumulador (`int` vs `double`) ni de fórmula en el Programa 2. | Defectos tipo `70/80` eliminados en Pruebas $\le 1$ | **1 defecto** (`D3`, tipo 70 en `LimpiadorComentarios`; `0` defectos tipo 80) | ✅ **Cumplida** |
| **2** | Diseñar los casos de prueba clave antes de cerrar el núcleo del algoritmo. | Se preparó la traza manual sobre `Nodo.cs` (que previno un error de cierre prematuro de llaves en estilo Allman antes de escribir código) y se definieron los casos límite (`CP-01` a `CP-15`) cubriendo comentarios, `record` y `obj/`. | Tiempo de corrección en Pruebas `< 15 min` | **`9 min`** totales (`5 min` D3 + `4 min` D4) | ✅ **Cumplida** |
| **3** | Calibrar la estimación con distribución real (`Código ~35 %`, `Pruebas ~22–24 %`, contingencia `10 %`). | Se aplicaron exactamente esos porcentajes en `docs/planeacion/estimacion.md` (plan `330 min`). | Error global de estimación entre `-10 %` y `+10 %` | **`-4.5 %`** (`315 min` reales vs. `330 min` planeados) | ✅ **Cumplida** |
| **4** | Usar siempre **Pausar** en PSP Tracker en vez de detener la sesión al atender interrupciones. | Se utilizó exclusivamente el botón de pausa en el cronómetro durante todas las fases. | `100 %` de registros capturados con cronómetro | **`100 %`** con cronómetro | ✅ **Cumplida** |

---

## 2. Propuesta de Mejora del Proceso (PIP #2) para el Programa 3 (PSP1)

A partir de los nuevos datos medidos en el Programa 2 (`384 LOC` reales frente a `280 LOC` planeadas, y los defectos `D3` y `D4`), se definen las siguientes propuestas concretas para el **Programa 3**:

| # | Problema Identificado (con Datos de P2) | Propuesta Concreta de Mejora | Cómo se Medirá en el Programa 3 |
|:---:|---|---|---|
| **1** | **Subestimación del tamaño en LOC (`+37.1 %`):** Se estimaron `280 LOC` y el código real resultó en `384 LOC`, principalmente porque la máquina de estados de `LimpiadorComentarios` (`92 LOC`) y `AnalizadorCodigoCSharp` (`87 LOC`) requirieron el doble de líneas previstas. | En el Programa 3 (PSP1), aplicar el **método PROBE** con tabla de tamaños relativos históricos por ítem (`LOC / ítem`) obtenida de P1 (`6.6 LOC/ítem`) y P2 (`13.5 LOC/ítem`), clasificando cada parte en *Muy Pequeña, Pequeña, Mediana, Grande o Muy Grande*. | Error de estimación de tamaño (`LOC A&M`) acotado entre `-20 %` y `+20 %`. |
| **2** | **Fuga de defectos de casos borde léxicos y de sistema de archivos (`D3` y `D4`):** Los dos defectos hallados en Pruebas correspondieron a entradas especiales omitidas en el diseño inicial (cadenas con `"//"` y subcarpetas `obj/`). | Incorporar en la fase de Diseño una **lista de chequeo de casos borde de entrada** (caracteres especiales/escapes, rutas anidadas y archivos generados) antes de pasar a Código. | Defectos de tipo `60` (Chequeo) y `70` (Datos) en Pruebas $= 0$. |
| **3** | **Dos errores evitables en Compilación (`D1` y `D2`, `3 min`):** Falta de `using` (`CS0246`) y error de digitación de variable (`CS0103`). | Realizar una lectura rápida de 3 minutos por archivo al terminar la fase de Código verificando encabezados `using` y nombres de variables locales antes del primer `dotnet build`. | Defectos detectados en Compilación $\le 1$. |
