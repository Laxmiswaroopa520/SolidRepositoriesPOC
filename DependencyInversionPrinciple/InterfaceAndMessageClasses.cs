using System;
///<summary>
///E-Commerce Order Notification System
///Let’s say you work at an e-commerce company (like Amazon or Flipkart).
///When a customer places an order, your system needs to notify them — either by Email, SMS, or Push Notification.
/// </summary>

namespace DependencyInversionPrinciple
{
   /// <summary>
   /// Definining a common interface for all kinds of notification systems:
   /// </summary>

public interface INotificationService
    {
        void Send(string to, string message);
    }


    /// <summary>
    /// Implementing Different low level modules
    /// </summary>
    public class EmailNotification : INotificationService
    {
        public void Send(string to, string message)
        {
            Console.WriteLine($" Email sent to {to}: {message}");
        }
    }

    public class SmsNotification : INotificationService
    {
        public void Send(string to, string message)
        {
            Console.WriteLine($" SMS sent to {to}: {message}");
        }
    }

    public class WhatsAppNotification : INotificationService
    {
        public void Send(string to, string message)
        {
            Console.WriteLine($" WhatsApp message sent to {to}: {message}");
        }
    }


}
