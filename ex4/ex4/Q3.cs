using System;
using System.Collections.Generic;

namespace ex4
{
    public class GenericOperationTable<T>
    {
        public delegate T OpFunc(T x, T y);

        private List<T> rowValues;
        private List<T> colValues;
        private T[,] table;
        private OpFunc op;

        public GenericOperationTable(List<T> rowValues, List<T> colValues, OpFunc op)
        {
            this.rowValues = rowValues;
            this.colValues = colValues;
            this.op = op;

            table = new T[rowValues.Count, colValues.Count];

            for (int i = 0; i < rowValues.Count; i++)
            {
                for (int j = 0; j < colValues.Count; j++)
                {
                    table[i, j] = op(rowValues[i], colValues[j]);
                }
            }
        }

        public void Print()
        {
            Console.Write("\t");
            foreach (var col in colValues)
            {
                Console.Write($"{col}\t");
            }
            Console.WriteLine();

            for (int i = 0; i < rowValues.Count; i++)
            {
                Console.Write($"{rowValues[i]}\t");
                for (int j = 0; j < colValues.Count; j++)
                {
                    Console.Write($"{table[i, j]}\t");
                }
                Console.WriteLine();
            }
        }
    }
}
