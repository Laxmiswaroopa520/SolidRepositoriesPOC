using System;

namespace WithoutDependencyInversion
{
  
    public class EmailNotification
    {
        public void SendEmail(string to, string message)
        {
            Console.WriteLine($"Email sent to {to}: {message}");
        }
    }

    public class SmsNotification
    {
        public void SendSms(string to, string message)
        {
            Console.WriteLine($"SMS sent to {to}: {message}");
        }
    }

    public class WhatsAppNotification
    {
        public void SendWhatsApp(string to, string message)
        {
            Console.WriteLine($"WhatsApp message sent to {to}: {message}");
        }
    }



    // High-level class (Business Logic)
    public class OrderService
    {
                                                             //Directly depending on a low-level module   (Main Problem Arises here)
        private EmailNotification _emailNotification;
        private SmsNotification _smsNotification;
        private WhatsAppNotification _whatsAppNotification;

        public OrderService()
        {
            // Instantiating low-level modules directly.     No Dependency Injection with Constructor Intitialization
            _emailNotification = new EmailNotification();
            _smsNotification = new SmsNotification();
            _whatsAppNotification = new WhatsAppNotification();
        }

        public void PlaceOrder(string customerContact)
        {
            Console.WriteLine("Order placed successfully!");

                                     //  Hardcoded logic — high-level module controls low-level logic
            _emailNotification.SendEmail(customerContact, "Your order has been placed!");
            _smsNotification.SendSms(customerContact, "Your order has been placed!");
            _whatsAppNotification.SendWhatsApp(customerContact, "Your order has been placed!");
        }
    }

    class Program
    {
        static void Main()
        {
            OrderService orderService = new OrderService();
            orderService.PlaceOrder("+91-9876543210");
        }
    }
}


// Probelms in real time
/*
 * Tomorrow your company wants to send SMS or WhatsApp notifications :: you have to edit OrderService (violating OCP).(only extension ,no Modification)

If you want to unit test OrderService, you’ll be forced to send real emails.  (Main problem in Testing Scenarions)

If the email system fails, your order service might crash — it’s too dependent on one service.
*/