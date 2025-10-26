namespace Parallel_module;

internal static class PLINQExamples
{
    public static void AsParallel()
    {
        int[] numbers = [.. Enumerable.Range(0, 100)];
        var squares = numbers.AsParallel().Select(Square);

        foreach (var n in squares)
            Console.WriteLine(n);

        static int Square(int n) => n * n;
    }

    public static void ForAll()
    {
        int[] numbers = [.. Enumerable.Range(0, 100)];

        numbers.AsParallel().Select(Square).ForAll(Console.WriteLine);

        static int Square(int n) => n * n;
    }

    public static void AsOrdered()
    {
        int[] numbers = [.. Enumerable.Range(0, 100)];

        var squares = numbers.AsParallel().AsOrdered().Select(Square);

        foreach (var n in squares)
            Console.WriteLine(n);

        static int Square(int n) => n * n;
    }

    public static void EvenNumbersPLINQExample()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];

        long totalCount = numbers
            .AsParallel() 
            .Count(n => n % 2 == 0);

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }
}
