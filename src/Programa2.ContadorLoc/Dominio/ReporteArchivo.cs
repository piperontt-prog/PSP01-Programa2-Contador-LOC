namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Consolidado del análisis de un archivo C# individual.
/// Cumple con RF-02, RF-03 y RF-07.
/// </summary>
/// <param name="RutaArchivo">Ruta o nombre del archivo analizado.</param>
/// <param name="TotalLoc">Total de líneas efectivas del archivo.</param>
/// <param name="Partes">Lista de partes detectadas en el archivo.</param>
/// <param name="LineasAnotadas">Detalle línea a línea con conteo acumulado.</param>
public sealed record ReporteArchivo(
    string RutaArchivo,
    int TotalLoc,
    IReadOnlyList<ParteContada> Partes,
    IReadOnlyList<LineaAnotada> LineasAnotadas);
