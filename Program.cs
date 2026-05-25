using System;
using System.Collections.Generic;

public class Algorithm
{
    // КНУТ-МОРРИС-ПРАТТ 
    public static List<int> KMP(string str, string sub, int[] br)
    {
        List<int> solution = new List<int>();
        int poz = 0;
        for (int i = 0; i < str.Length; i++)
        {
            Console.WriteLine($"\nПроверяем позицию {i - poz}:");
            Console.WriteLine(str);
            Console.WriteLine(new string(' ', i - poz) + sub);
            Console.WriteLine(new string(' ', i) + "^");

            while (poz == sub.Length || (poz > 0 && sub[poz] != str[i]))
            {
                Console.WriteLine($"  Не совпал символ '{str[i]}' на позиции {poz}");
                poz = br[poz - 1];
                Console.WriteLine($"  Сдвигаем poz на {poz}");
                if (sub.Length - poz > str.Length - i)
                    break;
            }
            if (str[i] == sub[poz])
            {
                poz++;
            }
            if (poz == sub.Length)
            {
                solution.Add(i - poz + 1);
                Console.WriteLine($"  НАЙДЕНО на позиции {i - poz + 1}!");
            }
        }
        return solution;
    }

    // БОЙЕР-МУР 
    public static void BM(string text, string pattern)
    {
        int n = text.Length;
        int m = pattern.Length;

        int[] lastPos = new int[char.MaxValue + 1];
        for (int i = 0; i < lastPos.Length; i++)
            lastPos[i] = -1;

        // Заполняем последние вхождения символов шаблона
        for (int i = 0; i < m; i++)
        {
            lastPos[pattern[i]] = i;
        }

        int shift = 0;
        bool found = false;

        while (shift <= n - m)
        {
            Console.WriteLine($"Проверяем позицию {shift}:");
            Console.WriteLine(text);
            Console.WriteLine(new string(' ', shift) + pattern);
            Console.WriteLine();

            int j = m - 1;

            while (j >= 0 && pattern[j] == text[shift + j])
                j--;

            if (j < 0)
            {
                Console.WriteLine($"НАЙДЕНО на позиции {shift}!\n");
                found = true;
                shift++;
            }
            else
            {
                char badChar = text[shift + j];
                int lastPosition = lastPos[badChar]; // теперь просто обращение по индексу

                int move = j - lastPosition;
                if (move < 1) move = 1;

                Console.WriteLine($"Не совпал символ '{badChar}' на позиции {j}");
                Console.WriteLine($"Сдвигаем на {move}\n");

                shift += move;
            }
        }

        if (!found)
            Console.WriteLine("Ничего не найдено");
    }
    class Program
    {
        static void Main()
        {
            Console.Write("Текст: ");
            string text = Console.ReadLine();

            Console.Write("Слово: ");
            string word = Console.ReadLine();


            int[] br = new int[word.Length];
            int j = 0;
            for (int i = 1; i < word.Length; i++)
            {
                while (j > 0 && word[i] != word[j])
                    j = br[j - 1];

                if (word[i] == word[j])
                    j++;
                 
                br[i] = j;
            }

            Console.WriteLine("\nкнут-моррис-пратт");
            List<int> result = Algorithm.KMP(text, word, br);

            if (result.Count > 0)
            {
                Console.WriteLine($"найдено на позициях: {string.Join(", ", result)}");
            }
            else
            {
                Console.WriteLine("не найдено");
            }

            Console.WriteLine("\nБОЙЕР-МУР");
            Algorithm.BM(text, word);

            Console.ReadKey();
        }
    }
}