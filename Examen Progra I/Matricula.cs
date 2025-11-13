using System;
using System.Collections.Generic;

public class Matricula : ICalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = new List<double>();
    }

    // Método de la interfaz
    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (double nota in NotasParciales)
        {
            suma += nota;
        }
        return suma;
    }

    // Sobrecarga del método
    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return n1 + n2 + n3;
    }

    // Método para obtener el mensaje según la nota final
    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal < 60)
            return "Reprobado";
        else if (notaFinal < 80)
            return "Bueno";
        else if (notaFinal < 90)
            return "Muy Bueno";
        else
            return "Sobresaliente";
    }

    // Método para validar las notas
    public void ValidarNotas(double n1, double n2, double n3)
    {
        if (n1 > 30)
            throw new ArgumentException("La nota del primer parcial no puede ser mayor a 30.");
        if (n2 > 30)
            throw new ArgumentException("La nota del segundo parcial no puede ser mayor a 30.");
        if (n3 > 40)
            throw new ArgumentException("La nota del tercer parcial no puede ser mayor a 40.");
        if (n1 < 0 || n2 < 0 || n3 < 0)
            throw new ArgumentException("Las notas no pueden ser negativas.");
    }
}