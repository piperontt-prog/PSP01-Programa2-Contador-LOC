using System.Text.RegularExpressions;

namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Identifica declaraciones de partes (class, record, struct, interface) e ítems (métodos y constructores).
/// Cumple con RF-03 y RF-04.
/// </summary>
public static class DetectorElementosCSharp
{
    private static readonly Regex ExpresionParte = new(
        @"\b(?<tipo>class|record(?:\s+(?:class|struct))?|struct|interface)\s+(?<nombre>[A-Za-z_][A-Za-z0-9_]*)",
        RegexOptions.Compiled);

    private static readonly HashSet<string> PalabrasReservadasControl = new(StringComparer.Ordinal)
    {
        "if", "else", "for", "foreach", "while", "switch", "catch", "using",
        "lock", "return", "throw", "new", "case", "yield", "var", "namespace",
        "class", "record", "struct", "interface", "enum", "delegate", "where"
    };

    /// <summary>
    /// Intenta detectar una declaración de parte (clase, record, struct o interfaz) en la línea.
    /// </summary>
    public static bool IntentarDetectarParte(string codigoLimpio, out string tipoParte, out string nombreParte)
    {
        ArgumentNullException.ThrowIfNull(codigoLimpio);
        var coincidencia = ExpresionParte.Match(codigoLimpio);
        if (!coincidencia.Success || codigoLimpio.StartsWith('['))
        {
            tipoParte = string.Empty;
            nombreParte = string.Empty;
            return false;
        }

        var textoPrevio = codigoLimpio[..coincidencia.Index];
        if (textoPrevio.Contains('=', StringComparison.Ordinal)
            || textoPrevio.Contains('(', StringComparison.Ordinal)
            || textoPrevio.Contains('"', StringComparison.Ordinal))
        {
            tipoParte = string.Empty;
            nombreParte = string.Empty;
            return false;
        }

        tipoParte = NormalizarTipo(coincidencia.Groups["tipo"].Value);
        nombreParte = coincidencia.Groups["nombre"].Value;
        return true;
    }

    /// <summary>
    /// Determina si una línea a nivel de miembro corresponde a un ítem (método o constructor).
    /// </summary>
    public static bool EsDeclaracionDeItem(string codigoLimpio)
    {
        ArgumentNullException.ThrowIfNull(codigoLimpio);
        if (codigoLimpio.Length == 0 || codigoLimpio.StartsWith('['))
        {
            return false;
        }

        var indiceParentesis = codigoLimpio.IndexOf('(', StringComparison.Ordinal);
        if (indiceParentesis <= 0)
        {
            return false;
        }

        var antesParentesis = codigoLimpio[..indiceParentesis].Trim();
        if (antesParentesis.Contains('=', StringComparison.Ordinal))
        {
            return false;
        }

        var tokens = antesParentesis.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0 || PalabrasReservadasControl.Contains(tokens[0]))
        {
            return false;
        }

        // Debe tener al menos modificador/tipo + nombre (o constructor con modificador)
        return tokens.Length >= 2;
    }

    private static string NormalizarTipo(string tipoBruto)
    {
        return tipoBruto.StartsWith("record", StringComparison.Ordinal) ? "record" : tipoBruto;
    }
}
