using ECommerce.Models;

namespace ECommerce.Patterns.Behavioral
{
    public interface IOrderVisitor
    {
        void Visit(Order order);
    }
}
