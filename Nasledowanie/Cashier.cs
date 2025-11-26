using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nasledowanie
{
    public class Cashier : Employee
    {
        public int CashRegisterNumber { get; set; }

        public string ScanProduct()
        {
            return $"{Name} is scanning a product at register {CashRegisterNumber}.";
        }

        public string TakePayment()
        {
            return $"{Name} is taking payment at register {CashRegisterNumber}.";
        }

        public string Work()
        {
            return $"{Name} is working as a cashier at register {CashRegisterNumber}.";
        }

    }
}
