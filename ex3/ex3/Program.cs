using ex3;
using static ex3.ArrayProcessor;

class Program
{
    static void Main()
    {
        //תרגיל 1
        double x = 5;
        double y = 3;

        double sum = Calculator.ApplyOperation(Calculator.Add, x, y);
        double difference = Calculator.ApplyOperation(Calculator.Subtract, x, y);
        double product = Calculator.ApplyOperation(Calculator.Multiply, x, y);

        Console.WriteLine($"Sum: {sum}, Difference: {difference}, Product: {product}");

        //תרגיל 4
        Random rnd = new Random();

        double[] numbers = new double[10];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = rnd.NextDouble() * 100; 
        }

        Console.WriteLine("Random Array:");
        foreach (double num in numbers)
        {
            Console.Write(num + "  ");
        }
        Console.WriteLine("\n");

        SumCalculator sumCalc = new SumCalculator();
        ArrayProcessor.ProcessArray(numbers, sumCalc.AddToSum);
        Console.WriteLine("Sum = " + sumCalc.GetSum());

        MaxCalculator maxCalc = new MaxCalculator();
        ArrayProcessor.ProcessArray(numbers, maxCalc.UpdateMax);
        Console.WriteLine("Max = " + maxCalc.GetMax());

        //תרגיל 5
            double sum1 = 0;
            ArrayProcessor.ProcessArray(numbers, x => sum1 += x);

            double max = double.MinValue;
            ArrayProcessor.ProcessArray(numbers, x =>
            {
                if (x > max)
                    max = x;
            });

            Console.WriteLine("Sum = " + sum1);
            Console.WriteLine("Max = " + max);

        //תרגיל 6
        OperationTable multiplicationTable = new OperationTable(
            1, 10, 1, 10,
            (a, b) => a * b 
        );

        multiplicationTable.Print();

        Console.WriteLine();

        OperationTable additionTable = new OperationTable(
            1, 5, 1, 5,
            (a, b) => a + b 
        );

        additionTable.Print();
    }
}
