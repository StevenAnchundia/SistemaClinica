using System.Globalization;

namespace ClinicaTurnos.Utils;

/// <summary>
/// Reglas de validación de entradas. Cada método convierte el texto ingresado
/// al tipo de dato adecuado (conversión de tipos) o lanza DatoInvalidoException.
/// </summary>
public static class Validador
{
    /// <summary>Valida cédula ecuatoriana: 10 dígitos, provincia, tercer dígito y módulo 10.</summary>
    public static string Cedula(string entrada)
    {
        if (entrada.Length != 10)
            throw new DatoInvalidoException("La cédula debe tener exactamente 10 dígitos.");

        int[] digitos = new int[10];                       // vector de dígitos
        for (int i = 0; i < 10; i++)
        {
            char c = entrada[i];
            if (c < '0' || c > '9')
                throw new DatoInvalidoException("La cédula solo puede contener números.");
            digitos[i] = c - '0';                          // conversión char -> int
        }

        int provincia = digitos[0] * 10 + digitos[1];
        if (!((provincia >= 1 && provincia <= 24) || provincia == 30))
            throw new DatoInvalidoException("Los dos primeros dígitos (provincia) no son válidos.");
        if (digitos[2] > 5)
            throw new DatoInvalidoException("El tercer dígito de una cédula debe ser menor a 6.");

        int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
        int suma = 0;
        for (int i = 0; i < 9; i++)
        {
            int producto = digitos[i] * coeficientes[i];
            suma += producto > 9 ? producto - 9 : producto;
        }
        int verificador = (10 - suma % 10) % 10;
        if (verificador != digitos[9])
            throw new DatoInvalidoException("La cédula no es válida (el dígito verificador no coincide).");

        return entrada;
    }

    /// <summary>Nombres: solo letras y espacios, entre 3 y 60 caracteres.</summary>
    public static string Nombres(string entrada)
    {
        if (entrada.Length < 3 || entrada.Length > 60)
            throw new DatoInvalidoException("Los nombres deben tener entre 3 y 60 caracteres.");
        foreach (char c in entrada)
        {
            if (!char.IsLetter(c) && c != ' ')
                throw new DatoInvalidoException("Los nombres solo pueden contener letras y espacios.");
        }
        return entrada;
    }

    /// <summary>Edad: texto -> int, entre 0 y 120.</summary>
    public static int Edad(string entrada)
    {
        if (!int.TryParse(entrada, out int edad))
            throw new DatoInvalidoException("La edad debe ser un número entero.");
        if (edad < 0 || edad > 120)
            throw new DatoInvalidoException("La edad debe estar entre 0 y 120 años.");
        return edad;
    }

    /// <summary>Valor de la consulta: texto -> double, mayor que 0 y hasta 500 USD. Acepta coma o punto.</summary>
    public static double Valor(string entrada)
    {
        string normalizado = entrada.Replace(',', '.');
        if (!double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
            throw new DatoInvalidoException("El valor debe ser un número (ej. 25.50).");
        if (valor <= 0 || valor > 500)
            throw new DatoInvalidoException("El valor debe ser mayor que 0 y no superar 500 USD.");
        return Math.Round(valor, 2);
    }

    /// <summary>Opción numérica dentro de un rango. Devuelve el valor tal cual (1..n).</summary>
    public static int Opcion(string entrada, int minimo, int maximo)
    {
        if (!int.TryParse(entrada, out int opcion))
            throw new DatoInvalidoException("Debe ingresar un número.");
        if (opcion < minimo || opcion > maximo)
            throw new DatoInvalidoException($"Elija un número entre {minimo} y {maximo}.");
        return opcion;
    }

    /// <summary>Respuesta s/n convertida a bool.</summary>
    public static bool SiNo(string entrada)
    {
        char c = entrada.Length == 1 ? char.ToLower(entrada[0]) : ' ';
        if (c == 's') return true;
        if (c == 'n') return false;
        throw new DatoInvalidoException("Responda con 's' (sí) o 'n' (no).");
    }
}
