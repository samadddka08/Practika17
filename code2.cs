using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    public class Order
    {
        public int Id;
        public decimal Total;
    }

    class Program
    {
        static void Main(string[] args)
        {
            var order1 = new Order { Id = 1001, Total = 1500.50m };
            var order2 = order1;
            order2.Total = 2000.00m;
            Console.WriteLine(order1.Total);
        }
    }
}


