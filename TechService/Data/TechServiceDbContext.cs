using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechService.Models;

namespace TechService.Data
{
    public class TechServiceDbContext : DbContext
    {
        public TechServiceDbContext()
        {
            
        }

        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options) : base(options)
        {

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<RepairOrder> RepairOrders { get; set; }
        public DbSet<RepairTask> RepairTasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured == false)
            {
                var config = new ConfigurationBuilder()
                .SetBasePath(Environment.CurrentDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

                var connectionString = config.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Customer>().HasMany(c => c.Devices).WithOne(d => d.Customer);

                modelBuilder.Entity<Device>().HasMany(d => d.RepairOrders).WithOne(r => r.Device);

                modelBuilder.Entity<RepairOrder>().HasMany(r => r.RepairTasks).WithOne(r => r.RepairOrder);

            base.OnModelCreating(modelBuilder);
            }
    }
}
