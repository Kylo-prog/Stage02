namespace M01;

public static class Demo
{
    public static void Run()
    {
        var k = new Student { Name = "Kiryl", Grades = { 7, 8, 9, 0 } };
        k.ShowGrades();
        k.AddGrade(10);
        k.AddGrade(10);
        k.ShowGrades();
        Console.WriteLine(k.Average());
    }
}

class Student
{
    public string Name{ get; set; }
    public List<int> Grades { get; } = [];
    public void ShowGrades()
    {
        foreach(int g in Grades)
        {
            Console.WriteLine($"{g} ");
        }
    }
    public void AddGrade(int grade)
    {
        Grades.Add(grade);
    }
    public double Average()
    {
        if(Grades.Count == 0)
        {
            return 0;
        }

        double sum = 0;
        foreach (int grade in Grades)
        {
            sum += grade;
        }

        return sum/Grades.Count;
    }
}

class Book
{
    public string Title {  get; }
    public string Author { get; }
    public int Pages { get; }
    public Book(string title, string author, int pages) { Title = title; Author = author; Pages = pages; }
    public Book(string title, string author) : this(title, author, 0) { }
    public void Describe() => Console.WriteLine($"{Title}, автор: {Author}, страниц: {Pages}");
    public override string ToString() => $"{Title}, автор: {Author}, страниц: {Pages}";
}

class Point
{
    public double X {  get; set; }
    public double Y { get; set; }
    public Point(double x, double y) {  X = x; Y = y; }
    public double DistanceTo(Point other)
    {
        ArgumentNullException.ThrowIfNull(other);
        double dx = other.X - X;
        double dy = other.Y - Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
    public override string ToString() => $"Координаты точки: ({X},{Y})";
}

class Rectangle
{
    public double Height {  get; private set; }
    public double Width { get; private set; }
    public Rectangle(double height, double width)
    {
        Height = height;
        Width = width;
    }
    public double Area() => Height * Width;
    public double Perimetr() => 2 * (Height + Width);
    public override string ToString() => $"Прямгоугольник\nВысота: {Height}\nШирина: {Width}\nПлощадь: {Area()}\nПериметер: {Perimetr()}";
}

class Dog
{
    private string _name { get; set; }
    public int Age { get; set; }
    public Dog(string name, int age) {  _name = name; Age = age; }
    public void Bark() => Console.WriteLine($"{_name}: Гав!");
    public void Birthday() => Age++;
    public override string ToString() => $"Собака {_name}, {Age} лет";
}

class Counter
{
    public int Value {  get; private set; }
    public void Increment() => Value++;
    public void Reset() => Value = 0;
    public override string ToString() => $"{Value}";
}