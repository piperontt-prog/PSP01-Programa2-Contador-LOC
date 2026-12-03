# Diseño de Casos de Prueba (PSP0.1 · Programa 2)

**Proyecto:** Programa 2 · Contador de LOC, Partes e Ítems  
**Proceso:** PSP0.1 · Fase de Pruebas  
**Fecha:** 3 de diciembre de 2026  

---

## Matriz de Casos de Prueba (CP-01 a CP-15)

| Id | Requisito | Técnica | Entrada | Resultado Esperado |
|:---:|---|---|---|---|
| **CP-01** | RF-02 | Estándar Conteo | Líneas vacías, `//`, `///` y llaves solas `{` `}` | Total LOC = `0` |
| **CP-02** | RF-02 | Comentario bloque | Bloque `/* ... */` multilínea mezclado con código | Solo cuentan las líneas con código fuera del bloque |
| **CP-03** | RF-02 | Código + comentario | `int x = 1; // comentario final` | Cuenta como `1` LOC |
| **CP-04** | RF-03, RF-04 | Traza manual (`Nodo.cs`) | Código exacto de `Nodo.cs` (Programa 1) | Parte `Nodo` (`class`): `1` ítem, `6` LOC; Archivo: `7` LOC |
| **CP-05** | RF-03, RF-04 | Múltiples métodos y control | Clase con 2 métodos, `if`, `for`, `foreach`, `catch` | `2` ítems (no cuenta estructuras de control como ítems) |
| **CP-06** | RF-02 | Cadenas con `//` | `var url = "https://github.com/ejemplo";` | Preserva la cadena intacta sin truncar por `//` (`1` LOC) |
| **CP-07** | RF-03 | `record` posicional | `public sealed record Resultado(int N, double M);` | Detecta parte `Resultado` (`record`), `0` ítems, `1` LOC |
| **CP-08** | RF-03, RF-04 | Clase anidada | Clase externa con clase privada interna | Reporta ambas partes con sus LOC e ítems exactos |
| **CP-09** | RF-04 | Método `=>` vs propiedad `=>` | Propiedad `EstaVacia => ...` y método `Get() => ...` | Solo el método `Get()` cuenta como ítem (`1` ítem) |
| **CP-10** | RF-06 | Ruta inexistente | `ruta_inexistente_xyz` | Lanza `RutaInvalidaException`; consola muestra `ERROR:` y código `1` |
| **CP-11** | RF-01 | Exclusión `bin/` y `obj/` | Carpeta temporal con `.cs` válido + `.cs` en `obj/` y `bin/` | Solo devuelve el `.cs` válido; ignora `obj/` y `bin/` |
| **CP-12** | RF-07 | Consola con `--anotar` | Archivo `.cs` ejecutado con `--anotar` | Imprime Tabla SEI y líneas numeradas; código de salida `0` |
| **CP-13** | RF-07 | Consola interactiva | Sin argumentos CLI; ruta leída por `TextReader` | Solicita ruta, muestra Tabla SEI y retorna `0` |
| **CP-14** | RF-01..RF-05 | **Requisito Kit SEI (P1)** | Carpeta `src/Programa1.Estadistica` del Programa 1 | Detecta las 10 partes del Programa 1 y calcula su Total LOC |
| **CP-15** | RF-01..RF-05, RNF-05 | **Requisito Kit SEI (P2)** | Carpeta `src/Programa2.ContadorLoc` del Programa 2 | Auto-conteo completo de todas sus partes en `< 500 ms` |
