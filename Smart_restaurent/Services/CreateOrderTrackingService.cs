
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;

namespace Smart_restaurant.Services
{
    public class OrderTrackingService
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public OrderTrackingService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Retrieve an order belonging to the current customer
        // and the counter identified by the supplied QR token.
        public async Task<CustomerOrderDetails?> GetCustomerOrderAsync(
            int orderId,
            int customerId,
            int counterId,
            string token)
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            // Validate the QR token.
            bool validCounter = await db.Counters
                .AsNoTracking()
                .AnyAsync(c =>
                    c.CounterId == counterId &&
                    c.QrToken == token &&
                    c.IsActive);

            if (!validCounter)
                return null;

            // Only retrieve this customer's order from this counter.
            var order = await db.RestaurantOrders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Counter)
                .Include(o => o.OrderItems)
                .SingleOrDefaultAsync(o =>
                    o.RestaurantOrderId == orderId &&
                    o.CustomerId == customerId &&
                    o.CounterId == counterId);

            if (order == null)
                return null;

            return new CustomerOrderDetails
            {
                RestaurantOrderId = order.RestaurantOrderId,
                OrderNumber = order.OrderNumber,
                CustomerName = order.Customer?.Name ?? "",
                CounterName = order.Counter?.CounterName ?? "",
                OrderedAtUtc = order.OrderedAtUtc,
                Status = order.Status,
                Subtotal = order.Subtotal,
                TaxAmount = order.TaxAmount,
                TotalAmount = order.TotalAmount,

                Items = order.OrderItems
                    .Select(item => new CustomerOrderLine
                    {
                        ItemName = item.ItemName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.LineTotal
                    })
                    .ToList()
            };
        }
    }

    public class CustomerOrderDetails
    {
        public int RestaurantOrderId { get; set; }

        public string OrderNumber { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public string CounterName { get; set; } = "";

        public DateTime OrderedAtUtc { get; set; }

        public string Status { get; set; } = "";

        public decimal Subtotal { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public List<CustomerOrderLine> Items { get; set; } = new();
    }

    public class CustomerOrderLine
    {
        public string ItemName { get; set; } = "";

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal LineTotal { get; set; }
    }
}
