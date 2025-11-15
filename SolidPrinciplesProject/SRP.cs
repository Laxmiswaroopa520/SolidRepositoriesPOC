using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesProject
{

    // 1. Single Responsibility Principle::Each class handles one responsibility only

    public class LoanApplication
    {
        public string CustomerName { get; set; }
        public string Contact { get; set; }
        public double Amount { get; set; }
        public int DurationInYears { get; set; }
        public string LoanType { get; set; }
    }

    public class LoanValidator
    {
        public bool Validate(LoanApplication app)
        {
            if (app.Amount <= 0 || app.DurationInYears <= 0)
                return false;

            Console.WriteLine(" Loan details validated.");
            return true;
        }
    }
}
