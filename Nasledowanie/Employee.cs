using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nasledowanie
{
    public class Employee
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public string Work()
        {
            return $"{Name} is working.";
        }

        public string GetInfo()
        {
            return $"Name: {Name}, Age: {Age}, Salary: {Salary}";
        }
    }
}
