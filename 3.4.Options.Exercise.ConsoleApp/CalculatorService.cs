namespace _3._4.Options.Exercise.ConsoleApp;

public interface ICalculatorService
{
    double Add(double a, double b);
    double Subtract(double a, double b);
    double Multiply(double a, double b);
    double Divide(double a, double b);
    double Calculate(string operation, double a, double b);
}

public class CalculatorService : ICalculatorService
{
    public double Add(double a, double b) => a + b;

    public double Subtract(double a, double b) => a - b;

    public double Multiply(double a, double b) => a * b;

    public double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Помилка: ділення на нуль неможливе.");
        }

        return a / b;
    }

    public double Calculate(string operation, double a, double b)
    {
        return operation.Trim().ToLowerInvariant() switch
        {
            "add" or "addition" or "+" => Add(a, b),
            "subtract" or "subtraction" or "-" => Subtract(a, b),
            "multiply" or "multiplication" or "*" => Multiply(a, b),
            "divide" or "division" or "/" => Divide(a, b),
            _ => throw new ArgumentException($"Невідома арифметична операція: '{operation}'.")
        };
    }
}