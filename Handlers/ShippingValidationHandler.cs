using System;
using ECommerce.Models;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Handlers
{
    public class ShippingValidationHandler : OrderHandlerBase
    {
        public override void Handle(Order order)
        {
            Console.WriteLine("ShippingValidationHandler: Shipping available.");
            base.Handle(order);
        }
    }
}
