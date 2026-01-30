using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectTask3
{
    public static class Program
    {
        // Регулярное выражение для формата 1
        private static readonly Regex regexFormat1 = new Regex(
            @"^(?<date>\d{2}\.\d{2}\.\d{4})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d{3})\s+(?<level>\w+)\s+(?<message>.*)$", RegexOptions.Compiled);

        // Регулярное выражение для формата 2
        private static readonly Regex regexFormat2 = new Regex(
            @"^(?<date>\d{4}-\d{2}-\d{2})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\|\s*(?<level>\w+)\|\d+\|(?<method>[^|]+)\|\s*(?<message>.*)$", RegexOptions.Compiled);

        
        public static void Main(string[] args)
        {
            Console.WriteLine("Введите путь входного файла логов:");
            string inputPath = Console.ReadLine();

            Console.WriteLine("Введите путь выходного файла логов:");
            string outputPath = Console.ReadLine();

            Console.WriteLine("Введите путь выходного файлу логов с ошибками:");
            string errorPath = Console.ReadLine();

            CheckExistsFile(inputPath, $"Входной файл {inputPath} не найден!");
            CheckExistsFile(outputPath, $"Выходной файл {outputPath} не найден!");
            CheckExistsFile(errorPath, $"Файл с ошибками {errorPath} не найден!");

            LoggingProcess(inputPath, outputPath, errorPath);
        }

        /// <summary>
        /// Процесс логгирования
        /// </summary>
        /// <param name="inputPath"></param>
        /// <param name="outputPath"></param>
        /// <param name="errorPath"></param>
        private static void LoggingProcess(string inputPath, string outputPath, string errorPath)
        {
            using(var reader = new StreamReader(inputPath))
            using(var writer = new StreamWriter(outputPath))
            using(var error = new StreamWriter(errorPath))
            {
                string log = string.Empty;
                while((log = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(log))
                        continue;

                    LogFormat newLog = ParseFormat(log);

                    if (newLog != null)
                    {
                        string output = $"{newLog.Date}\t{newLog.Time}\t{newLog.Level}\t{newLog.Method}\t{newLog.Message}";
                        writer.WriteLine(output);
                    }
                    else
                        error.WriteLine(log);
                }
            }
        }

        /// <summary>
        /// Проверка сущевствования файлов
        /// </summary>
        /// <param name="path"></param>
        /// <param name="message"></param>
        private static void CheckExistsFile(string? path, string message)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine(message);
                Console.ReadLine();
                return;
            }
        }

        /// <summary>
        /// Процесс парсинга в другой формат
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        private static LogFormat? ParseFormat(string log)
        {
            var match1 = regexFormat1.Match(log);
            if (match1.Success)
            {
                return new LogFormat
                {
                    Date = ConvertDate(match1.Groups[1].Value, "dd.MM.yyyy", "yyyy-MM-dd"),
                    Time = match1.Groups[2].Value,
                    Level = ConvertLevel(match1.Groups[3].Value),
                    Method = "DEFAULT",
                    Message = match1.Groups[4].Value.Trim()
                };
            }

            var match2 = regexFormat2.Match(log);
            if (match2.Success)
            {
                return new LogFormat
                {
                    Date = match2.Groups[1].Value,
                    Time = match2.Groups[2].Value,
                    Level = ConvertLevel(match2.Groups[3].Value),
                    Method = match2.Groups[4].Value,
                    Message = match2.Groups[5].Value,
                };
            }

            return null;
        }

        /// <summary>
        /// Конвертация в новый формат дату
        /// </summary>
        /// <returns></returns>
        private static string ConvertDate(string date, string oldFormat, string newFormat)
        {
            if(DateTime.TryParseExact(date, oldFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate ))
                return newDate.ToString(newFormat);
            
            return date;
        }

        /// <summary>
        /// Конвертация в новый формат уровня логгирования
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        private static string ConvertLevel(string level)
        {
            switch(level.ToUpper())
            {
                case "INFORMATION":
                    return "INFO";
                case "WARNING":
                    return "WARN";
                default:
                    return level.ToUpper();
            }
        }
    }
}
