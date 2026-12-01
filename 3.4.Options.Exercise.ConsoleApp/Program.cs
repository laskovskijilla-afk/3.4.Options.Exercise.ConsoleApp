using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using _3._4.Options.Exercise.ConsoleApp;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var services = new ServiceCollection();
services.Configure<CalculatorOptions>(configuration.GetSection(CalculatorOptions.SectionName));
services.AddTransient<ICalculatorService, CalculatorService>();

using var provider = services.BuildServiceProvider();
var monitor = provider.GetRequiredService<IOptionsMonitor<CalculatorOptions>>();
var calculator = provider.GetRequiredService<ICalculatorService>();

void PrintOperations(string defaultOp, double a = 12, double b = 4)
{
    Console.WriteLine($"Поточна операція за замовчуванням: {defaultOp}");
    Console.WriteLine($"Додавання ({a} + {b}) = {calculator.Add(a, b)}");
    Console.WriteLine($"Віднімання ({a} - {b}) = {calculator.Subtract(a, b)}");
    Console.WriteLine($"Множення ({a} * {b}) = {calculator.Multiply(a, b)}");
    Console.WriteLine($"Ділення ({a} / {b}) = {calculator.Divide(a, b)}");
    Console.WriteLine($"Результат операції за замовчуванням [{defaultOp}] для ({a}, {b}): {calculator.Calculate(defaultOp, a, b)}");
    Console.WriteLine(new string('-', 60));
}

PrintOperations(monitor.CurrentValue.DefaultOperation);

monitor.OnChange(opts =>
{
    Console.WriteLine($"\n[OnChange] Нова операція за замовчуванням: {opts.DefaultOperation}");
    PrintOperations(opts.DefaultOperation);
});

Console.WriteLine($"Змініть \"DefaultOperation\" у файлі: {Path.Combine(AppContext.BaseDirectory, "appsettings.json")}");
Console.WriteLine("Збережіть файл (Ctrl+S), перевірте вивід у консолі, а потім натисніть Enter для перевірки ділення на нуль...");
Console.ReadLine();

try
{
    calculator.Divide(10, 0);
}
catch (DivideByZeroException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("Натисніть Enter для завершення...");
Console.ReadLine();