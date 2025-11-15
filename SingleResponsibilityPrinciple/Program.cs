namespace SingleResponsibilityPrinciple
{
    using System;
    class Program
    {
        static void Main()
        {
            var calculator = new OrderCalculator();
            var repository = new OrderRepository();
            var emailService = new EmailService();

            var processor = new OrderProcessor(calculator, repository, emailService);       // This is called Dependency Injection (DI) —
                                                                                                // you inject(pass in) the class’s dependencies instead of letting the class create them itself.
            processor.ProcessOrder("swaroopa@gmail.com", 5000);
        }
    }
}