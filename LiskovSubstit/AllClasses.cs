namespace LiskovSubstitutionPrinciple
{
    using System;

    public class SavingsAccount : Account, IWithdrawable
    {
        public override void DisplayAccountType()
        {
            Console.WriteLine("Savings Account");
        }

        public void Withdraw(decimal amount)
        {
            Console.WriteLine($"Withdrew {amount} from savings account.");
        }
    }

    public class FixedDepositAccount : Account
    {
       public override void DisplayAccountType()
        {
            Console.WriteLine("Fixed Deposit Account (Withdrawal not allowed before maturity)");
        }

          public void CloseAccountAfterMaturity()
        {
            Console.WriteLine("Account closed after maturity. Amount transferred to savings.");
        }
    }

}
