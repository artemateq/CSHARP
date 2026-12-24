class DataCollection
{
    private List<string> items = new List<string>();

    public event Action<string>? Added;
    public event Action<string>? Removed;
    public event Action<string, string>? Changed;

    public void Add(string item)
    {
        items.Add(item);
        Added?.Invoke(item);
    }

    public void Remove(string item)
    {
        if (items.Remove(item))
            Removed?.Invoke(item);
    }

    public void Change(string oldItem, string newItem)
    {
        int index = items.IndexOf(oldItem);
        if (index != -1)
        {
            items[index] = newItem;
            Changed?.Invoke(oldItem, newItem);
        }
    }
}

class MyConsoleLogger
{
    public void LogAdded(string item)
    {
        Console.WriteLine("Додано: " + item);
    }

    public void LogRemoved(string item)
    {
        Console.WriteLine("Видалено: " + item);
    }

    public void LogChanged(string oldItem, string newItem)
    {
        Console.WriteLine($"Змінено: {oldItem} -> {newItem}");
    }
}

static class Task4
{
    public static void Run()
    {
        DataCollection data = new DataCollection();
        MyConsoleLogger logger = new MyConsoleLogger();

        data.Added += logger.LogAdded;
        data.Removed += logger.LogRemoved;
        data.Changed += logger.LogChanged;

        data.Add("Яблуко");
        data.Add("Банан");
        data.Change("Банан", "Груша");
        data.Remove("Яблуко");
    }
}
