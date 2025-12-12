using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestProject.Clases;
using TestProject.Interfaces;

namespace TestProject.Repository
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly DbContext _db;
        public OrderRepository(DbContext context) : base(context)
        {
            _db = context;
        }

        public async void SaveAsync(Order order)
        {
            await _db.Set<Order>().AddAsync(order);
        }


    }
}
