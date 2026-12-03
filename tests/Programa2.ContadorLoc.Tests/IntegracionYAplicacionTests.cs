using System.Diagnostics;
using Programa2.ContadorLoc.Dominio;
using Programa2.ContadorLoc.Infraestructura;
using Xunit;

namespace Programa2.ContadorLoc.Tests;

public class IntegracionYAplicacionTests
{
    // CP-10: Ruta inexistente muestra ERROR y retorna código 1
    [Fact]
    public void CP10_RutaInexistente_MuestraErrorYRetornaUno()
    {
        using var entrada = new StringReader(string.Empty);
        using var salida = new StringWriter();

        var codigo = Aplicacion.Ejecutar(["ruta_que_no_existe_12345"], entrada, salida);

        Assert.Equal(Aplicacion.ErrorEntrada, codigo);
        Assert.Contains("ERROR:", salida.ToString());
    }

    // CP-11: Explorador excluye carpetas generadas bin/ y obj/
    [Fact]
    public void CP11_ExploradorArchivos_ExcluyeCarpetasBinYObj()
    {
        var raizTemp = Path.Combine(Path.GetTempPath(), "psp2_test_" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(raizTemp, "Dominio"));
            Directory.CreateDirectory(Path.Combine(raizTemp, "obj", "Debug", "net9.0"));
            Directory.CreateDirectory(Path.Combine(raizTemp, "bin", "Debug", "net9.0"));

            File.WriteAllText(Path.Combine(raizTemp, "Dominio", "Real.cs"), "public sealed class Real { }");
            File.WriteAllText(Path.Combine(raizTemp, "obj", "Debug", "net9.0", "Generado.cs"), "class Gen { }");
            File.WriteAllText(Path.Combine(raizTemp, "bin", "Debug", "net9.0", "Copia.cs"), "class Cop { }");

            var archivos = ExploradorArchivosCodigo.ObtenerArchivosCSharp(raizTemp);
            Assert.Single(archivos);
            Assert.EndsWith("Real.cs", archivos[0], StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (Directory.Exists(raizTemp))
            {
                Directory.Delete(raizTemp, true);
            }
        }
    }

    // CP-12: Consola con --anotar imprime tabla y líneas numeradas
    [Fact]
    public void CP12_ConsolaConBanderaAnotar_MuestraTablaYLineasNumeradas()
    {
        var archivoTemp = Path.Combine(Path.GetTempPath(), $"cp12_{Guid.NewGuid():N}.cs");
        try
        {
            File.WriteAllLines(archivoTemp,
            [
                "// comentario",
                "public sealed class Demo",
                "{",
                "    public int Uno() => 1;",
                "}"
            ]);

            using var entrada = new StringReader(string.Empty);
            using var salida = new StringWriter();

            var codigo = Aplicacion.Ejecutar([archivoTemp, "--anotar"], entrada, salida);
            var texto = salida.ToString();

            Assert.Equal(Aplicacion.Exito, codigo);
            Assert.Contains("Demo", texto);
            Assert.Contains("   1 | public sealed class Demo", texto);
            Assert.Contains("   2 |     public int Uno() => 1;", texto);
        }
        finally
        {
            if (File.Exists(archivoTemp))
            {
                File.Delete(archivoTemp);
            }
        }
    }

    // CP-13: Consola sin argumentos solicita la ruta interactivamente
    [Fact]
    public void CP13_ConsolaSinArgumentos_PideRutaInteractiva()
    {
        var archivoTemp = Path.Combine(Path.GetTempPath(), $"cp13_{Guid.NewGuid():N}.cs");
        try
        {
            File.WriteAllText(archivoTemp, "public sealed class Prueba { public void Ir() { } }");
            using var entrada = new StringReader(archivoTemp + Environment.NewLine);
            using var salida = new StringWriter();

            var codigo = Aplicacion.Ejecutar([], entrada, salida);

            Assert.Equal(Aplicacion.Exito, codigo);
            Assert.Contains("Prueba", salida.ToString());
        }
        finally
        {
            if (File.Exists(archivoTemp))
            {
                File.Delete(archivoTemp);
            }
        }
    }

    // CP-14: Conteo real del Programa 1 (requisito obligatorio del Assignment Kit SEI)
    [Fact]
    public void CP14_ConteoPrograma1_DetectaPartesYCalculaTotalLoc()
    {
        var rutaP1 = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "PSP.01", "src", "Programa1.Estadistica"));
        if (!Directory.Exists(rutaP1))
        {
            rutaP1 = @"c:\Users\piper\Downloads\PSP.01\src\Programa1.Estadistica";
        }

        Assert.True(Directory.Exists(rutaP1), $"No se encontró el Programa 1 en {rutaP1}");

        var archivos = ExploradorArchivosCodigo.CargarArchivos(rutaP1);
        var reporte = AnalizadorCodigoCSharp.AnalizarPrograma(rutaP1, archivos);

        Assert.Equal(10, reporte.TotalArchivos);
        Assert.Equal(10, reporte.Partes.Count);
        Assert.Contains(reporte.Partes, p => p.Nombre == "ListaEnlazada");
        Assert.Contains(reporte.Partes, p => p.Nombre == "CalculadoraEstadistica" && p.CantidadItems == 3);
        Assert.True(reporte.TotalLoc > 100);
    }

    // CP-15: Auto-conteo del Programa 2 y verificación de rendimiento (< 500 ms)
    [Fact]
    public void CP15_AutoConteoPrograma2_CompletoYRapido()
    {
        var rutaP2 = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Programa2.ContadorLoc"));
        Assert.True(Directory.Exists(rutaP2), $"No se encontró el Programa 2 en {rutaP2}");

        var sw = Stopwatch.StartNew();
        var archivos = ExploradorArchivosCodigo.CargarArchivos(rutaP2);
        var reporte = AnalizadorCodigoCSharp.AnalizarPrograma(rutaP2, archivos);
        sw.Stop();

        Assert.True(reporte.TotalArchivos >= 10);
        Assert.Contains(reporte.Partes, p => p.Nombre == "AnalizadorCodigoCSharp");
        Assert.Contains(reporte.Partes, p => p.Nombre == "LimpiadorComentarios");
        Assert.Contains(reporte.Partes, p => p.Nombre == "DetectorElementosCSharp");
        Assert.True(sw.ElapsedMilliseconds < 500, $"El análisis tomó {sw.ElapsedMilliseconds} ms.");
    }
}
