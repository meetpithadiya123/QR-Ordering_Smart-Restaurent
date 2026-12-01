using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class CounterAvailabilityService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public CounterAvailabilityService(
            IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        // Full live view of the six restaurant counters plus closed sessions.
        public async Task<CounterAvailabilityData> GetOverviewAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            var counters = await db.Counters
                .AsNoTracking()
                .Include(c => c.OccupiedByCustomer)
                .OrderBy(c => c.CounterId)
                .ToListAsync();

            var openSessions = await db.CounterSessions
                .AsNoTracking()
                .Include(s => s.Customer)
                .Where(s => s.EndedAtUtc == null)
                .ToListAsync();

            var counterIds = counters
                .Select(c => c.CounterId)
                .ToList();

            var orders = await db.RestaurantOrders
                .AsNoTracking()
                .Where(o => counterIds.Contains(o.CounterId))
                .OrderByDescending(o => o.OrderedAtUtc)
                .Select(o => new
                {
                    o.RestaurantOrderId,
                    o.CounterId,
                    o.OrderNumber,
                    o.Status,
                    o.TotalAmount,
                    o.OrderedAtUtc,
                    ItemCount = o.OrderItems.Sum(i => (int?)i.Quantity) ?? 0
                })
                .ToListAsync();

            var calls = await db.WaiterCalls
                .AsNoTracking()
                .Where(w =>
                    counterIds.Contains(w.CounterId) &&
                    (w.Status == "Pending" || w.Status == "Accepted"))
                .Select(w => new
                {
                    w.CounterId,
                    w.Status,
                    w.CreatedAtUtc
                })
                .ToListAsync();

            var rows = new List<CounterStatusViewModel>();

            foreach (var counter in counters)
            {
                var session = openSessions
                    .FirstOrDefault(s => s.CounterId == counter.CounterId);

                var startedAt = counter.OccupiedSinceUtc
                    ?? session?.StartedAtUtc;

                var sessionOrders = startedAt.HasValue
                    ? orders.Where(o =>
                        o.CounterId == counter.CounterId &&
                        o.OrderedAtUtc >= startedAt.Value)
                        .ToList()
                    : new();

                var activeOrders = sessionOrders
                    .Where(o => o.Status != "Delivered")
                    .OrderByDescending(o => o.OrderedAtUtc)
                    .ToList();

                rows.Add(new CounterStatusViewModel
                {
                    CounterId = counter.CounterId,
                    CounterName = counter.CounterName,
                    IsOccupied = counter.IsOccupied,
                    CustomerName = counter.OccupiedByCustomer?.Name
                        ?? session?.Customer?.Name,
                    Guests = counter.OccupiedByCustomer?.Guests
                        ?? session?.Customer?.Guests
                        ?? 0,
                    OccupiedSinceUtc = startedAt,
                    SessionOrderCount = sessionOrders.Count,
                    SessionTotal = sessionOrders.Sum(o => o.TotalAmount),
                    ActiveOrderCount = activeOrders.Count,
                    PendingWaiterCalls = calls.Count(c =>
                        c.CounterId == counter.CounterId &&
                        (startedAt is null ||
                         c.CreatedAtUtc >= startedAt.Value)),
                    CurrentOrders = activeOrders
                        .Take(4)
                        .Select(o => new CounterCurrentOrderViewModel
                        {
                            RestaurantOrderId = o.RestaurantOrderId,
                            OrderNumber = o.OrderNumber,
                            Status = o.Status,
                            TotalAmount = o.TotalAmount,
                            OrderedAtUtc = o.OrderedAtUtc,
                            ItemCount = o.ItemCount
                        })
                        .ToList()
                });
            }

            var history = await db.CounterSessions
                .AsNoTracking()
                .Where(s => s.EndedAtUtc != null)
                .OrderByDescending(s => s.EndedAtUtc)
                .Take(60)
                .Select(s => new CounterHistoryViewModel
                {
                    CounterSessionId = s.CounterSessionId,
                    CounterName = s.Counter != null
                        ? s.Counter.CounterName
                        : "Counter",
                    CustomerName = s.Customer != null
                        ? s.Customer.Name
                        : "Guest",
                    Guests = s.Customer != null
                        ? s.Customer.Guests
                        : 0,
                    StartedAtUtc = s.StartedAtUtc,
                    EndedAtUtc = s.EndedAtUtc ?? DateTime.MinValue,
                    OrderCount = s.OrderCount,
                    TotalAmount = s.TotalAmount
                })
                .ToListAsync();

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows()
                    ? "India Standard Time"
                    : "Asia/Kolkata");

            var localNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                timeZone);

            var localStart = DateTime.SpecifyKind(
                localNow.Date,
                DateTimeKind.Unspecified);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(
                localStart,
                timeZone);

            var endUtc = TimeZoneInfo.ConvertTimeToUtc(
                localStart.AddDays(1),
                timeZone);

            var sessionsToday = await db.CounterSessions
                .AsNoTracking()
                .CountAsync(s =>
                    s.StartedAtUtc >= startUtc &&
                    s.StartedAtUtc < endUtc);

            return new CounterAvailabilityData
            {
                Counters = rows,
                History = history,
                SessionsToday = sessionsToday
            };
        }

        // Called when a guest registers at a table and when an order is
        // placed. The first guest keeps the table until the owner frees it.
        public async Task<bool> OccupyCounterAsync(
            int counterId,
            int customerId)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var counter = await db.Counters
                .FirstOrDefaultAsync(c => c.CounterId == counterId);

            if (counter == null)
            {
                return false;
            }

            var openSession = await db.CounterSessions
                .FirstOrDefaultAsync(s =>
                    s.CounterId == counterId &&
                    s.EndedAtUtc == null);

            var now = DateTime.UtcNow;

            if (!counter.IsOccupied)
            {
                counter.IsOccupied = true;
                counter.OccupiedByCustomerId = customerId;
                counter.OccupiedSinceUtc = now;
            }

            if (openSession == null)
            {
                db.CounterSessions.Add(new CounterSession
                {
                    CounterId = counterId,
                    CustomerId = counter.OccupiedByCustomerId ?? customerId,
                    StartedAtUtc = counter.OccupiedSinceUtc ?? now
                });
            }

            await db.SaveChangesAsync();

            return true;
        }

        // Owner action: close the current session and make the counter
        // available for the next guest.
        public async Task<CounterFreeResult> FreeCounterAsync(int counterId)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var counter = await db.Counters
                .FirstOrDefaultAsync(c => c.CounterId == counterId);

            if (counter == null)
            {
                return new CounterFreeResult
                {
                    Success = false,
                    Message = "That counter could not be found."
                };
            }

            if (!counter.IsOccupied)
            {
                return new CounterFreeResult
                {
                    Success = false,
                    Message = $"{counter.CounterName} is already free."
                };
            }

            var now = DateTime.UtcNow;

            var session = await db.CounterSessions
                .FirstOrDefaultAsync(s =>
                    s.CounterId == counterId &&
                    s.EndedAtUtc == null);

            var startedAt = session?.StartedAtUtc
                ?? counter.OccupiedSinceUtc
                ?? now;

            var sessionOrders = db.RestaurantOrders
                .AsNoTracking()
                .Where(o =>
                    o.CounterId == counterId &&
                    o.OrderedAtUtc >= startedAt &&
                    o.OrderedAtUtc <= now);

            var orderCount = await sessionOrders.CountAsync();

            var totalAmount = await sessionOrders
                .Select(o => (decimal?)o.TotalAmount)
                .SumAsync() ?? 0m;

            if (session == null)
            {
                session = new CounterSession
                {
                    CounterId = counterId,
                    CustomerId = counter.OccupiedByCustomerId,
                    StartedAtUtc = startedAt
                };

                db.CounterSessions.Add(session);
            }

            session.EndedAtUtc = now;
            session.OrderCount = orderCount;
            session.TotalAmount = totalAmount;

            counter.IsOccupied = false;
            counter.OccupiedByCustomerId = null;
            counter.OccupiedSinceUtc = null;

            await db.SaveChangesAsync();

            return new CounterFreeResult
            {
                Success = true,
                Message = $"{counter.CounterName} is now free for the next guest."
            };
        }
    }

    public class CounterAvailabilityData
    {
        public List<CounterStatusViewModel> Counters { get; set; } = new();

        public List<CounterHistoryViewModel> History { get; set; } = new();

        public int SessionsToday { get; set; }

        public int FreeCount => Counters.Count(c => !c.IsOccupied);

        public int OccupiedCount => Counters.Count(c => c.IsOccupied);

        public int ActiveOrders => Counters.Sum(c => c.ActiveOrderCount);
    }

    public class CounterStatusViewModel
    {
        public int CounterId { get; set; }

        public string CounterName { get; set; } = "";

        public bool IsOccupied { get; set; }

        public string? CustomerName { get; set; }

        public int Guests { get; set; }

        public DateTime? OccupiedSinceUtc { get; set; }

        public int SessionOrderCount { get; set; }

        public decimal SessionTotal { get; set; }

        public int ActiveOrderCount { get; set; }

        public int PendingWaiterCalls { get; set; }

        public List<CounterCurrentOrderViewModel> CurrentOrders { get; set; }
            = new();
    }

    public class CounterCurrentOrderViewModel
    {
        public int RestaurantOrderId { get; set; }

        public string OrderNumber { get; set; } = "";

        public string Status { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public DateTime OrderedAtUtc { get; set; }

        public int ItemCount { get; set; }
    }

    public class CounterHistoryViewModel
    {
        public int CounterSessionId { get; set; }

        public string CounterName { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public int Guests { get; set; }

        public DateTime StartedAtUtc { get; set; }

        public DateTime EndedAtUtc { get; set; }

        public int OrderCount { get; set; }

        public decimal TotalAmount { get; set; }
    }

    public class CounterFreeResult
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";
    }
}
