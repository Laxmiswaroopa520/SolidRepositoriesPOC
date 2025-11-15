///<summary>
///Handle saving separately
///</summary>
namespace SingleResponsibilityPrinciple
{

    using System;
                                            //2
    public class OrderRepository
    {
        public void SaveOrder(double totalAmount)
        {
            Console.WriteLine($"Order worth ₹{totalAmount} saved to database.");
        }
    }

}
