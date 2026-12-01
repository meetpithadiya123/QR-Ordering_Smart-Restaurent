
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class OrderService
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public OrderService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<RestaurantOrderReceipt> PlaceOrderAsync(
            string token,
            int customerId,
            int counterId,
            IReadOnlyCollection<OrderItemRequest> requestedItems)
        {
            // Validate request.
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Invalid table QR code.");

            if (customerId <= 0 || counterId <= 0)
                throw new InvalidOperationException(
                    "Customer or table information is missing. Please scan your QR code again.");

            if (requestedItems == null || requestedItems.Count == 0)
                throw new InvalidOperationException(
                    "Your cart is empty.");

            if (requestedItems.Any(x => x.MenuItemId <= 0 ||
                                        x.Quantity < 1 ||
                                        x.Quantity > 99))
            {
                throw new InvalidOperationException(
                    "Your cart contains invalid food quantities.");
            }

            // Combine repeated food IDs and validate total quantities.
            var requested = requestedItems
                .GroupBy(x => x.MenuItemId)
                .Select(group => new
                {
                    MenuItemId = group.Key,
                    Quantity = group.Sum(x => x.Quantity)
                })
                .ToList();

            if (requested.Any(x => x.Quantity > 99))
            {
                throw new InvalidOperationException(
                    "A food item's maximum quantity is 99.");
            }

            await using var db =
                await _contextFactory.CreateDbContextAsync();

            // Validate the customer.
            var customerExists = await db.Customers
                .AsNoTracking()
                .AnyAsync(c => c.CustomerId == customerId);

            if (!customerExists)
            {
                throw new InvalidOperationException(
                    "Customer record not found. Please register again.");
            }

            // Validate the QR token and its counter. The entity is tracked
            // because a successful order also marks the table as occupied.
            var counter = await db.Counters
                .SingleOrDefaultAsync(c =>
                    c.CounterId == counterId &&
                    c.QrToken == token &&
                    c.IsActive);

            if (counter == null)
            {
                throw new InvalidOperationException(
                    "Your table QR code is invalid or inactive.");
            }

            // Fetch current prices from SQL Server.
            var menuItemIds = requested
                .Select(x => x.MenuItemId)
                .ToList();

            var menuItems = await db.MenuItems
                .AsNoTracking()
                .Where(m =>
                    menuItemIds.Contains(m.MenuItemId) &&
                    m.IsAvailable &&
                    m.Category != null &&
                    m.Category.IsActive)
                .ToListAsync();

            if (menuItems.Count != requested.Count)
            {
                throw new InvalidOperationException(
                    "One or more selected food items are unavailable. Please refresh your menu.");
            }

            // Calculate amounts using database prices.
            decimal subtotal = 0m;

            var order = new RestaurantOrder
            {
                OrderNumber =
                    $"SD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",

                CustomerId = customerId,
                CounterId = counterId,
                OrderedAtUtc = DateTime.UtcNow,
                Status = "Placed",
                TaxAmount = 0m
            };

            foreach (var requestedItem in requested)
            {
                var menuItem = menuItems.Single(
                    m => m.MenuItemId == requestedItem.MenuItemId);

                decimal lineTotal =
                    menuItem.Price * requestedItem.Quantity;

                subtotal += lineTotal;

                order.OrderItems.Add(new OrderItem
                {
                    MenuItemId = menuItem.MenuItemId,
                    ItemName = menuItem.Name,
                    UnitPrice = menuItem.Price,
                    Quantity = requestedItem.Quantity,
                    LineTotal = lineTotal
                });
            }

            order.Subtotal = subtotal;
            order.TotalAmount = subtotal + order.TaxAmount;

            // Save order and all order items atomically.
            await using var transaction =
                await db.Database.BeginTransactionAsync();

            db.RestaurantOrders.Add(order);

            // Opening an order also opens the table session when the
            // customer did not already occupy it during registration.
            var openSession = await db.CounterSessions
                .FirstOrDefaultAsync(s =>
                    s.CounterId == counterId &&
                    s.EndedAtUtc == null);

            if (!counter.IsOccupied)
            {
                counter.IsOccupied = true;
                counter.OccupiedByCustomerId = customerId;
                counter.OccupiedSinceUtc = order.OrderedAtUtc;
            }

            if (openSession == null)
            {
                db.CounterSessions.Add(new CounterSession
                {
                    CounterId = counterId,
                    CustomerId = counter.OccupiedByCustomerId ?? customerId,
                    StartedAtUtc = counter.OccupiedSinceUtc ?? order.OrderedAtUtc
                });
            }

            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            return new RestaurantOrderReceipt
            {
                RestaurantOrderId = order.RestaurantOrderId,
                OrderNumber = order.OrderNumber,
                CounterName = counter.CounterName,
                TotalAmount = order.TotalAmount,
                OrderedAtUtc = order.OrderedAtUtc
            };
        }
    }

    // Information received from the customer's cart.
    // The customer's browser never supplies the actual price.
    public class OrderItemRequest
    {
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }
    }

    // Information returned after successfully saving an order.
    public class RestaurantOrderReceipt
    {
        public int RestaurantOrderId { get; set; }

        public string OrderNumber { get; set; } = "";

        public string CounterName { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public DateTime OrderedAtUtc { get; set; }
    }
}
