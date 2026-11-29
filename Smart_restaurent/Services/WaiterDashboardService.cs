using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class WaiterDashboardService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public WaiterDashboardService(
            IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<WaiterDashboardData> GetDashboardAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            // Get orders that are ready for waiter delivery.
            var readyOrders = await db.RestaurantOrders
                .AsNoTracking()
                .Where(o => o.Status == "Ready")
                .OrderBy(o => o.OrderedAtUtc)
                .Select(o => new WaiterReadyOrderViewModel
                {
                    RestaurantOrderId = o.RestaurantOrderId,
                    OrderNumber = o.OrderNumber,
                    CounterName = o.Counter != null ? o.Counter.CounterName : string.Empty,
                    CustomerName = o.Customer != null ? o.Customer.Name : string.Empty,
                    OrderedAtUtc = o.OrderedAtUtc,
                    TotalAmount = o.TotalAmount,

                    Items = o.OrderItems.Select(item =>
                        new WaiterOrderItemViewModel
                        {
                            ItemName = item.ItemName,
                            Quantity = item.Quantity
                        }).ToList()
                })
                .ToListAsync();

            // Get customer requests that still need attention.
            var customerCalls = await db.WaiterCalls
                .AsNoTracking()
                .Where(c =>
                    c.Status == "Pending" ||
                    c.Status == "Accepted")
                .OrderBy(c => c.CreatedAtUtc)
                .Select(c => new WaiterCallViewModel
                {
                    WaiterCallId = c.WaiterCallId,
                    CounterName = c.Counter != null ? c.Counter.CounterName : string.Empty,
                    CustomerName = c.Customer != null ? c.Customer.Name : string.Empty,
                    OrderNumber = c.RestaurantOrder != null ? c.RestaurantOrder.OrderNumber : string.Empty,
                    CreatedAtUtc = c.CreatedAtUtc,
                    Status = c.Status
                })
                .ToListAsync();

            return new WaiterDashboardData
            {
                ReadyOrders = readyOrders,
                CustomerCalls = customerCalls
            };
        }

        // Mark a ready order as delivered.
        public async Task<bool> MarkOrderDeliveredAsync(int orderId)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var order = await db.RestaurantOrders
                .FirstOrDefaultAsync(o =>
                    o.RestaurantOrderId == orderId);

            if (order == null || order.Status != "Ready")
            {
                return false;
            }

            order.Status = "Delivered";

            await db.SaveChangesAsync();

            return true;
        }

        // Acknowledge or complete a customer waiter call.
        public async Task<bool> UpdateCallStatusAsync(
            int callId,
            string newStatus)
        {
            if (newStatus != "Accepted" &&
                newStatus != "Completed")
            {
                return false;
            }

            await using var db = await _factory.CreateDbContextAsync();

            var call = await db.WaiterCalls
                .FirstOrDefaultAsync(c =>
                    c.WaiterCallId == callId);

            if (call == null)
            {
                return false;
            }

            if (newStatus == "Accepted" &&
                call.Status != "Pending")
            {
                return false;
            }

            if (newStatus == "Completed" &&
                call.Status != "Pending" &&
                call.Status != "Accepted")
            {
                return false;
            }

            call.Status = newStatus;

            await db.SaveChangesAsync();

            return true;
        }
    }

    public class WaiterDashboardData
    {
        public List<WaiterReadyOrderViewModel> ReadyOrders { get; set; }
            = new();

        public List<WaiterCallViewModel> CustomerCalls { get; set; }
            = new();
    }

    public class WaiterReadyOrderViewModel
    {
        public int RestaurantOrderId { get; set; }
        public string OrderNumber { get; set; } = "";
        public string CounterName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public DateTime OrderedAtUtc { get; set; }
        public decimal TotalAmount { get; set; }

        public List<WaiterOrderItemViewModel> Items { get; set; }
            = new();
    }

    public class WaiterOrderItemViewModel
    {
        public string ItemName { get; set; } = "";
        public int Quantity { get; set; }
    }

    public class WaiterCallViewModel
    {
        public int WaiterCallId { get; set; }
        public string CounterName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string OrderNumber { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
        public string Status { get; set; } = "";
    }
}