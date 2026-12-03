namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Reporte global de conteo de un programa completo (uno o varios archivos C#).
/// Cumple con RF-05 (Tabla 1 del Assignment Kit SEI).
/// </summary>
/// <param name="RutaAnalizada">Ruta de archivo o carpeta evaluada.</param>
/// <param name="TotalArchivos">Cantidad total de archivos .cs procesados.</param>
/// <param name="TotalLoc">Tamaño total del programa en líneas efectivas (LOC).</param>
/// <param name="TotalItems">Cantidad total de ítems (métodos y constructores).</param>
/// <param name="Partes">Todas las partes encontradas ordenadas alfabéticamente.</param>
/// <param name="Archivos">Reportes individuales por archivo.</param>
public sealed record ReportePrograma(
    string RutaAnalizada,
    int TotalArchivos,
    int TotalLoc,
    int TotalItems,
    IReadOnlyList<ParteContada> Partes,
    IReadOnlyList<ReporteArchivo> Archivos);
