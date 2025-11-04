// See https://aka.ms/new-console-template for more information

public static class CreationHelpers
{
    public static void LockingReturn(string output)
    {
        Console.WriteLine(output);
        Console.ReadKey(true);
    }
    public static string? InputForFieldNClr(string output)
    {
        Console.Write(output);
        Console.WriteLine();
        return Console.ReadLine();
    }

    public static string? InputForField(string output)
    {
        Console.Clear();
        Console.Write(output);
        Console.WriteLine();
        return Console.ReadLine();
    }
    public static string? InputForFieldThrow(string output)
    {
        Console.Clear();
        Console.Write(output);
        Console.WriteLine();
        return ThrowIfNull(Console.ReadLine(), output);
    }
    public static string ThrowIfNull(string? input, string output)
    {
        if (input is null || input == " ")
            throw new ArgumentNullException($"{output} cannot be unAssigned");
        return input;
    }
    public static T InputForField<T>(string output, Func<T> result)
    {
        Console.Write(output);
        Console.WriteLine();
        return result();
    }
    public static bool InputForFieldKey(string output)
    {
        return InputForField($"{output}: [Y]es / [Any] no", () =>
        {
            var res =Console.ReadKey();
            return res.Key == ConsoleKey.Y;
        });
    }
}
