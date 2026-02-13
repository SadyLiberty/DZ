using System;
using System.Collections.Generic;

namespace Functions
{
    internal class Program2
    {
        static int CounterWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
            StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        static int CountSymbolsWithoutSpaces(string text)
        {
            int count = 0;
            foreach (char symbol in text)
            {
                if (symbol != ' ')
                    count++;
            }
            return count;
        }

        static bool IsItQuestion(string text)
        {
            string clearText = text.Trim();

            if (clearText.Length == 0)
            { return false; }
            return clearText[clearText.Length - 1] == '?';
        }

        static string SearchLongestWord(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
            StringSplitOptions.RemoveEmptyEntries);
            string longestWord = "";
            foreach (string word in words)
            {
                if (word.Length > longestWord.Length)
                    longestWord = word;
            }
            return longestWord;
        }

        static int CountUniqueWords(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
            StringSplitOptions.RemoveEmptyEntries);

            HashSet<string> uniqueWords = new HashSet<string>();
            foreach (string word in words)
            {
                uniqueWords.Add(word.ToLower());
            }
            return uniqueWords.Count;
        }

        static string DetermineTextTone(string text)
        {
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?' },
            StringSplitOptions.RemoveEmptyEntries);

            HashSet<string> positiveWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "хороший", "отличный", "прекрасный", "радость", "счастье", "любовь"
            };

            HashSet<string> negativeWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "плохой", "ужасный", "грустный", "печаль", "злой"
            };

            int positiveCount = 0, negativeCount = 0;
            foreach (string word in words)
            {
                if (positiveWords.Contains(word)) positiveCount++;
                if (negativeWords.Contains(word)) negativeCount++;
            }

            if (positiveCount > negativeCount) return "Позитивный";
            if (negativeCount > positiveCount) return "Негативный";
            if (positiveCount == 0 && negativeCount == 0) return "Нейтральный";
            return "Смешанный";
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Введите текст:");

            while (true)
            {
                string sentence = Console.ReadLine();

                if (string.IsNullOrEmpty(sentence))
                    break;

                Console.WriteLine($"Самое длинное слово: {SearchLongestWord(sentence)}");
                Console.WriteLine($"Вопрос: {IsItQuestion(sentence)}");
                Console.WriteLine($"Количество слов: {CounterWords(sentence)}");
                Console.WriteLine($"Символов без пробелов: {CountSymbolsWithoutSpaces(sentence)}");
                Console.WriteLine($"Уникальных слов: {CountUniqueWords(sentence)}");
                Console.WriteLine($"Тональность текста: {DetermineTextTone(sentence)}\n");
            }
        }
    }
}
