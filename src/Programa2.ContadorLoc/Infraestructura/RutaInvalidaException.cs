namespace Programa2.ContadorLoc.Infraestructura;

/// <summary>
/// Excepción lanzada cuando la ruta proporcionada no existe o no contiene código fuente C# válido.
/// Cumple con RF-06.
/// </summary>
public sealed class RutaInvalidaException : Exception
{
    /// <summary>Inicializa la excepción con un mensaje claro para el usuario.</summary>
    public RutaInvalidaException(string mensaje) : base(mensaje)
    {
    }
}
