class Program
{
    static async Task Main(string[] args)
    {
       
        try
        {
            Task<string> task1 = FetchDataAsync("Service A", 2000);
            Task<string> task2 = FetchDataAsync("Service B", 1000);
            Task<string> task3 = FetchDataAsync("Service C", 1500, shouldFail: true);

            string[] results = await Task.WhenAll(task1, task2, task3);

            Console.WriteLine("\nAll data retrieved successfully:");
            foreach (var result in results)
            {
                Console.WriteLine($"- {result}");
            }
        }
        catch (Exception)
        {
            Console.WriteLine("\n[Error]: One or more operations failed.");
        }

        Console.WriteLine("\nDone");
    }

    static async Task<string> FetchDataAsync(string sourceName, int delay, bool shouldFail = false)
    {
        Console.WriteLine($"[Requesting] {sourceName} (will take {delay}ms)...");

        await Task.Delay(delay);

        if (shouldFail)
        {
            throw new Exception($"Connection to {sourceName} timed out.");
        }

        Console.WriteLine($"[Received] {sourceName} data.");
        return $"{sourceName} Data Content";
    }
}