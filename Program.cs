using System.Globalization;
using System.Text;
using ClinicaTurnos.Models;
using ClinicaTurnos.Utils;

namespace ClinicaTurnos;

/// <summary>Menú de consola del sistema de turnos de pacientes de una clínica.</summary>
public class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // decimales con punto

        ConfiguracionClinica config = new ConfiguracionClinica();
        AgendaTurnos agenda = new AgendaTurnos(config);

        if (Array.IndexOf(args, "--demo") >= 0)
            CargarDatosDemo(agenda);

        try
        {
            EjecutarMenu(agenda);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nEntrada finalizada. Hasta pronto.");
        }
    }

    // ===================== MENÚ =====================

    private static void EjecutarMenu(AgendaTurnos agenda)
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("   CLÍNICA - GESTIÓN DE TURNOS DE PACIENTES");
            Console.WriteLine("==========================================");
            Console.WriteLine("  1. Registrar turno");
            Console.WriteLine("  2. Visualizar turnos");
            Console.WriteLine("  3. Consultar por un criterio");
            Console.WriteLine("  4. Reporte de resumen (disponibilidad)");
            Console.WriteLine("  5. Salir");

            int opcion = Leer("Seleccione una opción: ", s => Validador.Opcion(s, 1, 5));

            try
            {
                switch (opcion)
                {
                    case 1: RegistrarTurno(agenda); break;
                    case 2: VisualizarTurnos(agenda); break;
                    case 3: ConsultarTurnos(agenda); break;
                    case 4: MostrarReporte(agenda); break;
                    case 5:
                        salir = true;
                        Console.WriteLine("Gracias por usar el sistema. ¡Hasta pronto!");
                        break;
                }
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"  ✖ No se pudo completar la operación: {ex.Message}");
            }
        }
    }

    // ===================== ENTRADA DE DATOS =====================

    private static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? linea = Console.ReadLine();
        if (linea == null) throw new EndOfStreamException();
        return linea.Trim();
    }

    /// <summary>Repite la pregunta hasta que la conversión/validación no lance excepción.</summary>
    private static T Leer<T>(string mensaje, Func<string, T> convertir)
    {
        while (true)
        {
            string texto = LeerLinea(mensaje);
            try
            {
                return convertir(texto);
            }
            catch (DatoInvalidoException ex)
            {
                Console.WriteLine($"  ✖ {ex.Message}");
            }
        }
    }

    // ===================== 1. REGISTRAR =====================

    private static void RegistrarTurno(AgendaTurnos agenda)
    {
        ConfiguracionClinica cfg = agenda.Configuracion;
        Console.WriteLine("\n--- REGISTRAR TURNO ---");

        if (agenda.Cantidad >= agenda.Capacidad)
            throw new DatoInvalidoException("La agenda está llena.");

        string cedula = Leer("Cédula (10 dígitos): ", Validador.Cedula);
        string nombres = Leer("Nombres completos: ", Validador.Nombres);
        int edad = Leer("Edad: ", Validador.Edad);

        Console.WriteLine("Especialidades:");
        for (int i = 0; i < cfg.TotalEspecialidades; i++)
            Console.WriteLine($"  {i + 1}. {cfg.Especialidad(i)}");
        int especialidad = Leer("Especialidad (número): ",
                                s => Validador.Opcion(s, 1, cfg.TotalEspecialidades)) - 1;

        Console.WriteLine("Días de atención:");
        for (int d = 0; d < cfg.TotalDias; d++)
            Console.WriteLine($"  {d + 1}. {cfg.Dia(d)}  ({CuposDelDia(agenda, d)} cupos libres)");
        int dia = Leer("Día (número): ", s =>
        {
            int d = Validador.Opcion(s, 1, cfg.TotalDias) - 1;
            if (CuposDelDia(agenda, d) == 0)
                throw new DatoInvalidoException($"El {cfg.Dia(d)} ya no tiene cupos. Elija otro día.");
            return d;
        });

        Console.WriteLine($"Horarios del {cfg.Dia(dia)}:");
        for (int h = 0; h < cfg.TotalHorarios; h++)
        {
            int libres = agenda.CuposLibres(dia, h);
            string estado = libres == 0 ? "LLENO" : $"{libres} cupo(s) libre(s)";
            Console.WriteLine($"  {h + 1}. {cfg.Horario(h)}  - {estado}");
        }
        int hora = Leer("Horario (número): ", s =>
        {
            int h = Validador.Opcion(s, 1, cfg.TotalHorarios) - 1;
            if (agenda.CuposLibres(dia, h) <= 0)
                throw new DatoInvalidoException("Ese horario está lleno. Elija otro.");
            if (agenda.PacienteTieneTurnoEn(cedula, dia, h))
                throw new DatoInvalidoException("El paciente ya tiene un turno en ese horario.");
            return h;
        });

        double valor = Leer("Valor de la consulta (USD): ", Validador.Valor);
        bool prioritaria = Leer("¿Atención prioritaria? (s/n): ", Validador.SiNo);

        Turno turno = agenda.Registrar(cedula, nombres, edad, especialidad, dia, hora, valor, prioritaria);

        Console.WriteLine("\n  ✔ Turno registrado correctamente.");
        Console.WriteLine($"    Código: {turno.CodigoTurno} | {turno.Nombres} | {turno.Especialidad}");
        Console.WriteLine($"    {turno.Dia} a las {turno.Hora} | USD {turno.Valor:F2}" +
                          (turno.Prioritaria ? " | PRIORITARIA" : ""));
    }

    private static int CuposDelDia(AgendaTurnos agenda, int dia)
    {
        int total = 0;
        for (int h = 0; h < agenda.Configuracion.TotalHorarios; h++)
            total += agenda.CuposLibres(dia, h);
        return total;
    }

    // ===================== 2. VISUALIZAR =====================

    private static void VisualizarTurnos(AgendaTurnos agenda)
    {
        Console.WriteLine("\n--- TURNOS REGISTRADOS ---");
        MostrarTabla(agenda.ListarTodos());
    }

    private static void MostrarTabla(Turno[] turnos)
    {
        if (turnos.Length == 0)
        {
            Console.WriteLine("  (no hay turnos para mostrar)");
            return;
        }

        string encabezado = "Código".PadRight(7) + "Cédula".PadRight(12) + "Nombres".PadRight(26) +
                            "Edad".PadRight(6) + "Especialidad".PadRight(18) + "Día".PadRight(11) +
                            "Hora".PadRight(7) + "Valor".PadRight(9) + "Prior.";
        Console.WriteLine(encabezado);
        Console.WriteLine(new string('-', encabezado.Length));

        foreach (Turno t in turnos)
        {
            string nombre = t.Nombres.Length > 24 ? t.Nombres.Substring(0, 24) : t.Nombres;
            Console.WriteLine(t.CodigoTurno.PadRight(7) + t.Cedula.PadRight(12) + nombre.PadRight(26) +
                              t.Edad.ToString().PadRight(6) + t.Especialidad.PadRight(18) +
                              t.Dia.PadRight(11) + t.Hora.PadRight(7) +
                              t.Valor.ToString("F2").PadRight(9) + (t.Prioritaria ? "Sí" : "No"));
        }
        Console.WriteLine($"Total: {turnos.Length} turno(s).");
    }

    // ===================== 3. CONSULTAR =====================

    private static void ConsultarTurnos(AgendaTurnos agenda)
    {
        ConfiguracionClinica cfg = agenda.Configuracion;
        Console.WriteLine("\n--- CONSULTAR TURNOS ---");
        Console.WriteLine("  1. Por cédula del paciente");
        Console.WriteLine("  2. Por especialidad");
        Console.WriteLine("  3. Por día");
        int criterio = Leer("Criterio de búsqueda: ", s => Validador.Opcion(s, 1, 3));

        Turno[] resultado;
        switch (criterio)
        {
            case 1:
                string cedula = Leer("Cédula a buscar: ", Validador.Cedula);
                resultado = agenda.BuscarPorCedula(cedula);
                break;
            case 2:
                for (int i = 0; i < cfg.TotalEspecialidades; i++)
                    Console.WriteLine($"  {i + 1}. {cfg.Especialidad(i)}");
                int esp = Leer("Especialidad (número): ",
                               s => Validador.Opcion(s, 1, cfg.TotalEspecialidades)) - 1;
                resultado = agenda.BuscarPorEspecialidad(esp);
                break;
            default:
                for (int d = 0; d < cfg.TotalDias; d++)
                    Console.WriteLine($"  {d + 1}. {cfg.Dia(d)}");
                int dia = Leer("Día (número): ", s => Validador.Opcion(s, 1, cfg.TotalDias)) - 1;
                resultado = agenda.BuscarPorDia(dia);
                break;
        }

        Console.WriteLine();
        MostrarTabla(resultado);
    }

    // ===================== 4. REPORTE (MATRIZ) =====================

    private static void MostrarReporte(AgendaTurnos agenda)
    {
        ConfiguracionClinica cfg = agenda.Configuracion;
        const int ancho = 11;

        Console.WriteLine("\n--- REPORTE: DISPONIBILIDAD DE TURNOS POR DÍA Y HORARIO ---");
        Console.WriteLine($"(cupos libres; {cfg.ConsultoriosPorHorario} consultorios por horario)\n");

        // Encabezado: días
        Console.Write("Horario".PadRight(9));
        for (int d = 0; d < cfg.TotalDias; d++) Console.Write(cfg.Dia(d).PadRight(ancho));
        Console.WriteLine("Total");
        Console.WriteLine(new string('-', 9 + ancho * cfg.TotalDias + 6));

        int[] totalPorDia = new int[cfg.TotalDias];     // vector de totales por columna
        int granTotal = 0;

        for (int h = 0; h < cfg.TotalHorarios; h++)
        {
            Console.Write(cfg.Horario(h).PadRight(9));
            int totalFila = 0;
            for (int d = 0; d < cfg.TotalDias; d++)
            {
                int libres = agenda.CuposLibres(d, h);
                string celda = libres == 0 ? "LLENO" : (libres == 1 ? "1 libre" : $"{libres} libres");
                Console.Write(celda.PadRight(ancho));
                totalFila += libres;
                totalPorDia[d] += libres;
            }
            Console.WriteLine(totalFila);
            granTotal += totalFila;
        }

        Console.WriteLine(new string('-', 9 + ancho * cfg.TotalDias + 6));
        Console.Write("Total".PadRight(9));
        for (int d = 0; d < cfg.TotalDias; d++) Console.Write(totalPorDia[d].ToString().PadRight(ancho));
        Console.WriteLine(granTotal);

        Console.WriteLine();
        Console.WriteLine($"Turnos registrados     : {agenda.Cantidad}");
        Console.WriteLine($"Atenciones prioritarias: {agenda.TotalPrioritarios()}");
        Console.WriteLine($"Total a recaudar (USD) : {agenda.TotalRecaudado():F2}");
        Console.WriteLine($"Ocupación de la agenda : {agenda.PorcentajeOcupacion():F1} %");
    }

    // ===================== DATOS DE DEMOSTRACIÓN =====================

    /// <summary>Se activa con: dotnet run -- --demo (útil para capturas y para el video).</summary>
    private static void CargarDatosDemo(AgendaTurnos agenda)
    {
        agenda.Registrar("1600123457", "Ana Pérez Mejía", 34, 0, 0, 0, 15.00, false);
        agenda.Registrar("0912345675", "Luis Andrade Vera", 8, 1, 0, 0, 20.00, true);
        agenda.Registrar("1701234567", "María Torres Cedeño", 67, 2, 1, 1, 35.50, true);
        agenda.Registrar("0602345670", "Carlos Mora Salazar", 25, 3, 2, 4, 18.00, false);
        agenda.Registrar("0103456786", "Rosa Chávez Núñez", 45, 4, 3, 2, 30.00, false);
        agenda.Registrar("1004567895", "Jorge Cevallos Ruiz", 52, 0, 0, 1, 15.00, false);
    }
}
