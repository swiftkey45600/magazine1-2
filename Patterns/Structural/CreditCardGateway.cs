using System;

namespace ECommerce.Patterns.Structural
{
    public class CreditCardGateway : IPaymentGateway
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"CreditCardGateway: Processing credit card payment of ${amount}");
        }
    }
}
