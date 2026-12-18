namespace M02;

public static class Demo
{
    public static void Run()
    {
        try
        {
            var a = new Person("",0);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            var a = new Person("alex", -99);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            var a = new Person("",-999);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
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