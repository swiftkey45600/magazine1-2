using System;

namespace ECommerce.Patterns.Behavioral
{
    public class OrderMediator : IMediator
    {
        public void Notify(object sender, string message)
        {
            Console.WriteLine($"Mediator: Received message '{message}' from {sender.GetType().Name}");
            if (message == "Inventory OK")
            {
                Console.WriteLine("Mediator: Notifying PaymentModule to process payment...");
            }
            else if (message == "Payment OK")
            {
                Console.WriteLine("Mediator: Notifying ShippingModule to schedule delivery...");
            }
            else if (message == "Shipping OK")
            {
                Console.WriteLine("Mediator: Notifying NotificationModule to send confirmation...");
            }
        }
    }
}
