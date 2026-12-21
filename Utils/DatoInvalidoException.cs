namespace ClinicaTurnos.Utils;

/// <summary>
/// Excepción propia del sistema: se lanza cuando un dato ingresado
/// o una operación sobre la agenda no cumple las reglas del negocio.
/// </summary>
public class DatoInvalidoException : Exception
{
    public DatoInvalidoException(string mensaje) : base(mensaje) { }
}
