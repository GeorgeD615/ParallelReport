namespace Parallel_module;

internal static class TaskExamples
{
    public static void TaskInit()
    {
        Task task1 = new Task(() => Console.WriteLine("Task1 is executed"));
        task1.Start();

        Task task2 = Task.Factory.StartNew(() => Console.WriteLine("Task2 is executed"));

        Task task3 = Task.Run(() => Console.WriteLine("Task3 is executed"));

        task1.Wait();   // ожидаем завершения задачи task1
        task2.Wait();   // ожидаем завершения задачи task2
        task3.Wait();   // ожидаем завершения задачи task3
    }

    public static void TaskAPI()
    {
        Console.WriteLine("=== Демонстрация свойств класса Task ===\n");

        // создаём задачу с объектом состояния (AsyncState)
        Task<int> task = new(state =>
        {
            Console.WriteLine($"Задача #{Task.CurrentId}: выполняется...");
            Thread.Sleep(1000);

            // намеренно генерируем исключение при определённом состоянии
            if ((string)state == "Ошибка")
                throw new InvalidOperationException("Ошибка внутри задачи!");

            return 42; // результат успешного выполнения
        }, "Ошибка");

        Console.WriteLine($"Перед запуском: Id={task.Id}, Status={task.Status}, IsCompleted={task.IsCompleted}");

        // запускаем задачу
        task.Start();

        try
        {
            // ожидаем выполнения (может сгенерировать AggregateException)
            task.Wait();
        }
        catch (AggregateException ae)
        {
            Console.WriteLine($"\nИсключение перехвачено в Main: {ae.InnerException?.Message}");
        }

        // выводим свойства после завершения
        Console.WriteLine("\n=== Состояние задачи после выполнения ===");
        Console.WriteLine($"AsyncState: {task.AsyncState}");
        Console.WriteLine($"Id: {task.Id}");
        Console.WriteLine($"CurrentId (вне задачи): {Task.CurrentId?.ToString() ?? "null"}");
        Console.WriteLine($"Status: {task.Status}");
        Console.WriteLine($"IsCompleted: {task.IsCompleted}");
        Console.WriteLine($"IsCompletedSuccessfully: {task.IsCompletedSuccessfully}");
        Console.WriteLine($"IsCanceled: {task.IsCanceled}");
        Console.WriteLine($"IsFaulted: {task.IsFaulted}");

        if (task.Exception != null)
        {
            Console.WriteLine($"Exception: {task.Exception.InnerException?.Message}");
        }

        Console.WriteLine("\n=== Создадим ещё одну успешную задачу ===");

        var okTask = Task.Run(() =>
        {
            Console.WriteLine($"Задача #{Task.CurrentId}: успешно завершится через 500 мс");
            Thread.Sleep(500);
            return 99;
        });

        okTask.Wait();
        Console.WriteLine($"Id: {okTask.Id}, Result: {okTask.Result}, Status: {okTask.Status}");
        Console.WriteLine($"IsCompletedSuccessfully: {okTask.IsCompletedSuccessfully}");
    }

    public static void TaskInner()
    {
        var outer = Task.Factory.StartNew(() =>      // внешняя задача
        {
            Console.WriteLine("Outer task starting...");
            var inner = Task.Factory.StartNew(() =>  // вложенная задача
            {
                Console.WriteLine("Inner task starting...");
                Thread.Sleep(2000);
                Console.WriteLine("Inner task finished.");
            }/*, TaskCreationOptions.AttachedToParent*/);
        });
        outer.Wait(); // ожидаем выполнения внешней задачи
        Console.WriteLine("End of Main");
    }

    public static void MultipleTasks()
    {
        Task[] tasks = new Task[3];
        for (var i = 0; i < tasks.Length; i++)
        {
            tasks[i] = new Task(() =>
            {
                Thread.Sleep(1000); // эмуляция долгой работы
                Console.WriteLine($"Task{i} finished");
            });
            tasks[i].Start();   // запускаем задачу
        }
        Console.WriteLine("Завершение метода Main");

        Task.WaitAll(tasks); // ожидаем завершения всех задач
    }

    public static void TaskResult()
    {
        int n1 = 4, n2 = 5;
        Task<int> sumTask = new Task<int>(() => Sum(n1, n2));
        sumTask.Start();

        int result = sumTask.Result;
        Console.WriteLine($"{n1} + {n2} = {result}"); // 4 + 5 = 9

        int Sum(int a, int b) => a + b;
    }

    public static void ContinuationTask()
    {
        Task<int> sumTask = new Task<int>(() => Sum(4, 5));

        // задача продолжения
        Task printTask = sumTask.ContinueWith(task => PrintResult(task.Result));

        sumTask.Start();

        // ждем окончания второй задачи
        printTask.Wait();
        Console.WriteLine("Конец метода Main");

        int Sum(int a, int b) => a + b;
        void PrintResult(int sum) => Console.WriteLine($"Sum: {sum}");
    }

    public static void EvenNumbersTaskExample()
    {
        const int N = 1_000_000;
        int[] numbers = [.. Enumerable.Range(1, N)];
        long totalCount = 0; // общий ресурс

        int taskCount = 4;
        int chunkSize = N / taskCount;
        Lock myLock = new();

        // создаём массив задач
        Task[] tasks = new Task[taskCount];

        for (int t = 0; t < taskCount; t++)
        {
            int start = t * chunkSize;
            int end = (t == taskCount - 1) ? N : start + chunkSize;

            tasks[t] = Task.Run(() =>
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

        // ожидаем завершения всех задач
        Task.WaitAll(tasks);

        Console.WriteLine($"Ожидаемое кол-во: {N / 2}");
        Console.WriteLine($"Фактическое кол-во: {totalCount}");
    }
}
