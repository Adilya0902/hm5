using System;

namespace MatrixMultiplication
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] matrixA = {
                { 1, 2, 3 },
                { 4, 5, 6 }
            };
            int[,] matrixB = {
                { 7, 8 },
                { 9, 10 },
                { 11, 12 }
            };

            Console.WriteLine("Матрица A:");
            PrintMatrix(matrixA);

            Console.WriteLine("\nМатрица B:");
            PrintMatrix(matrixB);
            
            int[,] resultMatrix = MultiplyMatrices(matrixA, matrixB);

            Console.WriteLine("\nРезультат умножения (матрица A * B):");
            PrintMatrix(resultMatrix);

            Console.ReadLine(); 
        }
        
        static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],4} "); 
                }
                Console.WriteLine(); 
            }
        }
        
        static int[,] MultiplyMatrices(int[,] a, int[,] b)
        {
            int colsA = a.GetLength(1);
            int rowsB = b.GetLength(0);

            if (colsA != rowsB)
            {
                Console.WriteLine("Ошибка: количество столбцов первой матрицы не равно количеству строк второй!");
                return null; 
            }

            int rowsA = a.GetLength(0);
            int colsB = b.GetLength(1);
            
            int[,] result = new int[rowsA, colsB];
            
            for (int i = 0; i < rowsA; i++)
            {
                for (int j = 0; j < colsB; j++) 
                {
                    int sum = 0; 
                    
                    for (int k = 0; k < colsA; k++) 
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    
                    result[i, j] = sum; 
                }
            }

            return result; 
        }
    }
}