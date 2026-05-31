using System;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Modules
{
    public class InventoryModule
    {
        private readonly IMediator _mediator;

        public InventoryModule(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void CheckInventory()
        {
            Console.WriteLine("InventoryModule: Inventory check completed.");
            _mediator.Notify(this, "Inventory OK");
        }
    }
}
