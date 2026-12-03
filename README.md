# PSP0.1 · Programa 2: Contador de Líneas de Código (LOC), Partes e Ítems en C#

[![xUnit Tests](https://img.shields.io/badge/xUnit-15%2F15%20Pasando-success.svg)](#pruebas-automatizadas)
[![.NET](https://img.shields.io/badge/.NET-9.0-purple.svg)](#ejecución)
[![Proceso](https://img.shields.io/badge/PSP-Nivel%200.1%20(RA1%20%2B%20RA3)-blue.svg)](#evidencias-psp01)

Solución completa y verificada del **Programa 2 del Assignment Kit del SEI** bajo el proceso **PSP0.1**: cuenta automáticamente las **líneas efectivas de código (LOC)**, el tamaño individual de cada **Parte** (`class`, `record`, `struct`, `interface`) y el número de **Ítems** (métodos y constructores) en proyectos C# (.NET 9), siguiendo un Estándar de Conteo explícito.

---

## 🎯 Resultados Verificados (Conteo Real de Programa 1 y Programa 2)

### Programa 1 (`PSP.01/src/Programa1.Estadistica`)
| Parte (Clase/Tipo) | Tipo | Ítems | LOC Parte | Total LOC |
|---|---|:---:|:---:|:---:|
| `Aplicacion` | class | 1 | 19 | |
| `CalculadoraEstadistica` | class | 3 | 27 | |
| `ConsolaUI` | class | 6 | 28 | |
| `DatosInsuficientesException` | class | 1 | 2 | |
| `DatosInvalidosException` | class | 1 | 4 | |
| `LectorArchivoNumeros` | class | 3 | 25 | |
| `ListaEnlazada` | class | 3 | 17 | |
| `Nodo` | class | 1 | 6 | |
| `Program` | class | 1 | 3 | |
| `ResultadoEstadistico` | record | 0 | 1 | |
| **Total (10 archivos .cs · 10 partes)** | — | **20** | **132** | **150** |

### Auto-conteo del Programa 2 (`src/Programa2.ContadorLoc`)
- **Archivos `.cs`:** 12 | **Partes:** 13 | **Ítems:** 27 | **LOC en partes:** 365 | **Total LOC:** **384**
- **Pruebas unitarias (`tests/`):** 2 archivos, 2 clases, 15 ítems, **241 LOC**.

---

## 🏛️ Arquitectura y Estructura del Repositorio

```text
PSP01-Programa2-Contador-LOC/
├── Programa2.sln · README.md · .gitignore
├── docs/
│   ├── planeacion/
│   │   ├── requisitos.md                 # RF-01 a RF-07 y RNF-01 a RNF-08
│   │   ├── estandar_codificacion.md      # Reglas E-01 a E-18 (actualizado con PIP #1)
│   │   ├── estandar_conteo.md            # Reglas exactas de LOC, Partes, Ítems y B/A/M/D/R/T
│   │   ├── estimacion.md                 # Plan 330 min y medidas B/A/M/D/R/T estimadas
│   │   └── analisis_defectos_p1.md       # Pareto (10–100) y matriz Inyección vs. Remoción de P1
│   ├── diseno/
│   │   ├── pseudocodigo.md               # Algoritmos y traza manual sobre Nodo.cs
│   │   ├── diseno.md                     # Arquitectura en 4 capas y escenarios de consola
│   │   └── diagramas/                    # uml_clases.svg, arquitectura_capas.svg, flujo_programa.svg
│   ├── pruebas/
│   │   ├── casos_prueba.md               # 15 casos (CP-01 a CP-15)
│   │   ├── informe_pruebas.md            # Matriz esperado vs. obtenido y conteo P1/P2
│   │   └── evidencias/                   # Salidas reales de dotnet test y conteos P1/P2
│   └── postmortem/
│       ├── resumen_pps.md                # Medidas B/A/M/D/R/T reales, tiempos y Defect Log
│       └── pip.md                        # Evidencia de aplicación de PIP #1 + PIP #2
├── src/Programa2.ContadorLoc/
│   ├── Dominio/                          # LimpiadorComentarios, DetectorElementosCSharp, AnalizadorCodigoCSharp, records
│   ├── Infraestructura/                  # ExploradorArchivosCodigo, RutaInvalidaException
│   ├── Presentacion/                     # ConsolaUI (Tabla SEI + modo --anotar)
│   ├── Aplicacion.cs                     # Orquestador CLI
│   └── Program.cs
└── tests/Programa2.ContadorLoc.Tests/    # 15 pruebas automatizadas con xUnit
```

---

## 🚀 Ejecución

### Compilar y ejecutar pruebas
```powershell
dotnet build
dotnet test
```

### Contar un proyecto o archivo C#
```powershell
# Contar el Programa 1
dotnet run --project src/Programa2.ContadorLoc -- "..\PSP.01\src\Programa1.Estadistica"

# Auto-contar el Programa 2
dotnet run --project src/Programa2.ContadorLoc -- "src\Programa2.ContadorLoc"

# Imprimir código con conteo de líneas acumulado (--anotar)
dotnet run --project src/Programa2.ContadorLoc -- "src\Programa2.ContadorLoc\Program.cs" --anotar
```

---

## 📜 Historial de Commits por Fase PSP0.1

```text
* postmortem: resumen PSP0.1 (B/A/M/D/R/T reales), aplicacion PIP #1 y PIP #2
* pruebas: corrige D3 (cadenas con //) y D4 (exclusion bin/obj); 15/15 pasan y conteo P1/P2
* pruebas: diseno de 15 casos (CP-01 a CP-15) y proyecto xUnit
* compilacion: corrige D1 (CS0246 using Regex) y D2 (CS0103 totalLocArchivo); 0 advertencias
* codigo: implementa contador LOC, partes e items en 4 capas
* diseno: pseudocodigo, traza manual sobre Nodo.cs, arquitectura en capas y diagramas SVG
* planeacion: requisitos, estandar de codificacion/conteo, B/A/M/D/R/T y analisis de defectos P1
```
