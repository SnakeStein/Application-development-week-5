class Program
{
    static void Main()
    {
        BankAccount acc = new BankAccount("ACC123", 500);
        Console.WriteLine("Account Number: " + acc.AccountNumber);

        acc.Deposit(200);
        acc.Withdraw(100);

        Console.WriteLine("Remaining Balance: " + acc.Balance);
    }
}
