using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Clases;

namespace TestProject.Interfaces
{
    public interface IOrderRepository
    {
        void SaveAsync(Order order);
    }
}