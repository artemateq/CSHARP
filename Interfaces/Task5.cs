interface IDrivable
{
    void StartEngine();
    void StopEngine();
    void Drive();
}

class Car : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Автомобіль: двигун запущено");
    }

    public void StopEngine()
    {
        Console.WriteLine("Автомобіль: двигун зупинено");
    }

    public void Drive()
    {
        Console.WriteLine("Автомобіль їде");
    }
}

class Motorcycle : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Мотоцикл: двигун запущено");
    }

    public void StopEngine()
    {
        Console.WriteLine("Мотоцикл: двигун зупинено");
    }

    public void Drive()
    {
        Console.WriteLine("Мотоцикл їде");
    }
}
