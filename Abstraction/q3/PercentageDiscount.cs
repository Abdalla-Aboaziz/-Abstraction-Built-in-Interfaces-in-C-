using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction.q3
{
    internal class PercentageDiscount : Discount
    {


        public decimal Percentage { get; set; }

        public PercentageDiscount(decimal percentage)
        {
            Name = "PercentageDiscount";
            Percentage = percentage;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }
    }
}
