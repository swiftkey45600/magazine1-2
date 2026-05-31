using System;

namespace ECommerce.Patterns.Structural
{
    public class PayPalGateway : IPaymentGateway
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"PayPalGateway: Processing PayPal payment of ${amount}");
        }
    }
}
