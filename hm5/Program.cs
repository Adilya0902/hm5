using System;

namespace AverageTemperature
{
    class Program
    {
        static void Main(string[] args)
        {
            double[,] temperature = new double[12, 30];
            GenerateTemperatures(temperature);

            Console.WriteLine("--- Сгенерированные температуры за год ---");
            PrintMatrix(temperature);
            double[] averageTemps = CalculateAverageTemperatures(temperature);

            Console.WriteLine("\n--- Средняя температура по месяцам (до сортировки) ---");
            PrintArray(averageTemps);
            
            Array.Sort(averageTemps);

            Console.WriteLine("\n--- Средняя температура по месяцам (отсортировано по возрастанию) ---");
            PrintArray(averageTemps);
        }
        
        static void GenerateTemperatures(double[,] tempArray)
        {
            Random rnd = new Random();
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 30; j++)
                {
                    tempArray[i, j] = Math.Round(rnd.NextDouble() * 50 - 20, 1);
                }
            }
        }
        static double[] CalculateAverageTemperatures(double[,] tempArray)
        {
            double[] averages = new double[12]; 

            for (int i = 0; i < 12; i++) 
            {
                double sum = 0; 

                for (int j = 0; j < 30; j++) 
                {
                    sum += tempArray[i, j];
                }
                averages[i] = Math.Round(sum / 30, 1);
            }

            return averages; 
        }
        
        static void PrintMatrix(double[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j], 6} "); 
                }
                Console.WriteLine();
            }
        }
        
        static void PrintArray(double[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"Месяц {i + 1}: {arr[i]} °C");
            }
        }
    }
}