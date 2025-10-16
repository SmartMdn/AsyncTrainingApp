using System.Diagnostics;

var processor = new DataProcessor();
await processor.RunAsync();

public class DataProcessor
{
    public async Task RunAsync()
    {
        Console.WriteLine("Сравнение синхронной и асинхронной обработки\n");
        await RunSynchronousProcessingAsync();
        await RunAsynchronousProcessingAsync();
        DisplayComparison();
    }

    private Stopwatch _syncStopwatch = new();
    private Stopwatch _asyncStopwatch = new();

    private async Task RunSynchronousProcessingAsync()
    {
        Console.WriteLine("СИНХРОННАЯ ОБРАБОТКА");
        _syncStopwatch.Start();
        var result1 = ProcessData("Файл 1");
        Console.WriteLine(result1);
        var result2 = ProcessData("Файл 2");
        Console.WriteLine(result2);
        var result3 = ProcessData("Файл 3");
        Console.WriteLine(result3);
        _syncStopwatch.Stop();
        Console.WriteLine($"\nОбщее время синхронной обработки: {_syncStopwatch.ElapsedMilliseconds / 1000.0:F2} секунд\n");
    }

    private async Task RunAsynchronousProcessingAsync()
    {
        Console.WriteLine("АСИНХРОННАЯ ОБРАБОТКА");
        _asyncStopwatch.Start();
        
        var task1 = ProcessDataAsync("Файл 1");
        var task2 = ProcessDataAsync("Файл 2");
        var task3 = ProcessDataAsync("Файл 3");
        
        var tasks = new List<Task<string>> { task1, task2, task3 };

        while (tasks.Count > 0)
        {
            var completedTask = await Task.WhenAny(tasks);
            var result = await completedTask;
            Console.WriteLine(result);
            tasks.Remove(completedTask);
        }

        _asyncStopwatch.Stop();
        Console.WriteLine($"\nОбщее время асинхронной обработки: {_asyncStopwatch.ElapsedMilliseconds / 1000.0:F2} секунд\n");
    }

    private void DisplayComparison()
    {
        Console.WriteLine("СРАВНЕНИЕ РЕЗУЛЬТАТОВ");
        Console.WriteLine($"Синхронная обработка: {_syncStopwatch.ElapsedMilliseconds / 1000.0:F2} сек");
        Console.WriteLine($"Асинхронная обработка: {_asyncStopwatch.ElapsedMilliseconds / 1000.0:F2} сек");
        Console.WriteLine($"Выигрыш во времени: ~{(_syncStopwatch.ElapsedMilliseconds - _asyncStopwatch.ElapsedMilliseconds) / 1000.0:F2} сек");
        Console.WriteLine($"Ускорение в {_syncStopwatch.ElapsedMilliseconds / (double)_asyncStopwatch.ElapsedMilliseconds:F2} раз");
    }
    private string ProcessData(string dataName)
    {
        var stopwatch = Stopwatch.StartNew();
        Thread.Sleep(3000);
        stopwatch.Stop();
        return $"Обработка '{dataName}' завершена за {stopwatch.ElapsedMilliseconds / 1000.0:F2} секунды";
    }
    private async Task<string> ProcessDataAsync(string dataName)
    {
        var stopwatch = Stopwatch.StartNew();

        // Симуляция длительной операции
        await Task.Delay(3000);

        stopwatch.Stop();
        return $"Обработка '{dataName}' завершена за {stopwatch.ElapsedMilliseconds / 1000.0:F2} секунды";
    }
}
