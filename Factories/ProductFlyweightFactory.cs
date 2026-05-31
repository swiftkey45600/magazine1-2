using System.Collections.Generic;
using ECommerce.Patterns.Structural;

namespace ECommerce.Factories
{
    public static class ProductFlyweightFactory
    {
        private static readonly Dictionary<string, ProductFlyweight> _flyweights = new();
        private static int _requestCount = 0;

        public static ProductFlyweight GetFlyweight(string brand, string description, string image)
        {
            _requestCount++;
            string key = $"{brand}_{description}_{image}";

            if (!_flyweights.TryGetValue(key, out var flyweight))
            {
                flyweight = new ProductFlyweight(brand, description, image);
                _flyweights[key] = flyweight;
            }

            return flyweight;
        }

        public static int GetFlyweightCount()
        {
            return _flyweights.Count;
        }

        public static int GetRequestCount()
        {
            return _requestCount;
        }
    }
}
