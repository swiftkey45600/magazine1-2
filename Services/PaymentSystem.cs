using System;

namespace ECommerce.Services
{
    public class PaymentSystem
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($" - Processing payment of ${amount}...");
        }
    }
}
