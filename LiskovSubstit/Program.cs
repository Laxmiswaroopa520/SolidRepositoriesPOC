using LiskovSubstitutionPrinciple;

class Program
{
    static void Main()
    {
        List<Account> accounts = new List<Account>
        {
            new SavingsAccount(),
            new FixedDepositAccount()
        };

        Console.WriteLine("--- Account Info ---");
        foreach (var acc in accounts)               // Display accounts for both the classes
        {
            acc.DisplayAccountType();
        }

        Console.WriteLine("\n--- Withdraw from Withdrawable Accounts ---");
        List<IWithdrawable> withdrawableAccounts = new List<IWithdrawable>
        {
            new SavingsAccount()
                                      // new FixedDepositAccount() : not allowed .because we cannot withdraw fixed deposit account 
        };

        foreach (var acc in withdrawableAccounts)
        {
            acc.Withdraw(5000);
        }
    }
}
