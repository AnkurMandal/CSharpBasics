namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            BankAccount account=new BankAccount();
            account.Deposit(500);
            account.Withdraw(900);

            Console.WriteLine(account.Balance);

            //account.Balance = 1000;

        }
    }
}
