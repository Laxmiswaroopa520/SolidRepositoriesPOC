using DependencyInversionPrinciple;

class Program
{
    static void Main()
    {
        //If our Company decides to use only  WhatsApp today
        INotificationService notification = new WhatsAppNotification();

        OrderService orderService = new OrderService(notification);
        orderService.PlaceOrder("+91-9876543210");
    }
}

// Suppose if we want to "We want to send both Email and SMS,"
// you can just create a new class like MultiChannelNotification implementing INotificationService — without touching OrderService.