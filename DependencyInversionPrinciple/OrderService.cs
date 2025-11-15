using System;

namespace DependencyInversionPrinciple
{
    public class OrderService           //2. High level Business Logic class . It shouldn't depend on low level classses .It should dpeened on abstraction.
    {
        private readonly INotificationService _notificationService;

        // Constructor injection — we depend on abstraction, not concrete class
        public OrderService(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void PlaceOrder(string customerContact)
        {
            Console.WriteLine("Order placed successfully!");
            _notificationService.Send(customerContact, "Your order has been placed!");
        }
    }

}
