using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class KitchenOrderService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public KitchenOrderService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Get orders that the kitchen needs to process.
        public async Task<List<KitchenOrderViewModel>> GetActiveOrdersAsync()
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            var orders = await db.RestaurantOrders
                .AsNoTracking()
                .Where(o =>
                    o.Status == "Placed" ||
                    o.Status == "Accepted" ||
                    o.Status == "Preparing" ||
                    o.Status == "Ready")
                .Include(o => o.Customer)
                .Include(o => o.Counter)
                .Include(o => o.OrderItems)
                .OrderBy(o => o.OrderedAtUtc)
                .ToListAsync();

            return orders.Select(o => new KitchenOrderViewModel
            {
                RestaurantOrderId = o.RestaurantOrderId,
                OrderNumber = o.OrderNumber,
                CustomerName = o.Customer?.Name ?? "Customer",
                CounterName = o.Counter?.CounterName ?? "Unknown table",
                Status = o.Status,
                OrderedAtUtc = o.OrderedAtUtc,
                TotalAmount = o.TotalAmount,

                Items = o.OrderItems.Select(item =>
                    new KitchenOrderItemViewModel
                    {
                        ItemName = item.ItemName,
                        Quantity = item.Quantity
                    }).ToList()

            }).ToList();
        }

        // Move an order to its next valid kitchen status.
        public async Task UpdateStatusAsync(
            int orderId,
            string newStatus)
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            var order = await db.RestaurantOrders
                .FirstOrDefaultAsync(o =>
                    o.RestaurantOrderId == orderId);

            if (order == null)
            {
                throw new InvalidOperationException(
                    "Order could not be found.");
            }

            string? allowedNextStatus = order.Status switch
            {
                "Placed" => "Accepted",
                "Accepted" => "Preparing",
                "Preparing" => "Ready",
                _ => null
            };

            if (allowedNextStatus == null ||
                !string.Equals(
                    allowedNextStatus,
                    newStatus,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "This order cannot be moved to that status.");
            }

            order.Status = allowedNextStatus;

            await db.SaveChangesAsync();
        }
    }

    // Data displayed on the kitchen dashboard.
    public class KitchenOrderViewModel
    {
        public int RestaurantOrderId { get; set; }

        public string OrderNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string CounterName { get; set; } = "";

        public string Status { get; set; } = "";

        public DateTime OrderedAtUtc { get; set; }

        public decimal TotalAmount { get; set; }

        public List<KitchenOrderItemViewModel> Items { get; set; } = new();
    }

    public class KitchenOrderItemViewModel
    {
        public string ItemName { get; set; } = "";

        public int Quantity { get; set; }
    }
}