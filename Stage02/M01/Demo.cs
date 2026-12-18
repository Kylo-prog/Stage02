namespace M01;

static public class Demo
{
    public static void Run()
    {
        List<Book> books = new List<Book>();
        var b1 = new Book("Thus Spoke Zarathustra", "Friedrich Nietzsche", 356);
        books.Add(b1);
        var b2 = new Book("aaa", "gff", 54);
        books.Add(b2);
        var b3 = new Book("bbb", "gggg", 118); 
        books.Add(b3);

        foreach (Book b in books)
        {
            b.Describe();
        }

        Book thickest = books[0];
        foreach (Book b in books)
        {
            if (b.Pages > thickest.Pages)
            {
                thickest = b;
            }
        }

        Console.WriteLine("\nСамая толстая книга:");
        thickest.Describe();
    }
}

class Book
{
    private string _title {  get; set; }
    private string _author { get; set; }
    public int Pages { get; private set; }
    public Book(string title, string author, int pages) { _title = title; _author = author; Pages = pages; }
    public void Describe() => Console.WriteLine($"{_title}, автор: {_author}, страниц: {Pages}");
    public override string ToString() => $"{_title}, автор: {_author}, страниц: {Pages}";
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