using System;

class BankAccount
{
    private decimal _balance;
    private string _accountNumber;
    private string _ownerName;
    
    public BankAccount(string accountNumber, string ownerName)
    {
        _accountNumber = accountNumber;
        _ownerName = ownerName;
        _balance = 0;
    }
    
    public string AccountNumber => _accountNumber;
    public string OwnerName => _ownerName;
    
    public decimal Balance
    {
        get { return _balance; }
        private set { _balance = value; }
    }
    
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма пополнения должна быть больше 0");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сумма снятия должна быть больше 0");

        if (amount > Balance)
            throw new InvalidOperationException("Недостаточно средств на счёте");

        Balance -= amount;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"Номер счета: {AccountNumber}");
        Console.WriteLine($"Владелец: {OwnerName}");
        Console.WriteLine($"Баланс: {Balance}");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            BankAccount account = new BankAccount("12345", "Иван");

            account.Deposit(-100);
            account.Withdraw(500);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}


