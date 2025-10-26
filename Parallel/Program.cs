using Parallel_module;

//Делегаты
//var math = new MathOperations();
//var calc = new Calculator();

//calc.ExecuteOperation(5, 3, math.Add);
//calc.ExecuteOperation(5, 3, math.Multiply);

// Анонимный метод
//Operation subtract = delegate (int x, int y)
//{
//    Console.WriteLine($"Анонимное вычитание: {x} - {y}");
//    return x - y;
//};

//calc.ExecuteOperation(8, 3, subtract);

//Лямбда-функция
//calc.ExecuteOperation(5, 3, (int x, int y) => { return x / y; });

//Делагаты общего назначения
//Action<string> print = name => Console.WriteLine($"Привет, {name}!");
//Func<int, int, int> add = (a, b) => a + b;

//Linq
//List<int> array = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
//var newArray = array.Where(num => num % 2 == 0).Select(num => num * num);
//Console.WriteLine(string.Join(',', newArray));

//ThreadExamples.TwoThreads();
//ThreadExamples.ThreadAPI();

//Ловушка замыкания
//for (int i = 0; i < 5; i++)
//{
//    new Thread(() => Console.WriteLine($"Поток: {i}")).Start();
//}

//Примитивы синхронизации
//ThreadExamples.ThreadsSync();
//ThreadExamples.ThreadsSyncMonitor();
//ThreadExamples.ThreadsSyncLock();
//ThreadExamples.ThreadsSyncARE();
//ThreadExamples.ThreadSyncMutex();
//ThreadExamples.ThreadSyncSemaphore();

//ThreadPool
//ThreadExamples.ThreadPoolTest();

//Task
//TaskExamples.TaskInit();
//TaskExamples.TaskAPI();
//TaskExamples.TaskInner();
//TaskExamples.MultipleTasks();
//TaskExamples.TaskResult();
//TaskExamples.ContinuationTask();
//TaskExamples.EvenNumbersTaskExample();

//Parallel
//ParallelExamples.ParallelInvoke();
//ParallelExamples.ParallelFor();
//ParallelExamples.ParallelForEach();
//ParallelExamples.EvenNumbersParallelExample();

//CancelationToken
//CancellationTokenExamples.Soft();
//CancellationTokenExamples.Hard();

//PLINQ
//PLINQExamples.AsParallel();
//PLINQExamples.ForAll();
//PLINQExamples.AsOrdered();
//PLINQExamples.EvenNumbersPLINQExample();

