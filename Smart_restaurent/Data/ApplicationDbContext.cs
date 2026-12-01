using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Models;

namespace Smart_restaurant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<WaiterCall> WaiterCalls => Set<WaiterCall>();

        public DbSet<CounterSession> CounterSessions => Set<CounterSession>();

        public DbSet<Owner> Owners => Set<Owner>();

        public DbSet<Counter> Counters => Set<Counter>();

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Category> Categories => Set<Category>();

        public DbSet<MenuItem> MenuItems => Set<MenuItem>();

        public DbSet<RestaurantOrder> RestaurantOrders
            => Set<RestaurantOrder>();

        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Counter configuration
            modelBuilder.Entity<Counter>()
                .HasIndex(c => c.QrToken)
                .IsUnique();

            modelBuilder.Entity<Counter>()
                .HasIndex(c => c.CounterName)
                .IsUnique();

            modelBuilder.Entity<Counter>()
                .HasOne(c => c.OccupiedByCustomer)
                .WithMany()
                .HasForeignKey(c => c.OccupiedByCustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Counter session history
            modelBuilder.Entity<CounterSession>()
                .Property(s => s.TotalAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<CounterSession>()
                .HasIndex(s => new { s.CounterId, s.EndedAtUtc });

            modelBuilder.Entity<CounterSession>()
                .HasOne(s => s.Counter)
                .WithMany(c => c.Sessions)
                .HasForeignKey(s => s.CounterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CounterSession>()
                .HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category configuration
            modelBuilder.Entity<Category>()
                .HasIndex(c => c.CategoryName)
                .IsUnique();

            // Menu item configuration
            modelBuilder.Entity<MenuItem>()
                .Property(m => m.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MenuItem>()
                .HasOne(m => m.Category)
                .WithMany(c => c.MenuItems)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order configuration
            modelBuilder.Entity<RestaurantOrder>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            modelBuilder.Entity<RestaurantOrder>()
                .Property(o => o.Subtotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RestaurantOrder>()
                .Property(o => o.TaxAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RestaurantOrder>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RestaurantOrder>()
                .HasOne(o => o.Counter)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CounterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RestaurantOrder>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order item configuration
            modelBuilder.Entity<OrderItem>()
                .Property(i => i.UnitPrice)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(i => i.LineTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.RestaurantOrder)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(i => i.RestaurantOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(i => i.MenuItem)
                .WithMany(m => m.OrderItems)
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.SetNull);

            // WAITER CALL CONFIGURATION

            modelBuilder.Entity<WaiterCall>()
                .HasIndex(w => new
                {
                    w.CounterId,
                    w.Status,
                    w.CreatedAtUtc
                });

            modelBuilder.Entity<WaiterCall>()
                .HasOne(w => w.RestaurantOrder)
                .WithMany()
                .HasForeignKey(w => w.RestaurantOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WaiterCall>()
                .HasOne(w => w.Customer)
                .WithMany()
                .HasForeignKey(w => w.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WaiterCall>()
                .HasOne(w => w.Counter)
                .WithMany()
                .HasForeignKey(w => w.CounterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Owner configuration
            modelBuilder.Entity<Owner>()
                .HasIndex(o => o.Username)
                .IsUnique();
        }
    }
}
