using System;


namespace SolidPrinciplesProject
{
   
    // 5️⃣ DIP — Dependency Inversion Principle:: High-level LoanService depends on abstractions, not implementations

    public class LoanService : ILoanProcessor
    {
        private readonly LoanValidator _validator;
        private readonly ILoanInterestCalculator _interestCalculator;
        private readonly INotificationService _notificationService;

        public LoanService(LoanValidator validator,ILoanInterestCalculator interestCalculator,INotificationService notificationService)
        {
            _validator = validator;
            _interestCalculator = interestCalculator;
            _notificationService = notificationService;
        }

        public void ProcessLoan(LoanApplication app)
        {
            if (!_validator.Validate(app))
            {
                Console.WriteLine(" Invalid loan application!");
                return;
            }

            double interest = _interestCalculator.CalculateInterest(app);
            Console.WriteLine($" Interest for {app.LoanType}: {interest}");

            _notificationService.Notify(app.Contact, $"Your {app.LoanType} loan is approved with interest {interest}");
        }
    }

}
