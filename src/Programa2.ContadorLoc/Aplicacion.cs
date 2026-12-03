using Programa2.ContadorLoc.Dominio;
using Programa2.ContadorLoc.Infraestructura;
using Programa2.ContadorLoc.Presentacion;

namespace Programa2.ContadorLoc;

/// <summary>
/// Orquestador principal de la aplicación de conteo LOC.
/// Cumple con RF-06 y RF-07.
/// </summary>
public static class Aplicacion
{
    /// <summary>Código de salida cuando el análisis culmina sin errores.</summary>
    public const int Exito = 0;

    /// <summary>Código de salida cuando ocurre un error de ruta o entrada.</summary>
    public const int ErrorEntrada = 1;

    private const string BanderaAnotar = "--anotar";

    /// <summary>Ejecuta el flujo completo de lectura, análisis y presentación.</summary>
    public static int Ejecutar(string[] args, TextReader entrada, TextWriter salida)
    {
        ArgumentNullException.ThrowIfNull(args);
        var ui = new ConsolaUI(entrada, salida);
        ui.MostrarEncabezado();

        var mostrarAnotado = args.Any(a => a.Equals(BanderaAnotar, StringComparison.OrdinalIgnoreCase));
        var ruta = args.FirstOrDefault(a => !a.StartsWith("--", StringComparison.Ordinal)) ?? ui.PedirRuta();

        try
        {
            var archivos = ExploradorArchivosCodigo.CargarArchivos(ruta);
            var reporte = AnalizadorCodigoCSharp.AnalizarPrograma(ruta, archivos);
            ui.MostrarReporte(reporte, mostrarAnotado);
            return Exito;
        }
        catch (RutaInvalidaException ex)
        {
            ui.MostrarError(ex.Message);
            return ErrorEntrada;
        }
    }
}
