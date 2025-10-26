namespace Parallel_module;

//Делегаты
public delegate int Operation(int a, int b);

public class MathOperations
{
    public int Add(int x, int y)
    {
        Console.WriteLine($"Выполняется сложение: {x} + {y}");
        return x + y;
    }

    public int Multiply(int x, int y)
    {
        Console.WriteLine($"Выполняется умножение: {x} * {y}");
        return x * y;
    }
}

public class Calculator
{
    public void ExecuteOperation(int a, int b, Operation operation)
    {
        // Вызываем метод, на который указывает делегат
        int result = operation(a, b);
        Console.WriteLine($"Результат операции: {result}\n");
    }
}
