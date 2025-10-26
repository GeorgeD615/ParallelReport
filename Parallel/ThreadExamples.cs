namespace Parallel_module;
using System.Threading;

class Closure
{
    public int counter;

    public void Increment()
    {
        counter++;
    }
}
internal static class ThreadExamples
{
    public static void TwoThreads()
    {
        // создаем новый поток
        var myThread = new Thread(Print);
        // запускаем поток myThread
        myThread.Start();

        // действия, выполняемые в главном потоке
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Главный поток: {i}");
            Thread.Sleep(400);
        }

        // действия, выполняемые во втором потокке
        static void Print()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Второй поток: {i}");
                Thread.Sleep(400);
            }
        }
    }

    public static void ThreadAPI()
    {
        Console.WriteLine("=== Демонстрация класса Thread ===\n");

        // Создаём поток, передавая ему метод Worker
        Thread thread = new(Worker);

        // Задаём имя потока
        thread.Name = "Рабочий поток #1";

        // Устанавливаем приоритет потока
        thread.Priority = ThreadPriority.AboveNormal;

        // Делаем поток активным (если true, процесс завершится даже если поток ещё работает)
        thread.IsBackground = false;

        Console.WriteLine($"[Main] Имя потока: {thread.Name}");
        Console.WriteLine($"[Main] Приоритет: {thread.Priority}");
        Console.WriteLine($"[Main] Фоновый поток? {thread.IsBackground}");

        // Запускаем поток
        thread.Start();

        // Проверим, жив ли поток
        Console.WriteLine($"[Main] Поток жив? {thread.IsAlive}");

        // Дадим потоку немного поработать
        Thread.Sleep(1500);

        // Прервём поток (он может быть в состоянии Sleep)
        Console.WriteLine("[Main] Прерываем поток...");
        thread.Interrupt();

        // Ожидаем завершения потока
        Console.WriteLine("[Main] Ждём завершения потока через Join...");
        thread.Join();

        Console.WriteLine($"[Main] Поток жив после Join? {thread.IsAlive}");

        Console.WriteLine("\n=== Работа завершена ===");

        static void Worker()
        {
            try
            {
                Console.WriteLine("\n[Worker] Поток запущен");
                Console.WriteLine($"[Worker] ID потока: {Thread.CurrentThread.ManagedThreadId}");
                Console.WriteLine($"[Worker] Текущий домен: {Thread.GetDomain().FriendlyName}");
                Console.WriteLine($"[Worker] ID домена: {Thread.GetDomainID()}");

                // Получим ExecutionContext текущего потока
                ExecutionContext? context = Thread.CurrentThread.ExecutionContext;
                Console.WriteLine($"[Worker] ExecutionContext: {context != null}");

                Console.WriteLine("[Worker] Выполняем работу (3 итерации с паузой)...");

                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"[Worker] Итерация {i}");
                    Thread.Sleep(1000); // поток «спит» — может быть прерван Interrupt()
                }

                Console.WriteLine("[Worker] Работа завершена без прерываний.");
            }
            catch (ThreadInterruptedException)
            {
                Console.WriteLine("[Worker] Поток был прерван (Thread.Interrupt).");
            }
            finally
            {
                Console.WriteLine("[Worker] Поток завершает работу.");
            }
        }
    }

    public static void ThreadsSync()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];

        long totalCount = 0; // общий ресурс

        int threadCount = 4;
        int chunkSize = N / threadCount;

        Thread[] threads = new Thread[threadCount];
        
        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                for (int i = start; i < end; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        ++totalCount;
                    }
                }
            });

            threads[t].Name = $"Поток {t + 1}";
        }

        for (int t = 0; t < threadCount; t++) threads[t].Start();
        for(int t = 0; t < threadCount; t++) threads[t].Join();

        Console.WriteLine($"Ожидаемое кол-во: {N/2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadsSyncMonitor()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0;

        int threadCount = 4;
        int chunkSize = N / threadCount;
        Thread[] threads = new Thread[threadCount];
        object locker = new();

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                bool entered = false;
                try
                {
                    for (int i = start; i < end; i++)
                    {
                        if (numbers[i] % 2 == 0)
                        {
                            Monitor.Enter(locker, ref entered);
                            totalCount++;
                            Monitor.Exit(locker);
                            entered = false;
                        }
                    }
                }
                finally
                {
                    if (entered)
                        Monitor.Exit(locker);
                }
            });
        }

        foreach (var th in threads) th.Start();
        foreach (var th in threads) th.Join();

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadsSyncLock()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0;

        int threadCount = 4;
        int chunkSize = N / threadCount;
        Thread[] threads = new Thread[threadCount];
        Lock myLock = new();

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                for (int i = start; i < end; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        using (myLock.EnterScope())
                        {
                            totalCount++;
                        }
                    }
                }
            });
        }

        foreach (var th in threads) th.Start();
        foreach (var th in threads) th.Join();

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadsSyncARE()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0;

        int threadCount = 4;
        int chunkSize = N / threadCount;
        Thread[] threads = new Thread[threadCount];
        AutoResetEvent are = new(true); // в сигнальном состоянии

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                for (int i = start; i < end; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        are.WaitOne();   // вход в критическую секцию
                        totalCount++;
                        are.Set();       // разрешаем другим потокам
                    }
                }
            });
        }

        foreach (var th in threads) th.Start();
        foreach (var th in threads) th.Join();

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadSyncMutex()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0;

        int threadCount = 4;
        int chunkSize = N / threadCount;
        Thread[] threads = new Thread[threadCount];
        Mutex mutex = new();

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                for (int i = start; i < end; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        mutex.WaitOne();
                        totalCount++;
                        mutex.ReleaseMutex();
                    }
                }
            });
        }

        foreach (var th in threads) th.Start();
        foreach (var th in threads) th.Join();

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadSyncSemaphore()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0;

        int threadCount = 4;
        int chunkSize = N / threadCount;
        Thread[] threads = new Thread[threadCount];
        Semaphore semaphore = new(1, 1); // разрешаем 1 потоку одновременно

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            threads[t] = new(() =>
            {
                for (int i = start; i < end; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        semaphore.WaitOne();
                        totalCount++;
                        semaphore.Release();
                    }
                }
            });
        }

        foreach (var th in threads) th.Start();
        foreach (var th in threads) th.Join();

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }

    public static void ThreadPoolTest()
    {
        const int N = 1_000_000;
        int[] numbers = Enumerable.Range(1, N).ToArray();

        long totalCount = 0; // общий ресурс
        int threadCount = 4;
        int chunkSize = N / threadCount;

        object locker = new();
        CountdownEvent countdown = new(threadCount); // позволяет ждать завершения всех задач

        for (int t = 0; t < threadCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == threadCount - 1) ? N : start + chunkSize;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    for (int i = start; i < end; i++)
                    {
                        if (numbers[i] % 2 == 0)
                        {
                            lock (locker)
                            {
                                totalCount++;
                            }
                        }
                    }
                }
                finally
                {
                    countdown.Signal(); // уменьшает счётчик, когда задача завершена
                }
            });
        }

        countdown.Wait(); // ждём, пока все потоки из пула закончат работу

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }
}
