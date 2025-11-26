namespace Nasledowanie
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cashier cashier = new Cashier
            {
                Name = "Alice",
                Age = 28,
                Salary = 3200,
                CashRegisterNumber = 5
            };
            SeniorCashier seniorCashier = new SeniorCashier
            {
                Name = "Bob",
                Age = 35,
                Salary = 4500,
                CashRegisterNumber = 2,
                SupervisedCashiers = 3
            };
            Storekeeper storekeeper = new Storekeeper
            {
                Name = "Charlie",
                Age = 30,
                Salary = 3000,
                WarehouseZone = "A1"
            };
            Console.WriteLine(cashier.GetInfo());
            Console.WriteLine(cashier.Work());
            Console.WriteLine(cashier.ScanProduct());
            Console.WriteLine(cashier.TakePayment());
            Console.WriteLine();

            Console.WriteLine(seniorCashier.GetInfo());
            Console.WriteLine(seniorCashier.Work());
            Console.WriteLine(seniorCashier.OpenShift());
            Console.WriteLine();

            Console.WriteLine(storekeeper.GetInfo());
            Console.WriteLine(storekeeper.Work());
            Console.WriteLine(storekeeper.AddToWarehouse("Item001"));
            Console.WriteLine(storekeeper.RemoveFromWarehouse("Item002"));
            Console.WriteLine();

        }
    }
}
