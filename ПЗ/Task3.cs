static class Task3
{
    static bool IsEven(int n)
    {
        return n % 2 == 0;
    }

    static bool IsOdd(int n)
    {
        return n % 2 != 0;
    }

    static bool IsPrime(int n)
    {
        if (n < 2)
            return false;
        for (int i = 2; i <= n / i; i++)
        {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static bool IsFibonacci(int n)
    {
        long a = 0;
        long b = 1;
        while (a < n)
        {
            (a, b) = (b, a + b);
        }
        return a == n;
    }

    public static void Run()
    {
        int number = 13;

        Predicate<int> even = IsEven;
        Predicate<int> odd = IsOdd;
        Predicate<int> prime = IsPrime;
        Predicate<int> fibonacci = IsFibonacci;

        Console.WriteLine("Число: " + number);
        Console.WriteLine("Парне: " + even(number));
        Console.WriteLine("Непарне: " + odd(number));
        Console.WriteLine("Просте: " + prime(number));
        Console.WriteLine("Фібоначчі: " + fibonacci(number));
    }
}
