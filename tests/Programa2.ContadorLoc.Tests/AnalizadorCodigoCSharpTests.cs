using Programa2.ContadorLoc.Dominio;
using Xunit;

namespace Programa2.ContadorLoc.Tests;

public class AnalizadorCodigoCSharpTests
{
    // CP-01: Líneas vacías, comentarios //, /// y llaves solas no suman LOC
    [Fact]
    public void CP01_ComentariosYLLavesSolas_CeroLoc()
    {
        string[] lineas =
        [
            "",
            "   ",
            "// comentario simple",
            "/// <summary>XML doc</summary>",
            "{",
            "}",
            "};"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Vacio.cs", lineas);
        Assert.Equal(0, reporte.TotalLoc);
        Assert.Empty(reporte.Partes);
    }

    // CP-02: Comentarios de bloque multilínea /* ... */ se excluyen correctamente
    [Fact]
    public void CP02_ComentariosBloqueMultilinea_Excluidos()
    {
        string[] lineas =
        [
            "namespace Demo;",
            "/* inicio de bloque",
            "   línea intermedia comentada",
            "   fin de bloque */",
            "public sealed class Ejemplo",
            "{",
            "    public int Valor { get; } /* comentario en línea */",
            "}"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Ejemplo.cs", lineas);
        Assert.Equal(3, reporte.TotalLoc);
        Assert.Single(reporte.Partes);
        Assert.Equal(2, reporte.Partes[0].TamanoLoc);
    }

    // CP-03: Código con comentario al final de línea cuenta como 1 LOC
    [Fact]
    public void CP03_CodigoConComentarioFinal_CuentaUnaLoc()
    {
        var limpiador = new LimpiadorComentarios();
        var limpia = limpiador.LimpiarLinea("    int x = 1; // comentario final");
        Assert.Equal("int x = 1;", limpia);
        Assert.False(LimpiadorComentarios.EsSoloLlavesOSignos(limpia));
    }

    // CP-04: Traza de escritorio sobre Nodo.cs del Programa 1 (1 ítem, 6 LOC parte, 7 LOC archivo)
    [Fact]
    public void CP04_TrazaNodoPrograma1_CoincideConDiseno()
    {
        string[] lineas =
        [
            "namespace Programa1.Estadistica.Dominio;",
            "",
            "/// <summary>Nodo</summary>",
            "public sealed class Nodo",
            "{",
            "    public double Valor { get; }",
            "    public Nodo? Siguiente { get; set; }",
            "    public Nodo(double valor)",
            "    {",
            "        Valor = valor;",
            "        Siguiente = null;",
            "    }",
            "}"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Nodo.cs", lineas);
        Assert.Equal(7, reporte.TotalLoc);
        Assert.Single(reporte.Partes);
        Assert.Equal("Nodo", reporte.Partes[0].Nombre);
        Assert.Equal("class", reporte.Partes[0].TipoParte);
        Assert.Equal(1, reporte.Partes[0].CantidadItems);
        Assert.Equal(6, reporte.Partes[0].TamanoLoc);
    }

    // CP-05: Estructuras de control (if, for, foreach, catch) no se cuentan como ítems
    [Fact]
    public void CP05_EstructurasDeControl_NoSeCuentanComoItems()
    {
        string[] lineas =
        [
            "public sealed class Procesador",
            "{",
            "    public int Sumar(int[] datos)",
            "    {",
            "        var total = 0;",
            "        foreach (var n in datos)",
            "        {",
            "            if (n > 0)",
            "            {",
            "                total += n;",
            "            }",
            "        }",
            "        return total;",
            "    }",
            "    private static void Validar()",
            "    {",
            "        try",
            "        {",
            "            for (var i = 0; i < 3; i++)",
            "            {",
            "                _ = i;",
            "            }",
            "        }",
            "        catch (InvalidOperationException)",
            "        {",
            "            throw;",
            "        }",
            "    }",
            "}"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Procesador.cs", lineas);
        Assert.Single(reporte.Partes);
        Assert.Equal(2, reporte.Partes[0].CantidadItems);
    }

    // CP-06: Cadenas con "//" dentro de comillas no se truncan como comentarios
    [Fact]
    public void CP06_CadenaConDobleBarra_NoSeTrunca()
    {
        var limpiador = new LimpiadorComentarios();
        var limpia = limpiador.LimpiarLinea("    var url = \"https://github.com/ejemplo\"; // nota");
        Assert.Equal("var url = \"https://github.com/ejemplo\";", limpia);
    }

    // CP-07: Record posicional de una línea se detecta como parte record de 1 LOC y 0 ítems
    [Fact]
    public void CP07_RecordPosicionalUnaLinea_DetectadoCorrectamente()
    {
        string[] lineas =
        [
            "namespace Demo;",
            "public sealed record Resultado(int Cantidad, double Media);"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Resultado.cs", lineas);
        Assert.Equal(2, reporte.TotalLoc);
        Assert.Single(reporte.Partes);
        Assert.Equal("Resultado", reporte.Partes[0].Nombre);
        Assert.Equal("record", reporte.Partes[0].TipoParte);
        Assert.Equal(0, reporte.Partes[0].CantidadItems);
        Assert.Equal(1, reporte.Partes[0].TamanoLoc);
    }

    // CP-08: Clases anidadas se registran como partes independientes
    [Fact]
    public void CP08_ClaseAnidada_DetectaAmbasPartes()
    {
        string[] lineas =
        [
            "public sealed class Externa",
            "{",
            "    public void Ejecutar()",
            "    {",
            "        _ = new Interna();",
            "    }",
            "    private sealed class Interna",
            "    {",
            "        public int Valor() => 1;",
            "    }",
            "}"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Anidada.cs", lineas);
        Assert.Equal(2, reporte.Partes.Count);
        Assert.Contains(reporte.Partes, p => p.Nombre == "Externa" && p.CantidadItems == 1);
        Assert.Contains(reporte.Partes, p => p.Nombre == "Interna" && p.CantidadItems == 1);
    }

    // CP-09: Propiedad con => no cuenta como ítem, pero método con => sí cuenta
    [Fact]
    public void CP09_PropiedadVsMetodoConExpresionLambda()
    {
        string[] lineas =
        [
            "public sealed class Coleccion",
            "{",
            "    public int Cantidad { get; private set; }",
            "    public bool EstaVacia => Cantidad == 0;",
            "    public int ObtenerDoble() => Cantidad * 2;",
            "}"
        ];

        var reporte = AnalizadorCodigoCSharp.AnalizarArchivo("Coleccion.cs", lineas);
        Assert.Single(reporte.Partes);
        Assert.Equal(1, reporte.Partes[0].CantidadItems);
        Assert.Equal(4, reporte.Partes[0].TamanoLoc);
    }
}
