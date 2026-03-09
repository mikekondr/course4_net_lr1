using System.Diagnostics;

namespace LR1
{
    class Program
    {

        static Stopwatch stopwatch = new Stopwatch();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Програма запущена ===\n");
            stopwatch.Reset();

            Sync().Wait();

            stopwatch.Reset();

            Async().Wait();

            Console.WriteLine("=== Програма завершена ===");
        }

        static async Task Sync()
        {
            Console.WriteLine("--- 1. Асинхронно/послідовне виконання ---");
            stopwatch.Start();

            await SimulateWorkAsync("Завдання А");
            await SimulateWorkAsync("Завдання Б");
            await SimulateWorkAsync("Завдання В");

            stopwatch.Stop();
            Console.WriteLine($"Час виконання асинхронно/послідовних методів: " +
                $"{stopwatch.ElapsedMilliseconds} мс\n");
        }

        static async Task Async()
        {
            Console.WriteLine("--- 2. Асинхронно/паралельне виконання ---");
            stopwatch.Start();

            Task task1 = Task.Run(() => SimulateWorkAsync("Завдання А"));
            Task task2 = Task.Run(() => SimulateWorkAsync("Завдання Б"));
            Task task3 = Task.Run(() => SimulateWorkAsync("Завдання В"));

            await Task.WhenAll(task1, task2, task3);

            stopwatch.Stop();
            Console.WriteLine($"Час виконання асинхронно/паралельних методів: " +
                $"{stopwatch.ElapsedMilliseconds} мс\n");
        }

        static async Task SimulateWorkAsync(string taskName)
        {
            Console.WriteLine($"[{taskName}] розпочато...");
            await Task.Delay(2000);
            Console.WriteLine($"[{taskName}] завершено.");
        }
    }
}