using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using интерфейс.Models;
using System.IO;

namespace интерфейс.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        protected override void OnConfiguring(
        DbContextOptionsBuilder options) //appdomain...
        {
            options.UseSqlite($"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DeliverySimulator.db")}"); //захардкожено в будущем исправить
        }
    }
}
