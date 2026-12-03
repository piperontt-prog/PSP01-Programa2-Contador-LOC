# Pseudocódigo y Traza de Escritorio (PSP0.1 · Programa 2)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 · Fase de Diseño (DLD)  
**Fecha:** 3 de diciembre de 2026  

---

## 1. Pseudocódigo en Español Estructurado

### 1.1 Limpiador de Comentarios y Evaluador de Llaves (`LimpiadorComentarios`)

```text
CLASE LimpiadorComentarios
    ATRIBUTO PRIVADO:
        _enComentarioBloque: booleano ← FALSO

    FUNCIÓN LimpiarLinea(lineaOriginal: texto) : texto
        resultado ← cadena vacía
        enCadena ← FALSO
        enCadenaLiteral ← FALSO   // @"..."
        enCaracter ← FALSO        // '...'
        i ← 0

        MIENTRAS i < LONGITUD(lineaOriginal) HACER
            c ← lineaOriginal[i]
            siguiente ← SI (i + 1 < LONGITUD) ENTONCES lineaOriginal[i + 1] SINO '\0'

            SI _enComentarioBloque ENTONCES
                SI c == '*' Y siguiente == '/' ENTONCES
                    _enComentarioBloque ← FALSO
                    i ← i + 2
                SINO
                    i ← i + 1
                FIN SI
                CONTINUAR
            FIN SI

            SI enCadena O enCadenaLiteral O enCaracter ENTONCES
                AGREGAR c A resultado
                // Gestionar escapes y cierre de literal...
                i ← i + 1
                CONTINUAR
            FIN SI

            SI c == '/' Y siguiente == '/' ENTONCES
                TERMINAR BUCLE   // El resto de la línea es comentario // o ///
            FIN SI

            SI c == '/' Y siguiente == '*' ENTONCES
                _enComentarioBloque ← VERDADERO
                i ← i + 2
                CONTINUAR
            FIN SI

            SI c == '@' Y siguiente == '"' ENTONCES
                enCadenaLiteral ← VERDADERO
                AGREGAR '@"' A resultado
                i ← i + 2
                CONTINUAR
            FIN SI

            SI c == '"' ENTONCES enCadena ← VERDADERO
            SI c == '\'' ENTONCES enCaracter ← VERDADERO

            AGREGAR c A resultado
            i ← i + 1
        FIN MIENTRAS

        RETORNAR RECORTAR(resultado)
    FIN FUNCIÓN

    FUNCIÓN EsSoloLlavesOSignos(codigoLimpio: texto) : booleano
        SI codigoLimpio ESTÁ VACÍO ENTONCES RETORNAR VERDADERO
        SI codigoLimpio SOLO CONTIENE caracteres en {'{', '}', ';', ')', ']', ','} ENTONCES
            RETORNAR VERDADERO
        FIN SI
        RETORNAR FALSO
    FIN FUNCIÓN
FIN CLASE
```

---

### 1.2 Detector de Partes e Ítems C# (`DetectorElementosCSharp`)

```text
MÓDULO DetectorElementosCSharp
    PALABRAS_RESERVADAS_CONTROL ← { "if", "else", "for", "foreach", "while", "switch",
                                    "catch", "using", "lock", "return", "throw", "new",
                                    "case", "yield", "namespace", "class", "record",
                                    "struct", "interface", "enum", "delegate" }

    FUNCIÓN IntentarDetectarParte(codigoLimpio: texto, SALIDA tipoParte, SALIDA nombreParte) : booleano
        SI codigoLimpio COINCIDE CON REGEX "(class|record(\s+(class|struct))?|struct|interface)\s+([A-Za-z_]\w*)" ENTONCES
            tipoParte ← grupoTipo
            nombreParte ← grupoNombre
            RETORNAR VERDADERO
        FIN SI
        RETORNAR FALSO
    FIN FUNCIÓN

    FUNCIÓN EsDeclaracionDeItem(codigoLimpio: texto) : booleano
        SI codigoLimpio COMIENZA CON '[' ENTONCES RETORNAR FALSO   // Atributo [Fact]
        indiceParentesis ← POSICIÓN DE '(' EN codigoLimpio
        SI indiceParentesis <= 0 ENTONCES RETORNAR FALSO

        antesParentesis ← SUBCADENA(codigoLimpio, 0, indiceParentesis)
        // Descartar asignaciones de campos/variables como: private readonly Regex _r = new(...)
        SI antesParentesis CONTIENE '=' ENTONCES RETORNAR FALSO

        primeraPalabra ← PRIMERA_PALABRA(antesParentesis)
        SI primeraPalabra ESTÁ EN PALABRAS_RESERVADAS_CONTROL ENTONCES RETORNAR FALSO

        // Descartar invocaciones directas o declaraciones de propiedades get/set
        SI antesParentesis CONTIENE '.' Y NO CONTIENE ESPACIOS ENTONCES RETORNAR FALSO

        RETORNAR VERDADERO
    FIN FUNCIÓN
FIN MÓDULO
```

---

### 1.3 Analizador Principal (`AnalizadorCodigoCSharp`)

```text
MÓDULO AnalizadorCodigoCSharp

    FUNCIÓN AnalizarArchivo(rutaArchivo: texto, lineas: secuencia de textos) : ReporteArchivo
        limpiador ← NUEVO LimpiadorComentarios()
        pilaPartes ← NUEVA Pila de ParteEnConstruccion
        partesCompletadas ← NUEVA Lista de ParteContada
        lineasAnotadas ← NUEVA Lista de LineaAnotada
        totalLocArchivo ← 0
        nivelLlaves ← 0
        numeroFisico ← 0

        PARA CADA lineaOriginal EN lineas HACER
            numeroFisico ← numeroFisico + 1
            limpia ← limpiador.LimpiarLinea(lineaOriginal)
            (abiertas, cerradas) ← limpiador.ContarLlaves(limpia)
            cuentaLoc ← NO limpiador.EsSoloLlavesOSignos(limpia)

            SI cuentaLoc ENTONCES
                totalLocArchivo ← totalLocArchivo + 1

                SI DetectorElementosCSharp.IntentarDetectarParte(limpia, tipoParte, nombreParte) ENTONCES
                    esRecordUnaLinea ← limpia TERMINA CON ';' Y abiertas == 0
                    SI esRecordUnaLinea ENTONCES
                        AGREGAR ParteContada(nombreParte, tipoParte, 0, 1, rutaArchivo) A partesCompletadas
                    SINO
                        APILAR ParteEnConstruccion(nombreParte, tipoParte, nivelLlaves + 1, 0, 1) EN pilaPartes
                    FIN SI
                SINO SI pilaPartes NO ESTÁ VACÍA ENTONCES
                    parteActual ← TOPE(pilaPartes)
                    parteActual.TamanoLoc ← parteActual.TamanoLoc + 1

                    SI nivelLlaves == parteActual.NivelMiembros Y DetectorElementosCSharp.EsDeclaracionDeItem(limpia) ENTONCES
                        parteActual.CantidadItems ← parteActual.CantidadItems + 1
                    FIN SI
                FIN SI
            FIN SI

            nivelLlaves ← nivelLlaves + abiertas - cerradas

            MIENTRAS pilaPartes NO ESTÁ VACÍA Y nivelLlaves < TOPE(pilaPartes).NivelMiembros Y (abiertas > 0 O cerradas > 0) HACER
                terminada ← DESAPILAR(pilaPartes)
                AGREGAR terminada.Construir(rutaArchivo) A partesCompletadas
            FIN MIENTRAS

            locAnotada ← SI cuentaLoc ENTONCES totalLocArchivo SINO NULO
            AGREGAR LineaAnotada(numeroFisico, locAnotada, lineaOriginal) A lineasAnotadas
        FIN PARA CADA

        RETORNAR ReporteArchivo(rutaArchivo, totalLocArchivo, partesCompletadas, lineasAnotadas)
    FIN FUNCIÓN
FIN MÓDULO
```

---

## 2. Traza de Escritorio Manual (Con `Nodo.cs` del Programa 1)

Se simula manualmente el algoritmo sobre el archivo real `src/Programa1.Estadistica/Dominio/Nodo.cs` del Programa 1:

| Línea Física | Contenido Original | ¿Cuenta LOC? | `nivelLlaves` (después) | Parte Activa | Acción en Contador |
|:---:|---|:---:|:---:|---|---|
| 1 | `namespace Programa1.Estadistica.Dominio;` | **Sí (1)** | 0 | Ninguna | `totalLoc = 1` (nivel archivo) |
| 2 | *(vacía)* | No | 0 | Ninguna | Omitida |
| 3–7 | `/// <summary> ...` | No | 0 | Ninguna | Comentarios XML omitidos |
| 8 | `public sealed class Nodo` | **Sí (2)** | 0 | **Nodo** (espera `{`) | Detecta parte `Nodo` (`TamanoLoc = 1`) |
| 9 | `{` | No | 1 | `Nodo` (miembros en nivel 1) | Llave sola omitida |
| 10 | `/// <summary>...` | No | 1 | `Nodo` | Omitida |
| 11 | `public double Valor { get; }` | **Sí (3)** | 1 | `Nodo` (`TamanoLoc = 2`) | Propiedad (no tiene `(` $\to$ 0 ítems) |
| 12–13 | *(vacía + comentario)* | No | 1 | `Nodo` | Omitidas |
| 14 | `public Nodo? Siguiente { get; set; }` | **Sí (4)** | 1 | `Nodo` (`TamanoLoc = 3`) | Propiedad |
| 15–19 | *(vacía + comentario XML)* | No | 1 | `Nodo` | Omitidas |
| 20 | `public Nodo(double valor)` | **Sí (5)** | 1 | `Nodo` (`TamanoLoc = 4`, **`Items = 1`**) | Constructor detectado en nivel 1 |
| 21 | `{` | No | 2 | `Nodo` | Llave sola omitida |
| 22 | `Valor = valor;` | **Sí (6)** | 2 | `Nodo` (`TamanoLoc = 5`) | Sentencia dentro de método |
| 23 | `Siguiente = null;` | **Sí (7)** | 2 | `Nodo` (`TamanoLoc = 6`) | Sentencia dentro de método |
| 24 | `}` | No | 1 | `Nodo` | Cierra constructor |
| 25 | `}` | No | 0 | *(se cierra `Nodo`)* | Cierra parte `Nodo`: **1 ítem, 6 LOC** |

**Resultado de la traza manual sobre `Nodo.cs`:**
- Parte `Nodo` (`class`): **1 ítem**, **6 LOC**.
- Total del archivo `Nodo.cs`: **7 LOC** (6 LOC de la clase + 1 LOC de `namespace`).
- **Hallazgo crítico de la traza:** Se comprobó que en la línea 8 (`public sealed class Nodo`), la llave `{` aparece en la línea 9 (estilo Allman), por lo que la condición de cierre de la parte solo debe dispararse **después** de que la parte ya haya abierto su cuerpo (`cuerpoAbierto = true`), evitando cerrarla prematuramente en la misma línea 8. Esta validación se incorporó directamente en el diseño antes de codificar.
