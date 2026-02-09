namespace SortedListClearDuplicates;

internal class Program
{
    static void Main(string[] args)
    {
        var initial = new List<int>() { 1, 1, 2, 3, 3, 3, 4, 5, 6, 6, 6 };
        var expected = new List<int>() { 1, 2, 3, 4, 5, 6 };
        ClearDuplicates(initial);

        var result = string.Join(',', initial);
        var expectedString = string.Join(',', expected);

        if (!string.Equals(result, expectedString))
            throw new InvalidOperationException($"Received: {result}\nExpected: {expectedString}");


        Console.WriteLine($"Hello, World! from {nameof(ClearDuplicates)}");
    }

    private static void ClearDuplicates(List<int> initial)
    {
        if (initial.Count <= 1)
            return;

        var deletedCount = 0;
        for (var i = initial.Count - 1; i > deletedCount; i--)
        {
            var keepDeleting = true;
            do
            {
                var effectiveIndex = i - deletedCount;
                if (effectiveIndex == 0)
                    break;

                var currentChar = initial[effectiveIndex];
                keepDeleting = initial.ElementAt(effectiveIndex) == initial[effectiveIndex - 1];
                if (keepDeleting)
                {
                    initial.RemoveAt(effectiveIndex);
                    deletedCount++;
                }
            } while (keepDeleting);
        }
    }
}
