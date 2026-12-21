namespace ClinicaTurnos.Models;

/// <summary>
/// REGISTRO (struct): agrupa en una sola unidad los datos de un turno.
/// Es de solo lectura (inmutable) para proteger la información una vez registrada.
/// Tipos usados: string (cédula, nombres, especialidad, día, hora, código de turno),
/// int (edad, índices), double (valor), char (código de especialidad), bool (prioridad).
/// </summary>
public readonly struct Turno
{
    public string CodigoTurno { get; }        // string  - ej. "C-003"
    public string Cedula { get; }             // string  - se guarda como texto para conservar ceros iniciales
    public string Nombres { get; }            // string
    public int Edad { get; }                  // int
    public string Especialidad { get; }       // string
    public char CodigoEspecialidad { get; }   // char    - inicial de la especialidad
    public int IndiceDia { get; }             // int     - fila/columna en la matriz
    public int IndiceHora { get; }            // int
    public string Dia { get; }                // string
    public string Hora { get; }               // string
    public double Valor { get; }              // double  - valor de la consulta en USD
    public bool Prioritaria { get; }          // bool    - atención prioritaria

    public Turno(string codigoTurno, string cedula, string nombres, int edad,
                 string especialidad, char codigoEspecialidad,
                 int indiceDia, int indiceHora, string dia, string hora,
                 double valor, bool prioritaria)
    {
        CodigoTurno = codigoTurno;
        Cedula = cedula;
        Nombres = nombres;
        Edad = edad;
        Especialidad = especialidad;
        CodigoEspecialidad = codigoEspecialidad;
        IndiceDia = indiceDia;
        IndiceHora = indiceHora;
        Dia = dia;
        Hora = hora;
        Valor = valor;
        Prioritaria = prioritaria;
    }
}
