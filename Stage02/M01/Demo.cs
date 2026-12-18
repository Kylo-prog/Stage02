namespace M01;

static public class Demo
{
    public static void Run()
    {
        var a = new Dog("Рекс", 3);
        Console.WriteLine(a);
        a.Birthday();
        a.Birthday();
        a.Birthday();
        Console.WriteLine(a);
        //Console.WriteLine(a._name);
    }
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