using System.Collections;
using System.Collections.Generic;
using ECommerce.Models;

namespace ECommerce.Collections
{
    public class ProductCatalog : IEnumerable<Product>
    {
        private readonly List<Product> _products = new();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public IEnumerator<Product> GetEnumerator()
        {
            return _products.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
