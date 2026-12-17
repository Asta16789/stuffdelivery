using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using интерфейс.Models;

namespace интерфейс.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        protected override void OnConfiguring(
        DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source= C:\\Users\\user\\source\\repos\\интерфейс\\DeliverySimulator.db"); //захардкожено в будущем исправить
        }
    }
}
