# Análisis de Defectos del Programa 1 y Aplicación del PIP #1

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems (PSP0.1 · RA3)  
**Fuente de datos:** Defect Recording Log del Programa 1 (*Hallar la media aritmética y la desviación estándar*)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Inventario de Defectos Registrados en el Programa 1

En el cierre del Programa 1 se registraron los defectos ocurridos durante su desarrollo y verificación:

| # | Tipo PSP (10–100) | Fase Inyectado | Fase Removido | Minutos Reparación | Resumen del Defecto |
|:---:|---|---|:---:|:---:|---|
| **D1** | `20 · Sintaxis` | Código | Compilación | 2 | `CS1002`: falta `;` al final de `Cantidad++` en `ListaEnlazada.cs`. |
| **D2** | `40 · Asignación` | Código | Compilación | 3 | `CS0266`: acumulador `suma` declarado como `int` en vez de `double` en `CalculadoraEstadistica.cs`. |
| **D3** | `80 · Función` | Código | Pruebas | 6 | Desviación calculó `542.67` en vez de `572.03` por dividir entre `n` en lugar de `n - 1`. |
| **D4** | `70 · Datos` | Código | Pruebas | 8 | Bajo cultura `es-CO`, `double.Parse` interpretó `"15.0"` como `150` al no usar `CultureInfo.InvariantCulture`. |
| **TOTAL** | — | — | — | **19 min** | **4 defectos (100 % inyectados en Código)** |

---

## 2. Análisis de Pareto por Tipo de Defecto (Estándar PSP 10–100)

El principio de Pareto (80/20) permite identificar qué tipos de defectos consumen la mayor proporción del esfuerzo de retrabajo y deben atacarse primero en el Programa 2.

### 2.1 Tabla de Pareto Completa (Tipos 10 a 100 · Ordenada por Impacto en Minutos y Frecuencia)

| Orden | Tipo PSP | Cantidad | % Cantidad | Minutos Reparación | % Tiempo | % Tiempo Acumulado |
|:---:|---|:---:|:---:|:---:|:---:|:---:|
| 1 | **70 · Datos** | 1 | 25.0 % | **8** | **42.1 %** | **42.1 %** |
| 2 | **80 · Función** | 1 | 25.0 % | **6** | **31.6 %** | **73.7 %** |
| 3 | **40 · Asignación** | 1 | 25.0 % | **3** | **15.8 %** | **89.5 %** |
| 4 | **20 · Sintaxis** | 1 | 25.0 % | **2** | **10.5 %** | **100.0 %** |
| 5 | 10 · Documentación | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| 6 | 30 · Construcción | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| 7 | 50 · Interfaz | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| 8 | 60 · Chequeo | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| 9 | 90 · Sistema | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| 10 | 100 · Entorno | 0 | 0.0 % | 0 | 0.0 % | 100.0 % |
| **TOTAL** | **Todos los tipos** | **4** | **100.0 %** | **19 min** | **100.0 %** | — |

### 2.2 Diagrama de Pareto (Impacto en Tiempo de Reparación)

```text
Tipo de Defecto      Min   % Acum  Gráfico de Barras (Pareto)
--------------------------------------------------------------------------
70 · Datos            8    42.1 %  █████████████████████ (42.1 %)
80 · Función          6    73.7 %  ███████████████       (31.6 %)  <-- 73.7 % del costo
40 · Asignación       3    89.5 %  ████████              (15.8 %)
20 · Sintaxis         2   100.0 %  █████                 (10.5 %)
10,30,50,60,90,100    0   100.0 %  (0 %)
```

**Hallazgo principal del Pareto:** Aunque cada tipo apareció una sola vez, los defectos de **Datos (70)** y **Función (80)** concentraron el **73.7 % del tiempo total de reparación** (`14 de 19 minutos`), porque escaparon al compilador y solo se detectaron en la fase de Pruebas.

---

## 3. Matriz de Fase de Inyección vs. Fase de Remoción (Programa 1)

| Fase de Inyección \ Remoción | Planificación | Diseño | Código | Compilación | Pruebas | Post-Mortem | **Total Inyectados** | **% Inyectados** |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| **Planificación** | 0 | 0 | 0 | 0 | 0 | 0 | **0** | 0.0 % |
| **Diseño** | — | 0 | 0 | 0 | 0 | 0 | **0** | 0.0 % |
| **Código** | — | — | 0 | **2** | **2** | 0 | **4** | **100.0 %** |
| **Compilación** | — | — | — | 0 | 0 | 0 | **0** | 0.0 % |
| **Pruebas** | — | — | — | — | 0 | 0 | **0** | 0.0 % |
| **Post-Mortem** | — | — | — | — | — | 0 | **0** | 0.0 % |
| **Total Removidos** | **0** | **0** | **0** | **2** | **2** | **0** | **4** | **100.0 %** |
| **% Removidos** | 0.0 % | 0.0 % | 0.0 % | **50.0 %** | **50.0 %** | 0.0 % | **100.0 %** | — |

### Interpretación de la Matriz
1. **Concentración en la inyección:** El **100 %** de los defectos se introdujeron en la fase de **Código**.
2. **Fuga hacia Pruebas:** El **50 %** de los defectos (`D3` y `D4`) cruzaron la barrera de Compilación sin ser detectados y costaron **7.0 min/defecto** en Pruebas frente a **2.5 min/defecto** en Compilación (**2.8 veces más costoso**).
3. **Ningún defecto se eliminó antes de inyectarse** (la triangular inferior vacía confirma consistencia cronológica total).

---

## 4. Plan de Aplicación del PIP #1 en el Programa 2

A partir del diagnóstico anterior y del PIP #1 del Programa 1, se comprometen 4 acciones concretas que se verificarán en el Post-Mortem del Programa 2:

| # | Mejora Proveniente de PIP #1 | Cómo se Aplicará en el Programa 2 | Evidencia Verificable |
|:---:|---|---|---|
| **1** | Codificar con el pseudocódigo en paralelo y revisar contra reglas clave antes de compilar. | Antes del primer `dotnet build`, repasar los archivos de `Dominio/` verificando reglas de comentarios, llaves y tipos (`E-05`, `E-12`, `E-13`, `E-18`). | Defectos tipo 70/80 escapados a Pruebas $\le 1$. |
| **2** | Redactar los casos de prueba clave antes de cerrar el desarrollo del núcleo. | Definir casos con comentarios `/* */`, cadenas con `"//"`, `record` posicionales y llaves anidadas antes de finalizar el analizador. | Tiempo de corrección en Pruebas $< 15$ min. |
| **3** | Calibrar la estimación con pesos reales de Código (~35 %) y Pruebas (~22–24 %) + 10 % de contingencia. | Ya aplicado en `docs/planeacion/estimacion.md` (330 min planeados). | Error de estimación global entre $-15\%$ y $+15\%$. |
| **4** | Usar **Pausar** en PSP Tracker en lugar de detener el cronómetro. | Mantener el cronómetro activo con pausas durante todas las sesiones del Programa 2. | 100 % de los registros de tiempo capturados con cronómetro. |
