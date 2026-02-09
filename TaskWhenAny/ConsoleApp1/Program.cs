namespace ConsoleApp1;

internal class Program
{
    static async Task Main(string[] args)
    {
        var result = await WhenAny([
            Task.Delay(2000).ContinueWith((_) => "2000"),
            Task.Delay(3000).ContinueWith((_) => "3000"),
            Task.Delay(1000).ContinueWith((_) => "1000"),
        ]);

        Console.WriteLine($"Hello, World! from {result}");
    }

    static Task<T> WhenAny<T>(Task<T>[] tasks)
    {
        var tsc = new TaskCompletionSource<T>();
        foreach (var task in tasks)
        {
            task.ContinueWith<T>((x, _) =>
            {
                if (!tsc.Task.IsCompleted)
                    tsc.SetResult(x.Result);

                return x.Result;
            }, null);
        }

        return tsc.Task;
    }
}
