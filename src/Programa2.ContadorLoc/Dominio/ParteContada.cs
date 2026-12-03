namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Representa el resultado de conteo de una parte del programa (clase, record, struct o interfaz).
/// Cumple con RF-03 y RF-04.
/// </summary>
/// <param name="Nombre">Identificador de la parte.</param>
/// <param name="TipoParte">Tipo estructural (class, record, struct o interface).</param>
/// <param name="CantidadItems">Número de métodos y constructores contenidos en la parte.</param>
/// <param name="TamanoLoc">Cantidad de líneas efectivas (LOC) de la parte.</param>
/// <param name="ArchivoOrigen">Nombre del archivo donde se declaró la parte.</param>
public sealed record ParteContada(
    string Nombre,
    string TipoParte,
    int CantidadItems,
    int TamanoLoc,
    string ArchivoOrigen);
