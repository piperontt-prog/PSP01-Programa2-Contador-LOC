namespace Programa2.ContadorLoc.Dominio;

/// <summary>
/// Representa una línea de código fuente con su número físico y su conteo LOC acumulado.
/// Cumple con RF-07 (opción --anotar del Assignment Kit).
/// </summary>
/// <param name="NumeroFisico">Número de línea original en el archivo (base 1).</param>
/// <param name="NumeroLoc">Conteo acumulado si la línea cuenta como LOC, o null si fue excluida.</param>
/// <param name="ContenidoOriginal">Texto original sin modificar.</param>
public sealed record LineaAnotada(int NumeroFisico, int? NumeroLoc, string ContenidoOriginal);
