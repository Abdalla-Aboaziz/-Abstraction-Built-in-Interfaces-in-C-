using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction.q3
{
    internal class PremiumUser : User
    {
        public override Discount GetDiscount()
        {
           return new FlatDiscount(100);
        }
    }
}
