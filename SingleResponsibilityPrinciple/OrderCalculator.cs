///<summary>
///Handle calculation separately
///
///  Problem Statement:

//In an e-commerce application, you need to:
//Take customer orders
//Calculate the total amount
//Save order details to the database
//Send an order confirmation email to the customer
///</summary>

namespace SingleResponsibilityPrinciple
{
    using System;
                                                            // 1
    public class OrderCalculator
    {
        public double CalculateTotal(double orderAmount)
        {
            return orderAmount + (orderAmount * 0.1); // 10% tax
        }
    }
}