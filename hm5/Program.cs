using System;
using System.IO; 

namespace hm5
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Ошибка: Вы не передали имя файла!");
                Console.WriteLine("Запускайте программу так: dotnet run имя_файла.txt");
                return; 
            }
            string fileName = args[0];
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"Ошибка: Файл '{fileName}' не найден.");
                return;
            }
            string fileContent = File.ReadAllText(fileName);
            char[] charArray = fileContent.ToCharArray();
            CountLetters(charArray);
        }
        static void CountLetters(char[] chars)
        {
            int vowelsCount = 0;
            int consonantsCount = 0;
            string allVowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            foreach (char c in chars)
            {
                if (char.IsLetter(c))
                {
                    if (allVowels.Contains(c))
                    {
                        vowelsCount++;
                    }
                    else
                    {
                        consonantsCount++;
                    }
                }
            }
            Console.WriteLine("Результат подсчета:");
            Console.WriteLine($"Количество гласных букв: {vowelsCount}");
            Console.WriteLine($"Количество согласных букв: {consonantsCount}");
        }
    }
}