using Microsoft.EntityFrameworkCore;
using ProAutoApi.Models;

namespace ProAutoApi.Data
{
    public class ProAutoContext : DbContext
    {
        public ProAutoContext(DbContextOptions<ProAutoContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<DetailsOrder> DetailsOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Manufacturer)
                .WithMany(m => m.Products)
                .HasForeignKey(p => p.IdManufacturer)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.IdCategories)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.IdClient)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Staff)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.IdStaff)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetailsOrder>()
                .HasOne(d => d.Order)
                .WithMany(o => o.DetailsOrders)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetailsOrder>()
                .HasOne(d => d.Product)
                .WithMany(p => p.DetailsOrders)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.Restrict);

            // Check constraint for Gender
            modelBuilder.Entity<Client>()
                .HasCheckConstraint("CK_Client_Gender", "Gender IN ('M', 'F')");
        }
    }
}
