namespace Parallel_module;

internal static class ParallelExamples
{
    public static void ParallelInvoke()
    {
        Parallel.Invoke(
            Print,
            () =>
            {
                Console.WriteLine($"Выполняется задача {Task.CurrentId}");
                Thread.Sleep(3000);
            },
            () => Square(5)
        );

        void Print()
        {
            Console.WriteLine($"Выполняется задача {Task.CurrentId}");
            Thread.Sleep(3000);
        }
        

        void Square(int n)
        {
            Console.WriteLine($"Выполняется задача {Task.CurrentId}");
            Thread.Sleep(3000);
            Console.WriteLine($"Результат {n * n}");
        }
    }

    public static void ParallelFor()
    {
        Parallel.For(1, 5, Square);

        // вычисляем квадрат числа
        static void Square(int n)
        {
            Console.WriteLine($"Выполняется задача {Task.CurrentId}");
            Console.WriteLine($"Квадрат числа {n} равен {n * n}");
            Thread.Sleep(2000);
        }
    }

    public static void ParallelForEach()
    {
        ParallelLoopResult result = Parallel.ForEach(
               [1, 3, 5, 8],
               Square
        );

        // вычисляем квадрат числа
        void Square(int n)
        {
            Console.WriteLine($"Выполняется задача {Task.CurrentId}");
            Console.WriteLine($"Квадрат числа {n} равен {n * n}");
            Thread.Sleep(2000);
        }
    }

    public static void EvenNumbersParallelExample()
    {
        const int N = 1_000_000;
        int[] numbers = Enumerable.Range(1, N).ToArray();

        long totalCount = 0; // общий счётчик
        Lock myLock = new();

        Parallel.For(0, N, i =>
        {
            if (numbers[i] % 2 == 0)
            {
                using (myLock.EnterScope())
                {
                    totalCount++;
                }
            }
        });

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }
}
