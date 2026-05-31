using System;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Modules
{
    public class PaymentModule
    {
        private readonly IMediator _mediator;

        public PaymentModule(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void ProcessPayment()
        {
            Console.WriteLine("PaymentModule: Payment processed.");
            _mediator.Notify(this, "Payment OK");
        }
    }
}
