
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class WaiterCallService
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public WaiterCallService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<WaiterCallResult> CreateCallAsync(
            int orderId,
            int customerId,
            int counterId,
            string token)
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            // Verify the QR token and counter.
            var counter = await db.Counters
                .AsNoTracking()
                .SingleOrDefaultAsync(c =>
                    c.CounterId == counterId &&
                    c.QrToken == token &&
                    c.IsActive);

            if (counter == null)
            {
                throw new InvalidOperationException(
                    "Invalid table. Please scan your QR code again.");
            }

            // Verify that the order belongs to this customer and table.
            var orderExists = await db.RestaurantOrders
                .AsNoTracking()
                .AnyAsync(o =>
                    o.RestaurantOrderId == orderId &&
                    o.CustomerId == customerId &&
                    o.CounterId == counterId);

            if (!orderExists)
            {
                throw new InvalidOperationException(
                    "The order could not be verified.");
            }

            // Avoid creating repeated active requests for the same order.
            var existingCall = await db.WaiterCalls
                .AsNoTracking()
                .Where(w =>
                    w.RestaurantOrderId == orderId &&
                    (w.Status == "Pending" ||
                     w.Status == "Accepted"))
                .OrderByDescending(w => w.CreatedAtUtc)
                .FirstOrDefaultAsync();

            if (existingCall != null)
            {
                return new WaiterCallResult
                {
                    WaiterCallId = existingCall.WaiterCallId,
                    Status = existingCall.Status,
                    AlreadyActive = true
                };
            }

            // Save a new waiter call.
            var waiterCall = new WaiterCall
            {
                RestaurantOrderId = orderId,
                CustomerId = customerId,
                CounterId = counterId,
                CreatedAtUtc = DateTime.UtcNow,
                Status = "Pending"
            };

            db.WaiterCalls.Add(waiterCall);

            await db.SaveChangesAsync();

            return new WaiterCallResult
            {
                WaiterCallId = waiterCall.WaiterCallId,
                Status = waiterCall.Status,
                AlreadyActive = false
            };
        }
    }

    public class WaiterCallResult
    {
        public int WaiterCallId { get; set; }

        public string Status { get; set; } = "";

        public bool AlreadyActive { get; set; }
    }
}
