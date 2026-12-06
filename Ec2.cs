using System;

class Program
{
    static void Main()
    {
        Console.Write("Introdu coeficientul a: ");
        double a = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introdu coeficientul b: ");
        double b = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Introdu coeficientul c: ");
        double c = double.Parse(Console.ReadLine() ?? "0");

        RezolvaEcuatiaGrad2(a, b, c);
    }

    static void RezolvaEcuatiaGrad2(double a, double b, double c)
    {
        // Cazul 1: Nu este ecuatie de gradul 2 (a == 0)
        if (a == 0)
        {
            if (b != 0)
            {
                double x = -c / b;
                if (x == 0) x = 0;
                Console.WriteLine($"Ecuatie de gradul 1. Solutie unica: x = {x}");
            }
            else
            {
                Console.WriteLine(c == 0
                    ? "Ecuatie nedeterminata (infinitate de solutii)."
                    : "Ecuatie imposibila (nicio solutie).");
            }
            return;
        }

        // Cazul 2: Ecuatie de gradul 2 (a != 0)
        double delta = b * b - 4 * a * c;
        Console.WriteLine($"Delta = {delta}");

        if (delta > 0)
        {
            double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b + Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine($"Doua solutii reale distincte: x1 = {x1}, x2 = {x2}");
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            if (x == 0) x = 0;
            Console.WriteLine($"O solutie reala dubla: x1 = x2 = {x}");
        }
        else // delta < 0
        {
            double parteReala = -b / (2 * a);
            if (parteReala == 0) parteReala = 0;
            double parteImaginara = Math.Sqrt(-delta) / (2 * a);

            Console.WriteLine("Doua solutii complexe conjugate:");
            Console.WriteLine($"x1 = {parteReala} - {parteImaginara}i");
            Console.WriteLine($"x2 = {parteReala} + {parteImaginara}i");
        }
    }
}