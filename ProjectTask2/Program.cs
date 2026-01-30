using System;

namespace ProjectTask2
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("Тестирование...");

            int numberOfReaders = 4; // количество читателей
            int numberOfWriters = 4; // количество писателей
            
            int numberOfReadings = 4; // количество чтений для каждого читателя
            int numberOfWritings = 4; // количество записей для каждого писателя

            List<Task> readTasks = new List<Task>();
            List<Task> writeTasks = new List<Task>();

            for (int i = 0; i < numberOfReaders; i++)
            {
                for (int j = 0; j < numberOfReadings; j++)
                {
                    readTasks.Add(Task.Run(() =>
                    {
                        int count = Server.GetCount();
                    }));
                }
            }

            for (int i = 0; i < numberOfWriters; i++)
            {
                for (int j = 0; j < numberOfWritings; j++)
                {
                    writeTasks.Add(Task.Run(() =>
                    {
                        Server.AddToCount(i + j);
                    }));
                }
            }

            // Сделано для чередование задач
            int freeTasks = 20;
            List<Task> tasks = new List<Task>(freeTasks);

            for (int i = 0;i < freeTasks; i++)
            {
                if (freeTasks == 0)
                    break;

                tasks.Add(writeTasks[i]);
                tasks.Add(readTasks[i]);

                freeTasks -= 2;
            }


            Console.WriteLine($"Запускаем {numberOfReaders} читателей по {numberOfReadings} чтений и {numberOfWriters} писателей по {numberOfWritings} записей...");

            await Task.WhenAll(tasks);

            Console.WriteLine($"Тестирование завершено...");
        }
    }
}
