static class Input
{
    public static string Text(string message)
    {
        Console.Write(message);
        string? line = Console.ReadLine();
        if (line == null)
            Environment.Exit(0);
        return line.Trim();
    }

    public static decimal Number(string message)
    {
        while (true)
        {
            if (decimal.TryParse(Text(message), out decimal number) && number >= 0)
                return number;
            Console.WriteLine("Введіть коректне число");
        }
    }
}
