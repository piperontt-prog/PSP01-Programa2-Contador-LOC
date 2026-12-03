# Documento de Diseño Arquitectónico (PSP0.1 · Programa 2)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 · Fase de Diseño (DLD)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Arquitectura en 4 Capas Desacopladas

Replicando la arquitectura limpia validada en el Programa 1, el contador de código se organiza en cuatro capas con dependencias dirigidas estrictamente hacia el Dominio:

```text
┌──────────────────────────────────────────────────────────┐
│               Presentación (Presentacion/)               │
│  ConsolaUI: Tabla formato SEI, modo --anotar y errores   │
└────────────────────────────┬─────────────────────────────┘
                             │ usa
┌────────────────────────────▼─────────────────────────────┐
│                Aplicación (Aplicacion.cs)                │
│  Parseo de argumentos CLI, orquestación y códigos 0 | 1  │
└──────────────┬───────────────────────────┬───────────────┘
               │ usa                       │ usa
┌──────────────▼───────────────┐ ┌─────────▼───────────────┐
│        Infraestructura       │ │         Dominio         │
│      (Infraestructura/)      │ │        (Dominio/)       │
│ - ExploradorArchivosCodigo   │ │ - AnalizadorCodigoCSharp│
│ - RutaInvalidaException      │ │ - LimpiadorComentarios  │
│                              │ │ - DetectorElementos...  │
│                              │ │ - ReportePrograma/Parte │
└──────────────────────────────┘ └─────────────────────────┘
```

### Responsabilidades por Capa

| Capa | Carpeta / Archivo | Responsabilidad | Requisitos |
|---|---|---|---|
| **Presentación** | `Presentacion/ConsolaUI.cs` | Imprimir encabezado, tabla SEI (Tabla 1), código numerado (`--anotar`) y errores legibles usando `TextReader`/`TextWriter`. | RF-05, RF-07, RNF-04 |
| **Aplicación** | `Aplicacion.cs`, `Program.cs` | Interpretar argumentos (`<ruta>` y `--anotar`), coordinar lectura y conteo, mapear errores a código `0` o `1`. | RF-06, RF-07 |
| **Infraestructura** | `Infraestructura/` | Validar existencia de archivo o carpeta, recorrer recursivamente archivos `.cs` omitiendo `bin/`, `obj/`, `.git/`, `TestResults/`. | RF-01, RF-06 |
| **Dominio** | `Dominio/` | Limpieza léxica de comentarios respetando cadenas, conteo de llaves, detección de partes/ítems y consolidación de reportes. Sin I/O ni consola. | RF-02, RF-03, RF-04, RNF-03 |

---

## 2. Diseño de la Interfaz de Consola (Formato Tabla 1 SEI)

### Escenario A · Análisis de Carpeta de Proyecto (por argumento)
```text
======================================================================
 PSP0.1 · Programa 2 — Contador de LOC, Partes e Ítems (C#)
======================================================================
Ruta analizada : c:\Users\piper\Downloads\PSP.01\src\Programa1.Estadistica
Archivos .cs   : 10

Parte (Clase/Tipo)             Tipo        Ítems   LOC Parte   Total LOC
----------------------------------------------------------------------
Aplicacion                     class           1          26
CalculadoraEstadistica         class           3          37
...
----------------------------------------------------------------------
Total partes: 10                              19         123         137
```

### Escenario B · Código Anotado (`--anotar`, Hint del Assignment Kit)
```text
--- Archivo: Nodo.cs (7 LOC) ---
   1 | namespace Programa1.Estadistica.Dominio;
     |
     | /// <summary>Representa un nodo...</summary>
   2 | public sealed class Nodo
     | {
   3 |     public double Valor { get; }
...
```

### Escenario C · Manejo de Errores
```text
ERROR: No se encontró el archivo o carpeta especificado: «ruta/falsa».
> Código de salida: 1
```

---

## 3. Decisión sobre Base de Datos

El Programa 2 no requiere base de datos: lee archivos `.cs` directamente del sistema de archivos, procesa el análisis en memoria en milisegundos y genera el reporte tabular en salida estándar. No existe estado transaccional entre corridas.
