using System.Globalization;
using Programa2.ContadorLoc.Dominio;

namespace Programa2.ContadorLoc.Presentacion;

/// <summary>
/// Interfaz de usuario de consola para mostrar la Tabla 1 del SEI y el código anotado opcional.
/// Cumple con RF-05, RF-07, RNF-04 y E-15.
/// </summary>
public sealed class ConsolaUI
{
    private readonly TextReader _entrada;
    private readonly TextWriter _salida;

    /// <summary>Inicializa la interfaz con los flujos de entrada y salida inyectados.</summary>
    public ConsolaUI(TextReader entrada, TextWriter salida)
    {
        _entrada = entrada ?? throw new ArgumentNullException(nameof(entrada));
        _salida = salida ?? throw new ArgumentNullException(nameof(salida));
    }

    /// <summary>Muestra el encabezado institucional del Programa 2.</summary>
    public void MostrarEncabezado()
    {
        _salida.WriteLine("======================================================================");
        _salida.WriteLine(" PSP0.1 · Programa 2 — Contador de LOC, Partes e Ítems (C#)");
        _salida.WriteLine("======================================================================");
    }

    /// <summary>Solicita la ruta de archivo o carpeta por consola.</summary>
    public string PedirRuta()
    {
        _salida.Write("Ruta del archivo .cs o carpeta del proyecto: ");
        return _entrada.ReadLine()?.Trim() ?? string.Empty;
    }

    /// <summary>Presenta el informe tabular formato Tabla 1 del Assignment Kit SEI.</summary>
    public void MostrarReporte(ReportePrograma reporte, bool mostrarAnotado)
    {
        ArgumentNullException.ThrowIfNull(reporte);
        _salida.WriteLine($"Ruta analizada : {reporte.RutaAnalizada}");
        _salida.WriteLine($"Archivos .cs   : {FormatearEntero(reporte.TotalArchivos)}");
        _salida.WriteLine();
        _salida.WriteLine($"{"Parte (Clase/Tipo)",-30} {"Tipo",-10} {"Ítems",6} {"LOC Parte",10} {"Total LOC",10}");
        _salida.WriteLine(new string('-', 70));

        var sumaPartes = 0;
        foreach (var parte in reporte.Partes)
        {
            sumaPartes += parte.TamanoLoc;
            _salida.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "{0,-30} {1,-10} {2,6} {3,10}",
                Recortar(parte.Nombre, 30),
                parte.TipoParte,
                parte.CantidadItems,
                parte.TamanoLoc));
        }

        _salida.WriteLine(new string('-', 70));
        _salida.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            "{0,-41} {1,6} {2,10} {3,10}",
            $"Total partes: {reporte.Partes.Count}",
            reporte.TotalItems,
            sumaPartes,
            reporte.TotalLoc));

        if (mostrarAnotado)
        {
            MostrarCodigoAnotado(reporte);
        }
    }

    /// <summary>Muestra un mensaje de error claro al usuario.</summary>
    public void MostrarError(string mensaje)
    {
        _salida.WriteLine($"ERROR: {mensaje}");
    }

    private void MostrarCodigoAnotado(ReportePrograma reporte)
    {
        foreach (var archivo in reporte.Archivos)
        {
            _salida.WriteLine();
            _salida.WriteLine($"--- Archivo: {Path.GetFileName(archivo.RutaArchivo)} ({FormatearEntero(archivo.TotalLoc)} LOC) ---");
            foreach (var linea in archivo.LineasAnotadas)
            {
                var marca = linea.NumeroLoc.HasValue
                    ? linea.NumeroLoc.Value.ToString(CultureInfo.InvariantCulture).PadLeft(4)
                    : "    ";
                _salida.WriteLine($"{marca} | {linea.ContenidoOriginal}");
            }
        }
    }

    private static string FormatearEntero(int valor) =>
        valor.ToString(CultureInfo.InvariantCulture);

    private static string Recortar(string texto, int maximo) =>
        texto.Length <= maximo ? texto : texto[..(maximo - 1)] + "…";
}
