class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Group { get; set; } = "";
}

class CourseProgress
{
    public string Course { get; set; } = "";
    public decimal Score { get; set; }
    public List<string> CompletedTopics { get; set; } = new List<string>();
    public string CurrentTopic { get; set; } = "";

    public string Status => CurrentTopic == "" ? "Завершено" : "В процесі";
}

static class Task2
{
    static Dictionary<Student, List<CourseProgress>> students = new Dictionary<Student, List<CourseProgress>>
    {
        {
            new Student { Id = 1, Name = "Коваль Олег", Group = "П-11" },
            new List<CourseProgress> { new CourseProgress { Course = "C#", Score = 85, CurrentTopic = "Колекції" } }
        },
        {
            new Student { Id = 2, Name = "Бойко Анна", Group = "П-12" },
            new List<CourseProgress> { new CourseProgress { Course = "C#", Score = 95 } }
        }
    };

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Показати всіх");
            Console.WriteLine("2 - Додати або оновити студента");
            Console.WriteLine("3 - Додати курс або оновити прогрес");
            Console.WriteLine("4 - Пошук і фільтрація");
            Console.WriteLine("5 - Сортування за успішністю");
            Console.WriteLine("0 - Назад");

            switch (Input.Text("Вибір: "))
            {
                case "1": Show(students.Keys); break;
                case "2": SaveStudent(); break;
                case "3": SaveCourse(); break;
                case "4": Filter(); break;
                case "5": Show(students.Keys.OrderByDescending(Average)); break;
                case "0": return;
            }
        }
    }

    static decimal Average(Student student)
    {
        List<CourseProgress> courses = students[student];
        return courses.Count == 0 ? 0 : courses.Average(c => c.Score);
    }

    static void Show(IEnumerable<Student> list)
    {
        if (!list.Any())
            Console.WriteLine("Нікого не знайдено");

        foreach (Student s in list)
        {
            Console.WriteLine($"\n{s.Id} | {s.Name} | {s.Group} | Середній бал: {Average(s):F1}");
            foreach (CourseProgress c in students[s])
            {
                Console.WriteLine($"  {c.Course}: {c.Score}, {c.Status}");
                Console.WriteLine($"  Завершені теми: {string.Join(", ", c.CompletedTopics)}");
                Console.WriteLine($"  Поточна тема: {c.CurrentTopic}");
            }
        }
    }

    static Student? Find(int id)
    {
        return students.Keys.FirstOrDefault(s => s.Id == id);
    }

    static void SaveStudent()
    {
        int id = (int)Input.Number("ID: ");
        Student? student = Find(id);

        if (student == null)
        {
            student = new Student { Id = id };
            students.Add(student, new List<CourseProgress>());
        }

        student.Name = Input.Text("ПІБ: ");
        student.Group = Input.Text("Група: ");
    }

    static void SaveCourse()
    {
        Student? student = Find((int)Input.Number("ID студента: "));
        if (student == null)
        {
            Console.WriteLine("Не знайдено");
            return;
        }

        string name = Input.Text("Назва курсу: ");
        CourseProgress? course = students[student].Find(c => c.Course.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (course == null)
        {
            course = new CourseProgress { Course = name };
            students[student].Add(course);
        }

        course.Score = Input.Number("Поточний бал: ");
        string topic = Input.Text("Нова завершена тема (Enter - пропустити): ");
        if (topic != "" && !course.CompletedTopics.Contains(topic))
            course.CompletedTopics.Add(topic);
        course.CurrentTopic = Input.Text("Поточна тема (Enter - курс завершено): ");
    }

    static void Filter()
    {
        Console.WriteLine("1 - ПІБ, 2 - Група, 3 - Статус курсу, 4 - Мінімальний бал");
        string choice = Input.Text("Вибір: ");

        if (choice == "1")
        {
            string name = Input.Text("ПІБ: ");
            Show(students.Keys.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
        }
        else if (choice == "2")
        {
            string group = Input.Text("Група: ");
            Show(students.Keys.Where(s => s.Group.Equals(group, StringComparison.OrdinalIgnoreCase)));
        }
        else if (choice == "3")
        {
            string status = Input.Text("1 - В процесі, 2 - Завершено: ") == "2" ? "Завершено" : "В процесі";
            Show(students.Keys.Where(s => students[s].Any(c => c.Status == status)));
        }
        else if (choice == "4")
        {
            decimal min = Input.Number("Бал від: ");
            Show(students.Keys.Where(s => students[s].Any(c => c.Score >= min)));
        }
    }
}
