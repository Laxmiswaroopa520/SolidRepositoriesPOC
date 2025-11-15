using System;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
///<summary>
///Online Banking System
//Imagine we are building an Online Banking Application used by millions of customers.
//We have different types of users:
//Regular Customer(checks balance, transfers money)
//Bank Staff(approves loans, manages accounts)
//Admin(creates users, audits activity.
//Each user type has different permissions.
/// </summary>


namespace InterfaceSegregationPrinciple
{
    public interface ICustomerOperations
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        double CheckBalance();
        void Transfer(double amount, string toAccount);
    }

    public interface ILoanApprover
    {
        void ApproveLoan(int loanId);
    }

    public interface IAdminOperations
    {
        void GenerateAuditReport();
        void CreateUser(string userName);
    }

}
