using System;

namespace OpenClosedPrinciple
{
    /// <summary>
    /// DiscountService just depends on the interface...by using DiscountService, we  centralize all business logic related to discounts.  
    /// Later if you want to add log discount activity like functions also we can easily edit this class
    /// </summary>

    public class DiscountService
        {
            public double ApplyDiscount(IDiscount discount, double amount) 
            {
                return discount.Calculate(amount);
            }
        }

    
}
