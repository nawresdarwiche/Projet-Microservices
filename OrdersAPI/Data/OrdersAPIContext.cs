using MassTransit.Transports;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrdersAPI.Data
{
    public class OrdersAPIContext : DbContext
    {
        public OrdersAPIContext (DbContextOptions<OrdersAPIContext> options)
            : base(options)
        {
        }

        public DbSet<OrdersAPI.entities.Orders> Orders { get; set; } = default!;
        // Table Orders si elle existe
       

        // 👉 La table Products que RabbitMQ remplira automatiquement
        public DbSet<Product> Products { get; set; }
    }
}
