namespace CSharpSmallOverloads;

public static class Calculator
{
    // Overload #1: Add two integers
    public static int Add(int a, int b)
    {
        return a + b;
    }

    // Overload #2: Add two doubles
    public static double Add(double a, double b)
    {
        return a + b;
    }

    // Overload #3: Add three integers
    public static int Add(int a, int b, int c)
    {
        return a + b + c;
    }
}

