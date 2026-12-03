namespace Programa2.ContadorLoc.Infraestructura;

/// <summary>
/// Explora archivos fuente .cs desde una ruta de archivo o directorio.
/// Cumple con RF-01 y RF-06.
/// </summary>
public static class ExploradorArchivosCodigo
{
    private static readonly HashSet<string> CarpetasExcluidas = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin", "obj", "TestResults", ".git", ".vs"
    };

    /// <summary>
    /// Obtiene la lista ordenada de archivos .cs encontrados en la ruta especificada,
    /// omitiendo directorios generados como bin/ y obj/.
    /// </summary>
    public static IReadOnlyList<string> ObtenerArchivosCSharp(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new RutaInvalidaException("No se proporcionó una ruta de archivo o carpeta válida.");
        }

        if (File.Exists(ruta))
        {
            if (!ruta.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            {
                throw new RutaInvalidaException($"El archivo «{ruta}» no tiene extensión .cs.");
            }

            return [ruta];
        }

        if (!Directory.Exists(ruta))
        {
            throw new RutaInvalidaException($"No se encontró el archivo o carpeta: «{ruta}».");
        }

        var archivos = Directory
            .EnumerateFiles(ruta, "*.cs", SearchOption.AllDirectories)
            .Where(archivo => !PerteneceACarpetaExcluida(ruta, archivo))
            .OrderBy(a => a, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (archivos.Count == 0)
        {
            throw new RutaInvalidaException($"La carpeta «{ruta}» no contiene archivos .cs para analizar.");
        }

        return archivos;
    }

    private static bool PerteneceACarpetaExcluida(string raiz, string rutaArchivo)
    {
        var relativa = Path.GetRelativePath(raiz, rutaArchivo);
        var segmentos = relativa.Split(
            [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar],
            StringSplitOptions.RemoveEmptyEntries);

        for (var i = 0; i < segmentos.Length - 1; i++)
        {
            if (CarpetasExcluidas.Contains(segmentos[i]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Carga el contenido línea por línea de todos los archivos .cs encontrados en la ruta.
    /// </summary>
    public static IReadOnlyList<(string Ruta, IEnumerable<string> Lineas)> CargarArchivos(string ruta)
    {
        var rutas = ObtenerArchivosCSharp(ruta);
        var resultado = new List<(string Ruta, IEnumerable<string> Lineas)>(rutas.Count);

        foreach (var archivo in rutas)
        {
            resultado.Add((archivo, File.ReadAllLines(archivo)));
        }

        return resultado;
    }
}
