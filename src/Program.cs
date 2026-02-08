namespace CSharpSmallOverloads;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Demonstrating 5 overloaded methods across 3 files:");
        Console.WriteLine();

        // Overload #1: Add two integers (from Calculator.cs)
        var result1 = Calculator.Add(10, 20);
        Console.WriteLine($"Calculator.Add(10, 20) = {result1}");

        // Overload #2: Add two doubles (from Calculator.cs)
        var result2 = Calculator.Add(3.14, 2.86);
        Console.WriteLine($"Calculator.Add(3.14, 2.86) = {result2}");

        // Overload #3: Add three integers (from Calculator.cs)
        var result3 = Calculator.Add(5, 10, 15);
        Console.WriteLine($"Calculator.Add(5, 10, 15) = {result3}");

        // Overload #4: Format1 with single parameter (from StringHelper.cs)
        var result4 = StringHelper.Format1("Hello World");
        Console.WriteLine($"StringHelper.Format1(\"Hello World\") = {result4}");

        // Overload #5: Format1 with template and value (from StringHelper.cs)
        var result5 = StringHelper.Format1("Value: {0}", 42);
        Console.WriteLine($"StringHelper.Format1(\"Value: {{0}}\", 42) = {result5}");
    }
}

