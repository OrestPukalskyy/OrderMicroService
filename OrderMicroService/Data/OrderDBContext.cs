using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrderMicroService;

namespace OrderMicroService.Data
{
    public class OrderDBContext : DbContext
    {
        public OrderDBContext (DbContextOptions<OrderDBContext> options)
            : base(options)
        {
        }

        public DbSet<OrderMicroService.OrderModel> OrderModel { get; set; } = default!;
    }
}
