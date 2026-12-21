# Sistema de Turnos de Pacientes de una Clínica (C#)

Práctica #01 – Estructura de Datos (UEA-L-UFB-032), Unidad I: Tipos de datos.
Universidad Estatal Amazónica · Carrera de Tecnologías de la Información.

Aplicación de consola en **C# (.NET 8)** para registrar y consultar turnos de pacientes
y mostrar la disponibilidad de la agenda por día y horario.

## Cómo ejecutarlo

Requisito: [.NET SDK 8.0](https://dotnet.microsoft.com/download) o superior.

```bash
git clone <URL-DE-TU-REPOSITORIO>
cd ClinicaTurnos
dotnet run
```

Para iniciar con 6 turnos de ejemplo (útil para capturas y para el video):

```bash
dotnet run -- --demo
```

## Menú

| Opción | Función |
|-------:|---------|
| 1 | Registrar turno (cédula, nombres, edad, especialidad, día, horario, valor, prioridad) |
| 2 | Visualizar todos los turnos registrados |
| 3 | Consultar por un criterio: cédula, especialidad o día |
| 4 | Reporte de resumen: matriz de disponibilidad por día y horario, totales y ocupación |
| 5 | Salir |

## Estructura del proyecto

```
ClinicaTurnos/
├── Program.cs                     Menú y entrada/salida por consola
├── Models/
│   ├── Turno.cs                   REGISTRO (struct) con los datos de un turno
│   ├── ConfiguracionClinica.cs    CLASE 1 – catálogos en VECTORES (especialidades, días, horarios)
│   └── AgendaTurnos.cs            CLASE 2 – VECTOR de registros + MATRIZ de ocupación
└── Utils/
    ├── Validador.cs               Validación y conversión de entradas
    └── DatoInvalidoException.cs   Excepción propia del sistema
```

## Estructuras de datos y tipos utilizados

| Elemento | Dónde | Detalle |
|----------|-------|---------|
| Vector | `ConfiguracionClinica`, `AgendaTurnos._turnos` | `string[]` de catálogos y `Turno[]` con los turnos |
| Matriz | `AgendaTurnos._ocupacion` | `int[,]` de 5 días × 8 horarios |
| Registro | `Turno` | `struct` inmutable |
| Clases (POO) | `ConfiguracionClinica`, `AgendaTurnos` | atributos `private`, acceso por propiedades y métodos |
| `string` | cédula, nombres, especialidad, día, hora, código | la cédula es texto para conservar ceros iniciales |
| `int` | edad, índices, cupos | |
| `double` | valor de la consulta, % de ocupación | |
| `char` | código de especialidad (`M`, `P`, `C`, `O`, `D`) | |
| `bool` | atención prioritaria | |
| Conversiones | `Validador`, `AgendaTurnos` | `string → int` (`int.TryParse`), `string → double` (`double.TryParse`), `char → int` (`c - '0'`), `int → double` (`(double)ocupados`), `s/n → bool` |

No se usan `List`, `Dictionary` ni otras colecciones: solo arreglos.

## Validaciones y manejo de errores

- Cédula ecuatoriana: 10 dígitos, provincia válida, tercer dígito < 6 y dígito verificador (módulo 10).
- Nombres: solo letras y espacios (3 a 60 caracteres).
- Edad: entero entre 0 y 120. Valor: número entre 0 y 500 USD (acepta coma o punto).
- Opciones de menú y listas: número dentro del rango.
- No se permite registrar en un horario lleno ni dos turnos del mismo paciente en el mismo horario.
- Todos los errores se manejan con `DatoInvalidoException` y bloques `try/catch`; el programa nunca se cierra por una entrada incorrecta.

## Cédulas de prueba (válidas según el algoritmo)

`1600123457`, `0912345675`, `1701234567`, `0602345670`, `0103456786`, `1004567895`

## Autor

Erick Steven Anchundia Martinez – UEA, Tecnologías de la Información.
