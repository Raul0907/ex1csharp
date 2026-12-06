using System;

class Program
{
    static void Main()
    {
        Console.Write("Introdu coeficientul a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Introdu coeficientul b: ");
        double b = double.Parse(Console.ReadLine());

        RezolvaEcuatiaGrad1(a, b);
    }

    static void RezolvaEcuatiaGrad1(double a, double b)
    {
        if (a != 0)
        {
            double x = -b / a;

            // Evitam afisarea "-0" atunci cand b este 0
            if (x == 0) x = 0;

            Console.WriteLine($"Ecuatia are o solutie unica: x = {x}");
        }
        else // a == 0
        {
            if (b == 0)
            {
                Console.WriteLine("Ecuatie nedeterminata: are o infinitate de solutii (x apartine lui R).");
            }
            else
            {
                Console.WriteLine("Ecuatie imposibila: nu are nicio solutie.");
            }
        }
    }
}