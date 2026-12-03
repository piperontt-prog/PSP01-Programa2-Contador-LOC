# Especificación de Requisitos de Software (PSP0.1 · Programa 2)

**Proyecto:** Programa 2 · Contador de Líneas de Código (LOC), Partes e Ítems  
**Proceso:** PSP0.1 (Personal Software Process Nivel 0.1 · Evidencia RA1 + RA3)  
**Lenguaje:** C# (.NET 9)  
**Fecha de elaboración:** 3 de diciembre de 2026  

---

## 1. Enunciado del Problema (Assignment Kit SEI · Program 2)

Desarrollar una aplicación en C# que analice uno o varios archivos de código fuente (o una carpeta completa de un proyecto C#) y cuente automáticamente, siguiendo un **Estándar de Conteo explícito**:

1. **Tamaño total del programa** en líneas de código efectivas (LOC).
2. **Tamaño de cada parte** del programa (en C#: `class`, `record`, `struct` o `interface`).
3. **Número de ítems** (métodos y constructores) contenidos en cada parte.

Adicionalmente, el programa debe presentar un informe tabular equivalente a la Tabla 1 del Assignment Kit del SEI y ofrecer la opción de imprimir el código fuente anotado con el conteo acumulado de líneas ejecutables. Como requisito mínimo de verificación, debe probarse contando el tamaño total y por partes del **Programa 1** y del propio **Programa 2**.

---

## 2. Preguntas Previas Resueltas Antes de Estimar

| # | Pregunta | Decisión Técnica Adoptada |
|---|---|---|
| **P1** | ¿Qué se considera una **Parte** en C#? | Cada declaración de tipo de alto nivel o anidado: `class`, `record`, `struct` o `interface`. |
| **P2** | ¿Qué se considera un **Ítem** dentro de una parte? | Cada método (estático o de instancia) y cada constructor declarado dentro de la parte (incluyendo métodos con cuerpo de expresión `=>`). |
| **P3** | ¿Cómo se cuentan las líneas de código (LOC)? | Se cuentan líneas físicas lógicas de C# excluyendo líneas en blanco, comentarios (`//`, `///`, `/* ... */`) y llaves aisladas (`{` o `}`), según `estandar_conteo.md`. |
| **P4** | ¿Qué entradas debe aceptar el programa? | Un archivo `.cs` individual o una carpeta de proyecto (escaneando recursivamente todos los `.cs`, excluyendo `bin/` y `obj/`). |
| **P5** | ¿Debe incluir la opción de código numerado sugerida en los *Hints* del kit? | Sí, mediante la bandera opcional `--anotar` que imprime cada línea con su número de LOC acumulado a la izquierda (en blanco para comentarios y líneas excluidas). |

---

## 3. Requisitos Funcionales (RF)

| Id | Requisito Funcional | Criterio de Aceptación Verificable |
|---|---|---|
| **RF-01** | Leer un archivo `.cs` o recorrer recursivamente una carpeta de proyecto C#, ignorando `bin/`, `obj/` y `TestResults/`. | Al apuntar a `PSP.01/src/Programa1.Estadistica`, lee exactamente los archivos `.cs` de producción sin incluir generados en `obj/` ni `bin/`. |
| **RF-02** | Contar las líneas de código efectivas (LOC) aplicando estrictamente el Estándar de Conteo. | Omite líneas vacías, comentarios de línea (`//`, `///`), comentarios de bloque (`/* ... */`, incluso multilínea) y llaves solas (`{`, `}`, `};`). |
| **RF-03** | Identificar cada **Parte** (`class`, `record`, `struct`, `interface`) y contar su tamaño individual en LOC. | Detecta correctamente todas las clases y records del Programa 1 (`Nodo`, `ListaEnlazada`, `CalculadoraEstadistica`, `ResultadoEstadistico`, `ConsolaUI`, `LectorArchivoNumeros`, `Aplicacion`, `Program`, excepciones). |
| **RF-04** | Contar el **Número de Ítems** (métodos y constructores) pertenecientes a cada parte. | Cuenta métodos normales, constructores y métodos `=>` dentro de cada parte, sin confundir estructuras de control (`if`, `for`, `foreach`, `while`, `switch`, `catch`, `using`) con métodos. |
| **RF-05** | Calcular y presentar el tamaño total del programa junto con la tabla por partes (formato Tabla 1 del SEI). | Muestra columnas `Parte`, `Ítems`, `LOC Parte` y `Total LOC` alineadas en consola, incluyendo líneas de encabezado/archivo fuera de clases si existen. |
| **RF-06** | Validar rutas y errores de entrada con mensajes claros en español y código de salida `1`. | Ante ruta inexistente, carpeta sin archivos `.cs` o argumentos inválidos, muestra `ERROR: ...` y retorna código de salida `1`. |
| **RF-07** | Soportar ejecución por argumento CLI, modo interactivo y bandera opcional `--anotar`. | `dotnet run -- <ruta>` analiza y muestra la tabla; `dotnet run -- <ruta> --anotar` imprime además las líneas numeradas; sin argumentos pide la ruta por consola. |

---

## 4. Requisitos No Funcionales (RNF)

| Id | Requisito No Funcional | Criterio de Aceptación |
|---|---|---|
| **RNF-01** | **Multiplataforma (.NET 9):** Aplicación de consola en C# ejecutable en Windows y Linux. | Compila con `dotnet build` y corre con `dotnet run` sin dependencias externas. |
| **RNF-02** | **Calidad de Compilación:** Cero advertencias y cumplimiento del estándar propio. | Proyecto configurado con `TreatWarningsAsErrors=true` y `AnalysisLevel=latest-recommended`. |
| **RNF-03** | **Arquitectura en Capas Limpia:** Separación entre Dominio, Infraestructura, Presentación y Aplicación. | El analizador sintáctico/contador (`Dominio/`) opera sobre secuencias de texto (`IEnumerable<string>`) sin depender de disco ni consola. |
| **RNF-04** | **Usabilidad y Formato:** Salida tabular clara en español, sin trazas técnicas crudas. | Tabla legible y mensajes de error comprensibles con prefijo `ERROR:`. |
| **RNF-05** | **Rendimiento:** Análisis rápido de proyectos medianos. | Procesa más de 10 000 líneas de código en menos de 500 ms. |
| **RNF-06** | **Pruebas Automatizadas:** Suite xUnit cubriendo RF-01 a RF-07, casos límite y auto-conteo de P1 y P2. | 100 % de las pruebas pasando con `dotnet test`. |
| **RNF-07** | **Trazabilidad PSP0.1 en Git:** Commits atómicos y ordenados por fase. | Historial secuencial: `planeacion` → `diseno` → `codigo` → `compilacion` → `pruebas` → `postmortem`. |
| **RNF-08** | **Consistencia con PIP #1:** Aplicación verificable de las mejoras propuestas al cerrar el Programa 1. | Revisión previa contra estándar antes de compilar y pruebas núcleo redactadas desde los requisitos. |
