
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;

namespace Smart_restaurant.Services
{
    public class OwnerDashboardService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public OwnerDashboardService(
            IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<OwnerDashboardViewModel> GetDashboardAsync()
        {
            await using var db =
                await _factory.CreateDbContextAsync();

            // Get restaurant-local day boundaries.
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows()
                    ? "India Standard Time"
                    : "Asia/Kolkata"
            );

            var localNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                timeZone
            );

            var localStart = DateTime.SpecifyKind(
                localNow.Date,
                DateTimeKind.Unspecified
            );

            var localEnd = localStart.AddDays(1);

            var startUtc =
                TimeZoneInfo.ConvertTimeToUtc(localStart, timeZone);

            var endUtc =
                TimeZoneInfo.ConvertTimeToUtc(localEnd, timeZone);

            // Today's orders.
            var todayOrdersQuery = db.RestaurantOrders
                .AsNoTracking()
                .Where(o =>
                    o.OrderedAtUtc >= startUtc &&
                    o.OrderedAtUtc < endUtc);

            int totalOrdersToday =
                await todayOrdersQuery.CountAsync();

            decimal totalSalesToday =
                await todayOrdersQuery
                    .Select(o => (decimal?)o.TotalAmount)
                    .SumAsync() ?? 0m;

            // Orders currently being handled by kitchen.
            int activeOrders = await db.RestaurantOrders
                .AsNoTracking()
                .CountAsync(o =>
                    o.Status == "Placed" ||
                    o.Status == "Accepted" ||
                    o.Status == "Preparing");

            // Orders ready for waiter delivery.
            int readyOrders = await db.RestaurantOrders
                .AsNoTracking()
                .CountAsync(o => o.Status == "Ready");

            // Available menu items.
            int availableMenuItems = await db.MenuItems
                .AsNoTracking()
                .CountAsync(m =>
                    m.IsAvailable &&
                    m.Category != null &&
                    m.Category.IsActive);

            // Active restaurant counters.
            int activeCounters = await db.Counters
                .AsNoTracking()
                .CountAsync(c => c.IsActive);

            // Total registered customers.
            int totalCustomers = await db.Customers
                .AsNoTracking()
                .CountAsync();

            // Latest eight orders.
            var recentOrders = await db.RestaurantOrders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderedAtUtc)
                .Take(8)
                .Select(o => new OwnerRecentOrderViewModel
                {
                    OrderNumber = o.OrderNumber,

                    CustomerName = o.Customer != null
                        ? o.Customer.Name
                        : "Customer",

                    CounterName = o.Counter != null
                        ? o.Counter.CounterName
                        : "Unknown",

                    Status = o.Status,

                    TotalAmount = o.TotalAmount,

                    OrderedAtUtc = o.OrderedAtUtc
                })
                .ToListAsync();

            // All registered customers with order summary.
            var customers = await db.Customers
                .AsNoTracking()
                .OrderByDescending(c => c.Orders.Max(o => (DateTime?)o.OrderedAtUtc) ?? c.CreatedAtUtc)
                .Select(c => new OwnerCustomerViewModel
                {
                    CustomerId = c.CustomerId,
                    Name = c.Name,
                    Mobile = c.Mobile,
                    Guests = c.Guests,
                    TotalOrders = c.Orders.Count(),
                    TotalSpent = c.Orders.Select(o => (decimal?)o.TotalAmount).Sum() ?? 0m,
                    LastOrderUtc = c.Orders.Max(o => (DateTime?)o.OrderedAtUtc),
                    CreatedAtUtc = c.CreatedAtUtc
                })
                .ToListAsync();

            return new OwnerDashboardViewModel
            {
                DashboardDate = localNow,

                TotalOrdersToday = totalOrdersToday,
                TotalSalesToday = totalSalesToday,

                ActiveOrders = activeOrders,
                ReadyOrders = readyOrders,

                AvailableMenuItems = availableMenuItems,
                ActiveCounters = activeCounters,

                TotalCustomers = totalCustomers,

                RecentOrders = recentOrders,
                Customers = customers
            };
        }
    }

    public class OwnerDashboardViewModel
    {
        public DateTime DashboardDate { get; set; }

        public int TotalOrdersToday { get; set; }

        public decimal TotalSalesToday { get; set; }

        public int ActiveOrders { get; set; }

        public int ReadyOrders { get; set; }

        public int AvailableMenuItems { get; set; }

        public int ActiveCounters { get; set; }

        public int TotalCustomers { get; set; }

        public List<OwnerRecentOrderViewModel> RecentOrders { get; set; }
            = new();

        public List<OwnerCustomerViewModel> Customers { get; set; }
            = new();
    }

    public class OwnerCustomerViewModel
    {
        public int CustomerId { get; set; }

        public string Name { get; set; } = "";

        public string Mobile { get; set; } = "";

        public int Guests { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalSpent { get; set; }

        public DateTime? LastOrderUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; }
    }

    public class OwnerRecentOrderViewModel
    {
        public string OrderNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string CounterName { get; set; } = "";

        public string Status { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public DateTime OrderedAtUtc { get; set; }
    }
}
