class CreditCard
{
    public string Number { get; }
    public string Owner { get; }
    public string ExpiryDate { get; }
    public decimal CreditLimit { get; }
    public decimal Money { get; private set; }
    public decimal TargetSum { get; set; }
    private string pin;

    public event Action<decimal>? ToppedUp;
    public event Action<decimal>? Spent;
    public event Action? CreditStarted;
    public event Action? TargetReached;
    public event Action? PinChanged;

    public CreditCard(string number, string owner, string expiryDate, string pin, decimal creditLimit, decimal money)
    {
        Number = number;
        Owner = owner;
        ExpiryDate = expiryDate;
        this.pin = pin;
        CreditLimit = creditLimit;
        Money = money;
    }

    public void TopUp(decimal sum)
    {
        if (sum <= 0)
            return;

        decimal before = Money;
        Money += sum;
        ToppedUp?.Invoke(sum);

        if (before < TargetSum && Money >= TargetSum)
            TargetReached?.Invoke();
    }

    public void Spend(decimal sum)
    {
        if (sum <= 0)
            return;

        if (sum > Money + CreditLimit)
        {
            Console.WriteLine("Недостатньо коштів");
            return;
        }

        decimal before = Money;
        Money -= sum;
        Spent?.Invoke(sum);

        if (before >= 0 && Money < 0)
            CreditStarted?.Invoke();
    }

    public void ChangePin(string oldPin, string newPin)
    {
        if (oldPin != pin)
        {
            Console.WriteLine("Неправильний PIN");
            return;
        }

        pin = newPin;
        PinChanged?.Invoke();
    }

    public void Show()
    {
        Console.WriteLine($"Картка: {Number}");
        Console.WriteLine($"Власник: {Owner}");
        Console.WriteLine($"Термін дії: {ExpiryDate}");
        Console.WriteLine($"Кредитний ліміт: {CreditLimit}");
        Console.WriteLine($"Сума грошей: {Money}");
    }
}

static class Task2
{
    public static void Run()
    {
        CreditCard card = new CreditCard("0000 0000 0000 0000", "Іваненко Іван Іванович", "12/28", "1234", 5000, 1000);
        card.TargetSum = 3000;

        card.ToppedUp += sum => Console.WriteLine("Поповнення: " + sum);
        card.Spent += sum => Console.WriteLine("Витрата: " + sum);
        card.CreditStarted += () => Console.WriteLine("Почали використовувати кредитні гроші");
        card.TargetReached += () => Console.WriteLine("Досягнуто задану суму");
        card.PinChanged += () => Console.WriteLine("PIN змінено");

        card.Show();
        card.Spend(2000);
        card.TopUp(5000);
        card.ChangePin("1234", "4321");
        card.Show();
    }
}
