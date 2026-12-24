Console.OutputEncoding = System.Text.Encoding.UTF8;

MyArray array = new MyArray(new int[] { 5, 2, 9, 1, 7 });

Console.WriteLine("Завдання 1");
array.Show();
array.Show("Елементи масиву:");

Console.WriteLine("\nЗавдання 2");
Console.WriteLine("Максимум: " + array.Max());
Console.WriteLine("Мінімум: " + array.Min());
Console.WriteLine("Середнє: " + array.Avg());
Console.WriteLine("Пошук 9: " + array.Search(9));
Console.WriteLine("Пошук 100: " + array.Search(100));

Console.WriteLine("\nЗавдання 3");
array.SortAsc();
array.Show("За зростанням:");
array.SortDesc();
array.Show("За спаданням:");
array.SortByParam(true);
array.Show("SortByParam(true):");
array.SortByParam(false);
array.Show("SortByParam(false):");

Console.WriteLine("\nЗавдання 4");
IShape[] shapes = { new Circle(5), new Rectangle(4, 6), new Triangle(3, 4, 5) };
foreach (IShape shape in shapes)
{
    Console.WriteLine(shape.GetType().Name);
    Console.WriteLine($"Площа: {shape.CalculateArea():F2}");
    Console.WriteLine($"Периметр: {shape.CalculatePerimeter():F2}");
}

Console.WriteLine("\nЗавдання 5");
IDrivable[] vehicles = { new Car(), new Motorcycle() };
foreach (IDrivable vehicle in vehicles)
{
    vehicle.StartEngine();
    vehicle.Drive();
    vehicle.StopEngine();
}
