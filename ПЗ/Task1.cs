delegate void MessageDelegate(string message);

static class Task1
{
    static void Print(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static void Red(string message)
    {
        Print(message, ConsoleColor.Red);
    }

    static void Green(string message)
    {
        Print(message, ConsoleColor.Green);
    }

    static void Blue(string message)
    {
        Print(message, ConsoleColor.Blue);
    }

    public static void Run()
    {
        MessageDelegate show = Red;
        show += Green;
        show += Blue;
        show("Привіт, світ!");
    }
}
