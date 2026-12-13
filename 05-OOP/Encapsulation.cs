using System;
class BankAccount
{
    private decimal balance;
    public void Deposit(decimal amount) { if (amount > 0) balance += amount; }
    public decimal GetBalance() => balance;
}
class EncapsulationExample
{
    static void Main()
    {
        BankAccount account = new BankAccount();
        account.Deposit(1500);
        Console.WriteLine($"Balance: {account.GetBalance()}");
    }
}