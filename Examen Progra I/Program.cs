using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Sistema de Gestión de Notas y Matrícula");

        Alumno alumno = new Alumno(
            nombre: "Andrea María Caballero Mejía",
            numeroCuenta: "T32441252",
            email: "maria_caballero@unitec.hn"
        );

        Asignatura programacionII = new Asignatura(
            nombreAsignatura: "Programación II",
            nombreDocente: "Ing. Roger Ivan Gurdian",
            horario: "Lunes, Miércoles, Viernes - 06:00 pm a 07:30 pm"
        );

        Matricula matricula = new Matricula(alumno, programacionII);

        double nota1 = 0, nota2 = 0, nota3 = 0;
        bool notasValidas = false;

        // Mostrar datos de matrícula
        Console.WriteLine("\nDatos de Matrícula");
        Console.WriteLine($"Asignatura: {programacionII.NombreAsignatura} | Docente: {programacionII.NombreDocente}");
        Console.WriteLine($"Alumno: {alumno.Nombre} | Cuenta: {alumno.NumeroCuenta}");

        while (!notasValidas)
        {
            try
            {
                Console.WriteLine("\nIngreso de notas parciales");

                Console.Write("Ingrese la nota del parcial 1: ");
                nota1 = double.Parse(Console.ReadLine());

                Console.Write("Ingrese la nota del parcial 2: ");
                nota2 = double.Parse(Console.ReadLine());

                Console.Write("Ingrese la nota del parcial 3: ");
                nota3 = double.Parse(Console.ReadLine());

                matricula.ValidarNotas(nota1, nota2, nota3);

                notasValidas = true;

                matricula.NotasParciales.Add(nota1);
                matricula.NotasParciales.Add(nota2);
                matricula.NotasParciales.Add(nota3);
            }
            catch (FormatException)
            {
                Console.WriteLine("\nPor favor, ingrese un valor numérico para las notas.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                matricula.NotasParciales.Clear();
            }
        }

        // Mostrar resumen y resultados
        Console.WriteLine("\n===== RESUMEN =====");

        double notaFinalInterfaz = matricula.CalcularNotaFinal();
        string mensajeInterfaz = matricula.ObtenerMensajeNota(notaFinalInterfaz);

        Console.WriteLine("\nCálculo 1:");
        Console.WriteLine($"Nota Final: {notaFinalInterfaz:F2}");
        Console.WriteLine($"Mensaje: {mensajeInterfaz}");

        double notaFinalSobrecarga = matricula.CalcularNotaFinal(nota1, nota2, nota3);
        string mensajeSobrecarga = matricula.ObtenerMensajeNota(notaFinalSobrecarga);

        Console.WriteLine("\nCálculo 2:");
        Console.WriteLine($"Nota Final: {notaFinalSobrecarga:F2}");
        Console.WriteLine($"Mensaje: {mensajeSobrecarga}");

        // Mantener la consola abierta
        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
