using System;

namespace ex3
{
    public delegate int BinaryIntOperation(int a, int b);

    public class OperationTable
    {
        private int startRow;
        private int endRow;
        private int startCol;
        private int endCol;
        private BinaryIntOperation op;

        public OperationTable(int startRow, int endRow, int startCol, int endCol, BinaryIntOperation op)
        {
            this.startRow = startRow;
            this.endRow = endRow;
            this.startCol = startCol;
            this.endCol = endCol;
            this.op = op; 
        }
        public void Print()
        {
            Console.Write("     "); 
            for (int col = startCol; col <= endCol; col++)
            {
                Console.Write($"{col,5}");
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', (endCol - startCol + 2) * 5));

            for (int row = startRow; row <= endRow; row++)
            {
                Console.Write($"{row,3} |"); 
                for (int col = startCol; col <= endCol; col++)
                {
                    Console.Write($"{op(row, col),5}"); 
                }
                Console.WriteLine();
            }
        }
    }
}

