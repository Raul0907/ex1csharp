using System;

partial class Program
{
    static void Main()
    {
        Console.Write("Introduceți primul număr: ");
        long a = long.Parse(Console.ReadLine()!);

        Console.Write("Introduceți al doilea număr: ");
        long b = long.Parse(Console.ReadLine()!);

        long cmmdc = CalculeazaCMMDC(a, b);
        long cmmmc = CalculeazaCMMMC(a, b);

        Console.WriteLine($"CMMDC: {cmmdc}");
        Console.WriteLine($"CMMMC: {cmmmc}");
    }

    // Algoritmul lui Euclid pentru calcularea CMMDC
    static long CalculeazaCMMDC(long a, long b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    // Formula pentru calcularea CMMMC: |a * b| / CMMDC(a, b)
    static long CalculeazaCMMMC(long a, long b)
    {
        if (a == 0 || b == 0)
            return 0;

        long cmmdc = CalculeazaCMMDC(a, b);
        return Math.Abs(a / cmmdc * b);
    }
}