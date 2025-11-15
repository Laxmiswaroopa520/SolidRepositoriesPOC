using System;

namespace InterfaceSegregationPrinciple
{
    public class Customer : ICustomerOperations
    {
        public void Deposit(double amount)
        {
            Console.WriteLine($"Deposited {amount}");
        }
        public void Withdraw(double amount)
        {
            Console.WriteLine($"Withdrawn {amount}");
        }
        public double CheckBalance()=>1200.50;

        public void Transfer(double amount, string toAccount)
        { 
             Console.WriteLine($"Transferred {amount} to {toAccount}");
        }
    }

    public class LoanOfficer : ILoanApprover
    {
        public void ApproveLoan(int loanId)
        {
            Console.WriteLine($"Loan {loanId} approved successfully!");
        }
    }
    public class Admin : IAdminOperations
    {
        public void GenerateAuditReport()
        {
            Console.WriteLine("Audit report generated successfully.");
        }

        public void CreateUser(string userName)
        {
            Console.WriteLine($"New user '{userName}' created.");
        }
    }


}
