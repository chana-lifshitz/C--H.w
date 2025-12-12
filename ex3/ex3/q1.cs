using System;

namespace ex3
{
    // א'
    public delegate double BinaryOperation(double x, double y);

    // ב'
    public static class Calculator
    {
        public static double Add(double a, double b)
        { 
            return a + b; 
        }
        public static double Subtract(double a, double b) 
        { 
            return a - b; 
        }
        public static double Multiply(double a, double b)
        { 
            return a * b;
        }
        // ג'
        public static double ApplyOperation(BinaryOperation bOp, double a, double b)
        {
            return bOp(a, b);
        }
    }

}
