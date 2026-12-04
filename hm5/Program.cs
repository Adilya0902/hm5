using System;
using System.Collections.Generic;
using System.Linq;

namespace Homework6_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЗ 6.3: Средняя температура за год (Dictionary) ===");
            Console.WriteLine("Задача: в качестве ключей - названия месяцев, в качестве значений - массив температур по дням.\n");
            Dictionary<string, double[]> temperature = new Dictionary<string, double[]>();
            string[] months = { 
                "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", 
                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" 
            };

            Random rnd = new Random();
           //1 
            foreach (string month in months)
            {
                double[] dailyTemps = new double[30];
                for (int i = 0; i < 30; i++)
                {
                    dailyTemps[i] = Math.Round(rnd.NextDouble() * 50 - 20, 1);
                }
                temperature.Add(month, dailyTemps);
            }
            Console.WriteLine($"Пример данных для {months[0]} (первые 5 дней): " + 
                              string.Join(", ", temperature[months[0]].Take(5)) + "...\n");
            //2
            Dictionary<string, double> averageTemps = new Dictionary<string, double>();

            foreach (var pair in temperature)
            {
                double sum = 0;
                foreach (double temp in pair.Value)
                {
                    sum += temp;
                }
                double average = Math.Round(sum / 30, 1);
                averageTemps.Add(pair.Key, average);
            }

            // 3. 
            Console.WriteLine("--- Средняя температура по месяцам (до сортировки) ---");
            foreach (var pair in averageTemps)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value} °C");
            }

            // 4. 
            var sortedTemps = averageTemps.OrderBy(pair => pair.Value).ToList();

            Console.WriteLine("\n--- Средняя температура (отсортировано по возрастанию) ---");
            foreach (var pair in sortedTemps)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value} °C");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

