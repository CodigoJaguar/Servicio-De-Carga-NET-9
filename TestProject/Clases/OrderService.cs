using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Interfaces;

namespace TestProject.Clases
{
    public class OrderService
    {
        private IOrderRepository object1;
        private IEmailService object2;


        public OrderService(IOrderRepository object1, IEmailService object2)
        {
            this.object1 = object1;
            this.object2 = object2;
        }
    }
}
