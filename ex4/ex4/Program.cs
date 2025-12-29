using System;
using System.Collections.Generic;
using ex4;

class Program
{
    static void Main(string[] args)
    {
        //Q3
        List<double> row_values = new List<double>();
        for (int i = 2; i <= 4; i++)
        {
            row_values.Add(1.0 / i);
        }

        List<double> col_values = new List<double>();
        for (int i = 2; i <= 4; i++)
        {
            col_values.Add(1.0 / i);
        }

        GenericOperationTable<double> t1 =
            new GenericOperationTable<double>(row_values, col_values, (x, y) => x + y);

        t1.Print();

        //Q4
        Fraction f1 = new Fraction(1, 2);
        Fraction f2 = new Fraction(1, 3);

        Console.WriteLine($"f1 + f2 = {f1 + f2}");
        Console.WriteLine($"f1 - f2 = {f1 - f2}");
        Console.WriteLine($"f1 * f2 = {f1 * f2}");
        Console.WriteLine($"f1 / f2 = {f1 / f2}");
        Console.WriteLine($"f1 > f2 ? {f1 > f2}");
        Console.WriteLine($"f1 < f2 ? {f1 < f2}");
        Console.WriteLine($"f1 == f2 ? {f1 == f2}");
        Console.WriteLine($"f1 != f2 ? {f1 != f2}");

        //Q5
        List<Fraction> fractions = new List<Fraction>();

        for (int i = 1; i <= 12; i++)
        {
            fractions.Add(new Fraction(i, 12));
        }

        GenericOperationTable<Fraction> table =
            new GenericOperationTable<Fraction>(
                fractions,
                fractions,
                (x, y) => x + y 
            );

        table.Print();
    }

}

