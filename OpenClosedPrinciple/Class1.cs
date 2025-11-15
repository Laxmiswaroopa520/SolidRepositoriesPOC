///<summary>
///An e-commerce company offers different types of discounts —
///for example:Regular discount(10 %)
///Festival discount(20 %)
///Loyalty discount(based on customer points)
///</summary>

namespace OpenClosedPrinciple
{
    using System;

    public interface IDiscount
    {
        double Calculate(double amount);
    }

    public class RegularDiscount : IDiscount
    {
        public double Calculate(double amount) => amount * 0.10;
    }

    public class FestivalDiscount : IDiscount
    {
        public double Calculate(double amount) => amount * 0.20;
    }

    public class LoyaltyDiscount : IDiscount
    {
        public double Calculate(double amount) => amount * 0.30;
    }

    // Newyear discount added(No need to change the existing code)
    public class NewYearDiscount : IDiscount
    {
        public double Calculate(double amount) => amount * 0.25;
    }

}
