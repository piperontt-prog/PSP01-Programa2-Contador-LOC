namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Motor de conteo de líneas efectivas (LOC), partes e ítems para archivos fuente C#.
/// Cumple con RF-02, RF-03, RF-04 y RNF-03 (sin dependencias de disco ni consola).
/// </summary>
public static class AnalizadorCodigoCSharp
{
    /// <summary>
    /// Analiza un archivo fuente C# línea por línea aplicando el Estándar de Conteo.
    /// </summary>
    public static ReporteArchivo AnalizarArchivo(string rutaArchivo, IEnumerable<string> lineas)
    {
        ArgumentNullException.ThrowIfNull(rutaArchivo);
        ArgumentNullException.ThrowIfNull(lineas);

        var limpiador = new LimpiadorComentarios();
        var pilaPartes = new Stack<ParteEnConstruccion>();
        var partesCompletadas = new List<ParteContada>();
        var lineasAnotadas = new List<LineaAnotada>();

        var totalLocArchivo = 0;
        var nivelLlaves = 0;
        var numeroFisico = 0;

        foreach (var lineaOriginal in lineas)
        {
            numeroFisico++;
            var limpia = limpiador.LimpiarLinea(lineaOriginal);
            var (abiertas, cerradas) = LimpiadorComentarios.ContarLlaves(limpia);
            var cuentaLoc = !LimpiadorComentarios.EsSoloLlavesOSignos(limpia);

            if (cuentaLoc)
            {
                totalLocArchvio++;
                ProcesarLineaEfectiva(limpia, abiertas, nivelLlaves, rutaArchivo, pilaPartes, partesCompletadas);
            }

            nivelLlaves = Math.Max(0, nivelLlaves + abiertas - cerradas);
            ActualizarEstadoPartes(nivelLlaves, rutaArchivo, pilaPartes, partesCompletadas);

            lineasAnotadas.Add(new LineaAnotada(numeroFisico, cuentaLoc ? totalLocArchivo : null, lineaOriginal));
        }

        CerrarPartesPendientes(rutaArchivo, pilaPartes, partesCompletadas);
        return new ReporteArchivo(rutaArchivo, totalLocArchivo, partesCompletadas, lineasAnotadas);
    }

    /// <summary>
    /// Analiza un conjunto de archivos C# y consolida las métricas totales del programa.
    /// </summary>
    public static ReportePrograma AnalizarPrograma(
        string rutaAnalizada,
        IEnumerable<(string Ruta, IEnumerable<string> Lineas)> archivos)
    {
        ArgumentNullException.ThrowIfNull(rutaAnalizada);
        ArgumentNullException.ThrowIfNull(archivos);

        var reportesArchivo = new List<ReporteArchivo>();
        var todasLasPartes = new List<ParteContada>();
        var totalLoc = 0;

        foreach (var (ruta, lineas) in archivos)
        {
            var reporte = AnalizarArchivo(ruta, lineas);
            reportesArchivo.Add(reporte);
            todasLasPartes.AddRange(reporte.Partes);
            totalLoc += reporte.TotalLoc;
        }

        var partesOrdenadas = todasLasPartes
            .OrderBy(p => p.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var totalItems = partesOrdenadas.Sum(p => p.CantidadItems);
        return new ReportePrograma(
            rutaAnalizada,
            reportesArchivo.Count,
            totalLoc,
            totalItems,
            partesOrdenadas,
            reportesArchivo);
    }

    private static void ProcesarLineaEfectiva(
        string limpia,
        int abiertas,
        int nivelLlaves,
        string rutaArchivo,
        Stack<ParteEnConstruccion> pilaPartes,
        List<ParteContada> partesCompletadas)
    {
        if (DetectorElementosCSharp.IntentarDetectarParte(limpia, out var tipoParte, out var nombreParte))
        {
            var esUnaLinea = limpia.EndsWith(';') && abiertas == 0;
            if (esUnaLinea)
            {
                partesCompletadas.Add(new ParteContada(nombreParte, tipoParte, 0, 1, Path.GetFileName(rutaArchivo)));
            }
            else
            {
                pilaPartes.Push(new ParteEnConstruccion(nombreParte, tipoParte, nivelLlaves + 1));
            }

            return;
        }

        if (pilaPartes.Count == 0)
        {
            return;
        }

        var parteActual = pilaPartes.Peek();
        parteActual.TamanoLoc++;

        if (parteActual.CuerpoAbierto
            && nivelLlaves == parteActual.NivelMiembros
            && DetectorElementosCSharp.EsDeclaracionDeItem(limpia))
        {
            parteActual.CantidadItems++;
        }
    }

    private static void ActualizarEstadoPartes(
        int nivelLlaves,
        string rutaArchivo,
        Stack<ParteEnConstruccion> pilaPartes,
        List<ParteContada> partesCompletadas)
    {
        foreach (var parte in pilaPartes)
        {
            if (nivelLlaves >= parte.NivelMiembros)
            {
                parte.CuerpoAbierto = true;
            }
        }

        while (pilaPartes.Count > 0 && pilaPartes.Peek().CuerpoAbierto && nivelLlaves < pilaPartes.Peek().NivelMiembros)
        {
            var cerrada = pilaPartes.Pop();
            partesCompletadas.Add(cerrada.Construir(rutaArchivo));
        }
    }

    private static void CerrarPartesPendientes(
        string rutaArchivo,
        Stack<ParteEnConstruccion> pilaPartes,
        List<ParteContada> partesCompletadas)
    {
        while (pilaPartes.Count > 0)
        {
            partesCompletadas.Add(pilaPartes.Pop().Construir(rutaArchivo));
        }
    }

    private sealed class ParteEnConstruccion
    {
        public string Nombre { get; }
        public string TipoParte { get; }
        public int NivelMiembros { get; }
        public bool CuerpoAbierto { get; set; }
        public int CantidadItems { get; set; }
        public int TamanoLoc { get; set; } = 1;

        public ParteEnConstruccion(string nombre, string tipoParte, int nivelMiembros)
        {
            Nombre = nombre;
            TipoParte = tipoParte;
            NivelMiembros = nivelMiembros;
        }

        public ParteContada Construir(string rutaArchivo) =>
            new(Nombre, TipoParte, CantidadItems, TamanoLoc, Path.GetFileName(rutaArchivo));
    }
}
