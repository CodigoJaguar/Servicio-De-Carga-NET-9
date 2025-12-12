using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Interfaces;

namespace TestProject.Clases
{
    public class Order : IOrderRepository
    {
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }


    }
}
