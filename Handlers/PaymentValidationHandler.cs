using System;
using ECommerce.Models;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Handlers
{
    public class PaymentValidationHandler : OrderHandlerBase
    {
        public override void Handle(Order order)
        {
            Console.WriteLine("PaymentValidationHandler: Payment validated.");
            base.Handle(order);
        }
    }
}
