using System;

namespace SolidPrinciplesProject
{
    // 3️. LSP — Liskov Substitution Principle :: Any notification service can be substituted safely

    public interface INotificationService
    {
        void Notify(string to, string message);
    }

    public class EmailNotification : INotificationService
    {
        public void Notify(string to, string message)
        {
            Console.WriteLine($" Email to {to}: {message}");
        }
    }

    public class SmsNotification : INotificationService
    {
        public void Notify(string to, string message)
        {
            Console.WriteLine($" SMS to {to}: {message}");
        }
    }

}
