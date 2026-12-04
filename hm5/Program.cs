using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ДЗ 6.1: Подсчет гласных и согласных (List<char>) ===");
        Console.WriteLine("Введите имя файла:");
        string fileName = Console.ReadLine();

        if (!File.Exists(fileName)) { Console.WriteLine("Файл не найден!"); return; }
        
        string content = File.ReadAllText(fileName);
        List<char> charList = new List<char>(content);

        CountLetters(charList);
    }

    static void CountLetters(List<char> chars)
    {
        int vowels = 0, consonants = 0;
        string allVowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";

        foreach (char c in chars)
        {
            if (char.IsLetter(c))
            {
                if (allVowels.Contains(c)) vowels++;
                else consonants++;
            }
        }
        Console.WriteLine($"Гласных: {vowels}, Согласных: {consonants}");
    }
}