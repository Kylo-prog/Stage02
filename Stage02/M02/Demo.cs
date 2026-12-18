namespace M02;

public static class Demo
{
    public static void Run()
    {
        var acc = new BankAccount();
        acc.Deposit(100);
        Console.WriteLine(acc.Balance);
        try
        {
            acc.Withdraw(-101);
        }
        catch(ArgumentException ex)
        {
            Console.WriteLine($"Некорректная сумма: {ex.Message}");
        }
        catch(InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка операции: {ex.Message}");
        }
        Console.WriteLine(acc.Balance);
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