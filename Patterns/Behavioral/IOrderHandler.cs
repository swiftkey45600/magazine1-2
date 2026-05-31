using ECommerce.Models;

namespace ECommerce.Patterns.Behavioral
{
    public interface IOrderHandler
    {
        IOrderHandler SetNext(IOrderHandler handler);
        void Handle(Order order);
    }
}
