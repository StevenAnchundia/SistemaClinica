using ClinicaTurnos.Utils;

namespace ClinicaTurnos.Models;

/// <summary>
/// CLASE 2: gestiona los turnos de la clínica.
///  - VECTOR  : _turnos (arreglo de registros Turno).
///  - MATRIZ  : _ocupacion[día, horario] (arreglo bidimensional de enteros).
/// No se usan List, Dictionary ni otras colecciones: solo arreglos.
/// Todos los atributos son privados (encapsulamiento).
/// </summary>
public class AgendaTurnos
{
    private readonly ConfiguracionClinica _config;
    private readonly Turno[] _turnos;       // vector de registros
    private readonly int[,] _ocupacion;     // matriz: turnos ocupados por día y horario
    private int _cantidad;                  // turnos registrados hasta ahora
    private int _secuencia;                 // contador para el código de turno

    public AgendaTurnos(ConfiguracionClinica config, int capacidadMaxima = 100)
    {
        _config = config;
        _turnos = new Turno[capacidadMaxima];
        _ocupacion = new int[config.TotalDias, config.TotalHorarios];
        _cantidad = 0;
        _secuencia = 0;
    }

    public ConfiguracionClinica Configuracion => _config;
    public int Cantidad => _cantidad;
    public int Capacidad => _turnos.Length;

    // ---------- Disponibilidad ----------

    public int Ocupados(int dia, int hora) => _ocupacion[dia, hora];
    public int CuposLibres(int dia, int hora) => _config.ConsultoriosPorHorario - _ocupacion[dia, hora];

    public bool PacienteTieneTurnoEn(string cedula, int dia, int hora)
    {
        for (int i = 0; i < _cantidad; i++)
        {
            if (_turnos[i].Cedula == cedula && _turnos[i].IndiceDia == dia && _turnos[i].IndiceHora == hora)
                return true;
        }
        return false;
    }

    // ---------- Registrar ----------

    public Turno Registrar(string cedula, string nombres, int edad, int especialidad,
                           int dia, int hora, double valor, bool prioritaria)
    {
        if (_cantidad >= _turnos.Length)
            throw new DatoInvalidoException("La agenda está llena: no se pueden registrar más turnos.");
        if (CuposLibres(dia, hora) <= 0)
            throw new DatoInvalidoException("Ese horario ya no tiene cupos disponibles.");
        if (PacienteTieneTurnoEn(cedula, dia, hora))
            throw new DatoInvalidoException("El paciente ya tiene un turno en ese día y horario.");

        _secuencia++;
        char codigo = _config.CodigoEspecialidad(especialidad);
        string codigoTurno = $"{codigo}-{_secuencia:000}";

        Turno turno = new Turno(codigoTurno, cedula, nombres, edad,
                                _config.Especialidad(especialidad), codigo,
                                dia, hora, _config.Dia(dia), _config.Horario(hora),
                                valor, prioritaria);

        _turnos[_cantidad] = turno;
        _cantidad++;
        _ocupacion[dia, hora]++;
        return turno;
    }

    // ---------- Visualizar y consultar ----------

    public Turno[] ListarTodos() => Filtrar(_ => true);

    public Turno[] BuscarPorCedula(string cedula) => Filtrar(t => t.Cedula == cedula);

    public Turno[] BuscarPorEspecialidad(int especialidad)
    {
        string nombre = _config.Especialidad(especialidad);
        return Filtrar(t => t.Especialidad == nombre);
    }

    public Turno[] BuscarPorDia(int dia) => Filtrar(t => t.IndiceDia == dia);

    // Recorre el vector dos veces (contar y copiar) para devolver un arreglo del tamaño exacto.
    private Turno[] Filtrar(Func<Turno, bool> criterio)
    {
        int coincidencias = 0;
        for (int i = 0; i < _cantidad; i++)
            if (criterio(_turnos[i])) coincidencias++;

        Turno[] resultado = new Turno[coincidencias];
        int posicion = 0;
        for (int i = 0; i < _cantidad; i++)
        {
            if (criterio(_turnos[i]))
            {
                resultado[posicion] = _turnos[i];
                posicion++;
            }
        }
        return resultado;
    }

    // ---------- Totales para el reporte ----------

    public int TotalPrioritarios()
    {
        int total = 0;
        for (int i = 0; i < _cantidad; i++)
            if (_turnos[i].Prioritaria) total++;
        return total;
    }

    public double TotalRecaudado()
    {
        double suma = 0;
        for (int i = 0; i < _cantidad; i++) suma += _turnos[i].Valor;
        return suma;
    }

    /// <summary>Porcentaje de ocupación de toda la matriz (conversión explícita int -> double).</summary>
    public double PorcentajeOcupacion()
    {
        int ocupados = 0;
        for (int d = 0; d < _config.TotalDias; d++)
            for (int h = 0; h < _config.TotalHorarios; h++)
                ocupados += _ocupacion[d, h];

        int totalCupos = _config.TotalDias * _config.TotalHorarios * _config.ConsultoriosPorHorario;
        return (double)ocupados / totalCupos * 100;
    }
}
