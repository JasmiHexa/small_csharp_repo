namespace CSharpSmallOverloads;

public static class StringHelper
{
    // Overload #4: Format1 with single string parameter
    public static string Format1(string template)
    {
        return $"Formatted: {template}";
    }

    // Overload #5: Format1 with template and value
    public static string Format1(string template, object value)
    {
        return string.Format(template, value);
    }
}

