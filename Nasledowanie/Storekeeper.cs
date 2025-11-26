using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nasledowanie
{
    public class Storekeeper : Employee
    {
        public string WarehouseZone { get; set; }
        public string AddToWarehouse(string item)
        { 
            return $"{Name} is adding {item} to the warehouse zone {WarehouseZone}.";
        }
        public string RemoveFromWarehouse(string item)
        {
            return $"{Name} is removing {item} from the warehouse zone {WarehouseZone}.";
        }
        public string Work()
        {
            return $"{Name} is working as a storekeeper in warehouse zone {WarehouseZone}.";
        }
    }
}
