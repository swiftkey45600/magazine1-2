using System;
using ECommerce.Models;

namespace ECommerce.Patterns.Behavioral
{
    public class OrderReportVisitor : IOrderVisitor
    {
        private decimal _totalAmount = 0;

        public void Visit(Order order)
        {
            _totalAmount += order.TotalAmount;
        }

        public void PrintReport()
        {
            Console.WriteLine($"Visitor: Total order amount is ${_totalAmount}");
        }
    }
}
