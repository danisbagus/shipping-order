using Microsoft.EntityFrameworkCore;
using ShippingOrder.Models.Entities;

namespace ShippingOrder.Data
{
    public class ApplicationDBContext : DbContext
    {
        //public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): base(options)
        //{

        //}
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        public DbSet<Port> Ports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Port>().ToTable("Ports").HasData(
                new Port { Id = 1, Name = "Port of Shanghai", City = "Shanghai", Country = "China" },
                new Port { Id = 2, Name = "Port of Singapore", City = "Singapore", Country = "Singapore" },
                new Port { Id = 3, Name = "Port of Rotterdam", City = "Rotterdam", Country = "Netherlands" },
                new Port { Id = 4, Name = "Port of Los Angeles", City = "Los Angeles", Country = "USA" },
                new Port { Id = 5, Name = "Port of Hamburg", City = "Hamburg", Country = "Germany" }
            );
        }
    }
}
