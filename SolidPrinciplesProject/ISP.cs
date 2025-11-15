using System;


namespace SolidPrinciplesProject
{
    
    // 4️⃣ ISP — Interface Segregation Principle:: Split large interfaces into specific ones
    public interface ILoanProcessor
    {
        void ProcessLoan(LoanApplication app);
    }

    public interface ILoanRepaymentProcessor
    {
        void ProcessRepayment(string customer, double amount);
    }
}
