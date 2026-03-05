using System;

class Program
{
    static double CalcularCapital(double m, double i, int n)
    {
        // Caso base
        if (n == 0)
        {
            return m;
        }

        // Caso recursivo
        return CalcularCapital(m, i, n - 1) * (1 + i);
    }

    static void Main()
    {
        double m;
        double X;
        int n;

        Console.Write("Ingrese el capital inicial: ");
        m = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese la tasa de interés anual (%): ");
        X = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el número de años: ");
        n = Convert.ToInt32(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Error: Los años no pueden ser negativos.");
            return;
        }

        double i = X / 100.0;

        double resultado = CalcularCapital(m, i, n);

        Console.WriteLine($"Monto acumulado después de {n} años: {resultado:F2}");
    }
}