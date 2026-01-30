using System;
using System.Text;

namespace ProjectTask1
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Введите маленькие буквы латинского алфавита: ");
            string enterString = Console.ReadLine();

            if (string.IsNullOrEmpty(enterString))
                return;

            string compressString = Compression(enterString);
            Console.WriteLine($"Исходная строка: {enterString}");
            Console.WriteLine($"Сжатая строка:   {compressString}");

            string decompressed = Decompression(compressString);
            Console.WriteLine($"Восстановленная: {decompressed}");

            // Проверка на равенство
            Console.WriteLine($"Результат совпадает: {enterString == decompressed}");
        }

        /// <summary>
        /// Компрессия
        /// </summary>
        public static string Compression(string str)
        {
            StringBuilder result = new StringBuilder();
            char element;                 // Текщий символ
            int counter = 0;              // Счётчик

            char[] symbols = str.ToCharArray();
            element = symbols[0];

            foreach (char sym in symbols)
            {
                if (sym == element)
                    counter++;
                else
                {
                    result.Append($"{element}{counter}");
                    counter = 1;
                    element = sym;
                }
            }
            result.Append($"{element}{counter}");

            return result.ToString();
        }

        /// <summary>
        /// Декомпрессия
        /// </summary>
        public static string Decompression(string str)
        {
            StringBuilder result = new StringBuilder();
            char element;                 // Текщий символ
            int counter = 0;              // Счётчик

            char[] symbols = str.ToCharArray();

            for (int i = 0; i < symbols.Length - 1; i+=2)
            {
                element = symbols[i];
                counter = int.Parse(symbols[i+1].ToString());

                while (counter > 0)
                {
                    result.Append(element);
                    counter--;
                }
            }

            return result.ToString();
        }
    }
}