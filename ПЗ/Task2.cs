delegate double Operation(double a, double b);

static class Task2
{
    static double Add(double a, double b)
    {
        return a + b;
    }

    static double Subtract(double a, double b)
    {
        return a - b;
    }

    static double Multiply(double a, double b)
    {
        return a * b;
    }

    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("На нуль ділити не можна");
            return double.NaN;
        }
        return a / b;
    }

    public static void Run()
    {
        double a = 10;
        double b = 5;

        Operation op = Add;
        Console.WriteLine($"{a} + {b} = {op(a, b)}");

        op = Subtract;
        Console.WriteLine($"{a} - {b} = {op(a, b)}");

        op = Multiply;
        Console.WriteLine($"{a} * {b} = {op(a, b)}");

        op = Divide;
        Console.WriteLine($"{a} / {b} = {op(a, b)}");
    }
}
