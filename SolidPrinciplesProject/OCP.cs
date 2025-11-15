using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesProject
{
    // 2️. OCP — Open/Closed Principle
    // New loan types (HomeLoan, CarLoan, etc.) can be added (extended) without modifying existing logic

    public interface ILoanInterestCalculator
    {
        double CalculateInterest(LoanApplication app);
    }

    public class HomeLoanInterestCalculator : ILoanInterestCalculator
    {
        public double CalculateInterest(LoanApplication app)
        {
            return app.Amount * 0.08 * app.DurationInYears;
        }
    }

    public class CarLoanInterestCalculator : ILoanInterestCalculator
    {
        public double CalculateInterest(LoanApplication app)
        {
            return app.Amount * 0.09 * app.DurationInYears;
        }
    }

    public class EducationLoanInterestCalculator : ILoanInterestCalculator
    {
        public double CalculateInterest(LoanApplication app)
        {
            return app.Amount * 0.06 * app.DurationInYears;
        }
    }

}
