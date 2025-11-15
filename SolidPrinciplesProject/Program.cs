using System;
using System.ComponentModel.DataAnnotations;

///<summary>
///Problem Statement:

///When a customer applies for a loan, the system should:
//Validate the application
///Calculate the interest
///Approve or reject the loan
///Notify the customer via Email or SMS
/// </summary>

namespace SolidPrinciplesProject {
    
   
   
    class Program
    {
        static void Main()
        {
            var app = new LoanApplication
            {
                CustomerName = "Swaroopa",
                Contact = "swaroopa@gmail.com",
                Amount = 500000,
                DurationInYears = 5,
                LoanType = "HomeLoan"
            };

            var validator = new LoanValidator();
            ILoanInterestCalculator calculator = new HomeLoanInterestCalculator(); // can switch to CarLoanInterestCalculator easily
            INotificationService notification = new EmailNotification();

            var service = new LoanService(validator, calculator, notification);
            service.ProcessLoan(app);
        }
    }
}
