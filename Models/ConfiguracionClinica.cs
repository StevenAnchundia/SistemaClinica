namespace ClinicaTurnos.Models;

/// <summary>
/// CLASE 1: guarda los catálogos fijos de la clínica en VECTORES (arreglos unidimensionales).
/// Los atributos son privados (encapsulamiento) y se exponen solo para lectura.
/// </summary>
public class ConfiguracionClinica
{
    private readonly string[] _especialidades =
        { "Medicina General", "Pediatría", "Cardiología", "Odontología", "Dermatología" };

    private readonly string[] _dias =
        { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };

    private readonly string[] _horarios =
        { "08:00", "09:00", "10:00", "11:00", "14:00", "15:00", "16:00", "17:00" };

    private readonly int _consultoriosPorHorario = 2;

    public int TotalEspecialidades => _especialidades.Length;
    public int TotalDias => _dias.Length;
    public int TotalHorarios => _horarios.Length;
    public int ConsultoriosPorHorario => _consultoriosPorHorario;

    public string Especialidad(int indice) => _especialidades[indice];
    public string Dia(int indice) => _dias[indice];
    public string Horario(int indice) => _horarios[indice];

    /// <summary>
    /// Conversión char: la inicial de la especialidad es su código ('M', 'P', 'C', 'O', 'D').
    /// </summary>
    public char CodigoEspecialidad(int indice) => char.ToUpper(_especialidades[indice][0]);
}
