class Employee
{
    public string Name { get; set; } = "";
    public string Position { get; set; } = "";
    public decimal Salary { get; set; }
    public string Email { get; set; } = "";

    public override string ToString()
    {
        return $"{Name} | {Position} | {Salary} | {Email}";
    }
}

static class Task1
{
    static List<Employee> employees = new List<Employee>
    {
        new Employee { Name = "Іваненко Іван", Position = "Програміст", Salary = 40000, Email = "ivan@company.com" },
        new Employee { Name = "Петренко Марія", Position = "Менеджер", Salary = 35000, Email = "maria@company.com" }
    };

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Показати всіх");
            Console.WriteLine("2 - Додати");
            Console.WriteLine("3 - Видалити");
            Console.WriteLine("4 - Змінити");
            Console.WriteLine("5 - Пошук");
            Console.WriteLine("6 - Сортування");
            Console.WriteLine("0 - Назад");

            switch (Input.Text("Вибір: "))
            {
                case "1": Show(employees); break;
                case "2": Add(); break;
                case "3": Remove(); break;
                case "4": Edit(); break;
                case "5": Search(); break;
                case "6": Sort(); break;
                case "0": return;
            }
        }
    }

    static void Show(List<Employee> list)
    {
        if (list.Count == 0)
            Console.WriteLine("Нікого не знайдено");

        foreach (Employee e in list)
            Console.WriteLine(e);
    }

    static Employee Read()
    {
        return new Employee
        {
            Name = Input.Text("ПІБ: "),
            Position = Input.Text("Посада: "),
            Salary = Input.Number("Зарплата: "),
            Email = Input.Text("Email: ")
        };
    }

    static Employee? FindByEmail()
    {
        string email = Input.Text("Email співробітника: ");
        Employee? employee = employees.Find(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        if (employee == null)
            Console.WriteLine("Не знайдено");
        return employee;
    }

    static void Add()
    {
        Employee employee = Read();
        if (employees.Exists(e => e.Email.Equals(employee.Email, StringComparison.OrdinalIgnoreCase)))
            Console.WriteLine("Такий email вже є");
        else
            employees.Add(employee);
    }

    static void Remove()
    {
        Employee? employee = FindByEmail();
        if (employee != null)
            employees.Remove(employee);
    }

    static void Edit()
    {
        Employee? employee = FindByEmail();
        if (employee == null)
            return;

        Employee data = Read();
        if (employees.Exists(e => e != employee && e.Email.Equals(data.Email, StringComparison.OrdinalIgnoreCase)))
            Console.WriteLine("Такий email вже є");
        else
            employees[employees.IndexOf(employee)] = data;
    }

    static void Search()
    {
        Console.WriteLine("1 - ПІБ, 2 - Посада, 3 - Email, 4 - Мінімальна зарплата");
        string choice = Input.Text("Вибір: ");

        if (choice == "4")
        {
            decimal min = Input.Number("Зарплата від: ");
            Show(employees.FindAll(e => e.Salary >= min));
            return;
        }

        string text = Input.Text("Що шукати: ");
        if (choice == "1")
            Show(employees.FindAll(e => e.Name.Contains(text, StringComparison.OrdinalIgnoreCase)));
        else if (choice == "2")
            Show(employees.FindAll(e => e.Position.Contains(text, StringComparison.OrdinalIgnoreCase)));
        else if (choice == "3")
            Show(employees.FindAll(e => e.Email.Contains(text, StringComparison.OrdinalIgnoreCase)));
    }

    static void Sort()
    {
        Console.WriteLine("1 - ПІБ, 2 - Посада, 3 - Зарплата");
        string choice = Input.Text("Вибір: ");

        if (choice == "1")
            employees.Sort((a, b) => a.Name.CompareTo(b.Name));
        else if (choice == "2")
            employees.Sort((a, b) => a.Position.CompareTo(b.Position));
        else if (choice == "3")
            employees.Sort((a, b) => a.Salary.CompareTo(b.Salary));

        Show(employees);
    }
}
