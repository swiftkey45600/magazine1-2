using System.Collections.Generic;
using System.Linq;
using ECommerce.Patterns.Behavioral;

namespace ECommerce.Models
{
    public class Order
    {
        private readonly List<Product> _products = new();
        public decimal TotalAmount { get; set; }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public decimal GetTotalAmount()
        {
            return _products.Sum(p => p.Price);
        }

        public IEnumerable<Product> Products => _products;

        public void Accept(IOrderVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
