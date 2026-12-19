namespace M03;

public static class Demo
{
    public static void Run()
    {
        var dog = new Dog("Бобик", 5);
        Console.WriteLine(dog);

        TryRename(dog, "Мухтар");  // валидно
        TryRename(dog, "   ");     // пробельное имя
        TryRename(null, "Шарик");  // null вместо собаки
        Console.WriteLine(dog);

        Reset(dog);
        Console.WriteLine(dog);    // всё ещё "Мухтар", возраст 5
    }

    private static void TryRename(Dog? d, string newName)
    {
        try
        {
            Rename(d, newName);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    private static void Rename(Dog? d, string newName)
    {
        ArgumentNullException.ThrowIfNull(d);
        d.Rename(newName);
    }

    private static void Reset(Dog d) => d = new Dog("Пустой", 0);
}

class Dog
{
    public string Name { get; private set; }
    public int Age { get; private set; }
    public Dog(string name, int age)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (age is < 0 or > 30)
            throw new ArgumentOutOfRangeException(nameof(age));
        Name = name;
        Age = age;
    }
    public void Rename(string newName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);
        Name = newName;
    }
    public override string ToString() => $"Имя собаки: {Name}\nВозраст: {Age}";
}