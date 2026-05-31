using System;
using ECommerce.Models;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Handlers
{
    public class InventoryCheckHandler : OrderHandlerBase
    {
        public override void Handle(Order order)
        {
            Console.WriteLine("InventoryCheckHandler: Inventory check passed.");
            base.Handle(order);
        }
    }
}
