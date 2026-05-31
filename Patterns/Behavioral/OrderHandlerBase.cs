using ECommerce.Models;

namespace ECommerce.Patterns.Behavioral
{
    public abstract class OrderHandlerBase : IOrderHandler
    {
        private IOrderHandler? _nextHandler;

        public IOrderHandler SetNext(IOrderHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual void Handle(Order order)
        {
            _nextHandler?.Handle(order);
        }
    }
}
