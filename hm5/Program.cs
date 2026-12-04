using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ДЗ 6.2: Умножение матриц (LinkedList) ===");
        LinkedList<LinkedList<int>> matrixA = new LinkedList<LinkedList<int>>();
        matrixA.AddLast(new LinkedList<int>(new[] { 1, 2, 3 }));
        matrixA.AddLast(new LinkedList<int>(new[] { 4, 5, 6 }));

        LinkedList<LinkedList<int>> matrixB = new LinkedList<LinkedList<int>>();
        matrixB.AddLast(new LinkedList<int>(new[] { 7, 8 }));
        matrixB.AddLast(new LinkedList<int>(new[] { 9, 10 }));
        matrixB.AddLast(new LinkedList<int>(new[] { 11, 12 }));

        var result = MultiplyMatrices(matrixA, matrixB);
        PrintMatrix(result);
    }

    static LinkedList<LinkedList<int>> MultiplyMatrices(LinkedList<LinkedList<int>> a, LinkedList<LinkedList<int>> b)
    {
        int rowsA = a.Count;
        int colsA = a.First.Value.Count;
        int rowsB = b.Count;
        int colsB = b.First.Value.Count;

        if (colsA != rowsB) return null;

        var result = new LinkedList<LinkedList<int>>();

        for (int i = 0; i < rowsA; i++)
        {
            var row = new LinkedList<int>();
            for (int j = 0; j < colsB; j++)
            {
                int sum = 0;
                for (int k = 0; k < colsA; k++)
                {
                    sum += a.ElementAt(i).ElementAt(k) * b.ElementAt(k).ElementAt(j);
                }
                row.AddLast(sum);
            }
            result.AddLast(row);
        }
        return result;
    }

    static void PrintMatrix(LinkedList<LinkedList<int>> matrix)
    {
        foreach (var row in matrix)
        {
            foreach (var item in row) Console.Write($"{item} ");
            Console.WriteLine();
        }
    }
}