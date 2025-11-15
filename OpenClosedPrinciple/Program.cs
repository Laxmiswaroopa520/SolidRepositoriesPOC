using OpenClosedPrinciple;

class Program
{
    static void Main()
    {
        var discountService = new DiscountService();

        double amount = 1000;

        Console.WriteLine("Regular Discount: " + discountService.ApplyDiscount(new RegularDiscount(), amount));
        Console.WriteLine("Festival Discount: " + discountService.ApplyDiscount(new FestivalDiscount(), amount));
        Console.WriteLine("Loyalty Discount: " + discountService.ApplyDiscount(new LoyaltyDiscount(), amount));

        // Add new discount (newyear discount)  without changing the  old classes
        Console.WriteLine("New Year Discount: " + discountService.ApplyDiscount(new NewYearDiscount(), amount));
    }
}
