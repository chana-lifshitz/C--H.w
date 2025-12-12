using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ex3
{
    /////q2
    public class ArrayProcessor
    {
        public delegate void UnaryAction(double a);

        public static void ProcessArray(double[] array, UnaryAction processor)
        {
            foreach (double item in array)
            {
                processor(item);
            }
        }

        //q3
        public class SumCalculator
        {
            private double sum = 0; 
            public void AddToSum(double value)
            {
                sum += value;
            }

            public double GetSum()
            {
                return sum;
            }
        }
        public class MaxCalculator
        {
            private double max = double.MinValue; 

            public void UpdateMax(double value)
            {
                if (value > max)
                {
                    max = value;
                }
            }
            public double GetMax()
            {
                return max;
            }
        }


    }
}
