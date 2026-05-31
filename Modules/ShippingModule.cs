using System;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Modules
{
    public class ShippingModule
    {
        private readonly IMediator _mediator;

        public ShippingModule(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void ScheduleShipping()
        {
            Console.WriteLine("ShippingModule: Shipping scheduled.");
            _mediator.Notify(this, "Shipping OK");
        }
    }
}
