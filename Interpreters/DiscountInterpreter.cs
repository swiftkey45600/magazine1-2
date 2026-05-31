using System;

namespace ECommerce.Interpreters
{
    public class DiscountInterpreter
    {
        public decimal Interpret(string discountCode, decimal orderAmount)
        {
            string[] parts = discountCode.Split(' ');
            if (parts.Length >= 2 && string.Equals(parts[0], "DISCOUNT", StringComparison.OrdinalIgnoreCase))
            {
                string percentPart = parts[1].Replace("%", "");
                if (decimal.TryParse(percentPart, out decimal percent))
                {
                    return orderAmount * percent / 100;
                }
            }
            return 0;
        }
    }
}
