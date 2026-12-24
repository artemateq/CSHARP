Console.OutputEncoding = System.Text.Encoding.UTF8;
if (OperatingSystem.IsWindows())
    Console.InputEncoding = System.Text.Encoding.Unicode;

while (true)
{
    Console.WriteLine("\n1 - Завдання 1");
    Console.WriteLine("2 - Завдання 2");
    Console.WriteLine("0 - Вихід");
    string choice = Input.Text("Вибір: ");

    if (choice == "1")
        Task1.Run();
    else if (choice == "2")
        Task2.Run();
    else if (choice == "0")
        break;
}
