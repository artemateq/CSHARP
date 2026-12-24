static class Task1
{
    static void ShowTime()
    {
        Console.WriteLine("Час: " + DateTime.Now.ToString("HH:mm:ss"));
    }

    static void ShowDate()
    {
        Console.WriteLine("Дата: " + DateTime.Now.ToString("dd.MM.yyyy"));
    }

    static void ShowDay()
    {
        var culture = new System.Globalization.CultureInfo("uk-UA");
        Console.WriteLine("День тижня: " + DateTime.Now.ToString("dddd", culture));
    }

    static bool IsPositive(double value)
    {
        return value > 0;
    }

    static double TriangleArea(double side, double height)
    {
        return side * height / 2;
    }

    static double RectangleArea(double width, double height)
    {
        return width * height;
    }

    public static void Run()
    {
        Action show = ShowTime;
        show += ShowDate;
        show += ShowDay;
        show();

        Predicate<double> check = IsPositive;
        Func<double, double, double> triangle = TriangleArea;
        Func<double, double, double> rectangle = RectangleArea;

        double a = 6;
        double b = 4;

        if (check(a) && check(b))
        {
            Console.WriteLine("Площа трикутника: " + triangle(a, b));
            Console.WriteLine("Площа прямокутника: " + rectangle(a, b));
        }
    }
}
