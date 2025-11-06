using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mp2
{
    public class Invoice
    {
        PayementMethod payementMethod;
        Purchase purchase;





        public enum PayementMethod
        {
            Cash,
            Card,
            Blik
        }
    }
}
