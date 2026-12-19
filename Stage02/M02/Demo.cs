namespace M02;

public static class Demo
{
    public static void Run()
    {
        var s1 = new Student { Name = "Vitalik" };
        var s2 = new Student { Name = "Kolya" };

        try
        {
            var list = (List<int>)s1.Grades;
            list.Add(-999);
        }
        catch (InvalidCastException ex)
        {
            Console.WriteLine($"Прямой каст к List<int> заблокирован: {ex.Message}");
        }


        TryAddGrade(s1, 10);
        TryAddGrade(s1, 6);
        TryAddGrade(s1, 0);
        TryAddGrade(s2, 1);
        TryAddGrade(s2, 11);

        s1.ShowGrades();
        s2.ShowGrades();

        Console.WriteLine($"Средняя оценка {s1.Name}: {s1.Average()}");
        Console.WriteLine($"Средняя оценка {s2.Name}: {s2.Average()}");
    }
    static void TryAddGrade(Student student, int grade)
    {
        try
        {
            student.AddGrade(grade);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}


class Student
{
    public string? Name { get; init; }
    private readonly List<int> _grades = [];
    public IReadOnlyList<int> Grades => _grades.AsReadOnly();
    public void ShowGrades()
    {
        Console.Write($"Оценки {Name}: ");
        foreach (int g in _grades)
        {
            Console.Write($"{g} ");
        }
        Console.WriteLine();
    }
    public void AddGrade(int grade)
    {
        if (grade < 1 || grade > 10)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оценка должна быть от 1 до 10");
        _grades.Add(grade);
    }
    public double Average()
    {
        if (_grades.Count == 0)
        {
            return 0;
        }

        double sum = 0;
        foreach (int grade in _grades)
        {
            sum += grade;
        }

        return sum / _grades.Count;
    }
}

class Person
{
    public string Name { get; private set; }
    public int Age { get; private set; }
    public Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя пустое или состоит из пробелов", nameof(name));
        if (!(age >= 0 && age <= 150))
            throw new ArgumentOutOfRangeException(nameof(age), "Такой возраст не существует");
        Name = name;
        Age = age;
    }
}

class BankAccount
{
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть больше нуля");
        Balance += amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма должна быть больше нуля");
        if (amount > Balance)
            throw new InvalidOperationException("Недостаточно средств");
        Balance -= amount;
    }
}