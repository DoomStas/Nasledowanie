using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nasledowanie
{
    public class SeniorCashier : Cashier
    {
        public int SupervisedCashiers { get; set; }
        public string OpenShift()
        {
            return $"{Name} is opening the shift and supervising {SupervisedCashiers} cashiers.";
        }

        public string Work()
        {
            return $"{Name} is working as a senior cashier at register {CashRegisterNumber}, supervising {SupervisedCashiers} cashiers.";
        }
    }
}
