
using InterfaceSegregationPrinciple;

public class Program
{
    public static void Main()
    {
        ICustomerOperations customer = new Customer();
        customer.Deposit(5000);
        customer.Transfer(1000, "ACC12345");
        Console.WriteLine($"Balance: {customer.CheckBalance()}");

        ILoanApprover loanOfficer = new LoanOfficer();
        loanOfficer.ApproveLoan(789);

        IAdminOperations admin = new Admin();
        admin.CreateUser("Swaroopa");
        admin.GenerateAuditReport();
    }
}
