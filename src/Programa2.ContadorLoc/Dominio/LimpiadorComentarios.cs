using System.Text;

namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Depura comentarios de línea y bloque en código C# y contabiliza llaves de apertura/cierre.
/// Cumple con RF-02 y el Estándar de Conteo.
/// </summary>
public sealed class LimpiadorComentarios
{
    private bool _enComentarioBloque;

    /// <summary>
    /// Elimina comentarios (//, ///, /* ... */) de una línea conservando el código efectivo.
    /// </summary>
    /// <param name="lineaOriginal">Línea cruda del archivo fuente.</param>
    public string LimpiarLinea(string lineaOriginal)
    {
        ArgumentNullException.ThrowIfNull(lineaOriginal);
        var resultado = new StringBuilder();
        var enCadena = false;
        var enCadenaLiteral = false;
        var enCaracter = false;
        var i = 0;

        while (i < lineaOriginal.Length)
        {
            var actual = lineaOriginal[i];
            var siguiente = i + 1 < lineaOriginal.Length ? lineaOriginal[i + 1] : '\0';

            if (_enComentarioBloque)
            {
                if (actual == '*' && siguiente == '/')
                {
                    _enComentarioBloque = false;
                    i += 2;
                    continue;
                }

                i++;
                continue;
            }

            if (enCadenaLiteral)
            {
                resultado.Append(actual);
                if (actual == '"' && siguiente == '"')
                {
                    resultado.Append(siguiente);
                    i += 2;
                    continue;
                }

                if (actual == '"')
                {
                    enCadenaLiteral = false;
                }

                i++;
                continue;
            }

            if (enCadena || enCaracter)
            {
                resultado.Append(actual);
                if (actual == '\\' && i + 1 < lineaOriginal.Length)
                {
                    resultado.Append(siguiente);
                    i += 2;
                    continue;
                }

                if (enCadena && actual == '"')
                {
                    enCadena = false;
                }
                else if (enCaracter && actual == '\'')
                {
                    enCaracter = false;
                }

                i++;
                continue;
            }

            if (actual == '/' && siguiente == '/')
            {
                break;
            }

            if (actual == '/' && siguiente == '*')
            {
                _enComentarioBloque = true;
                i += 2;
                continue;
            }

            if (actual == '@' && siguiente == '"')
            {
                enCadenaLiteral = true;
                resultado.Append(actual);
                resultado.Append(siguiente);
                i += 2;
                continue;
            }

            if (actual == '"')
            {
                enCadena = true;
            }
            else if (actual == '\'')
            {
                enCaracter = true;
            }

            resultado.Append(actual);
            i++;
        }

        return resultado.ToString().Trim();
    }

    /// <summary>
    /// Cuenta llaves de apertura y cierre fuera de literales de cadena o carácter.
    /// </summary>
    /// <param name="codigoLimpio">Línea ya depurada de comentarios.</param>
    public static (int Abiertas, int Cerradas) ContarLlaves(string codigoLimpio)
    {
        ArgumentNullException.ThrowIfNull(codigoLimpio);
        var abiertas = 0;
        var cerradas = 0;
        var enCadena = false;
        var enCaracter = false;

        for (var i = 0; i < codigoLimpio.Length; i++)
        {
            var c = codigoLimpio[i];
            if ((enCadena || enCaracter) && c == '\\')
            {
                i++;
                continue;
            }

            if (!enCaracter && c == '"')
            {
                enCadena = !enCadena;
                continue;
            }

            if (!enCadena && c == '\'')
            {
                enCaracter = !enCaracter;
                continue;
            }

            if (enCadena || enCaracter)
            {
                continue;
            }

            if (c == '{')
            {
                abiertas++;
            }
            else if (c == '}')
            {
                cerradas++;
            }
        }

        return (abiertas, cerradas);
    }

    /// <summary>
    /// Determina si la línea limpia carece de código ejecutable (vacía o solo llaves/signos).
    /// </summary>
    /// <param name="codigoLimpio">Línea depurada de comentarios.</param>
    public static bool EsSoloLlavesOSignos(string codigoLimpio)
    {
        ArgumentNullException.ThrowIfNull(codigoLimpio);
        if (codigoLimpio.Length == 0)
        {
            return true;
        }

        foreach (var c in codigoLimpio)
        {
            if (c is not ('{' or '}' or ';' or ')' or ']' or ',' or ' ' or '\t'))
            {
                return false;
            }
        }

        return true;
    }
}
