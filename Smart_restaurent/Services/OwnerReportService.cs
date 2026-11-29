using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;

namespace Smart_restaurant.Services
{
    /// <summary>
    /// Builds the owner-facing analytics report.
    /// Orders are stored in UTC and grouped in the restaurant's local
    /// time zone (IST) so the numbers match what the staff actually see.
    /// </summary>
    public class OwnerReportService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public OwnerReportService(
            IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        public static TimeZoneInfo RestaurantTimeZone { get; } =
            TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows()
                    ? "India Standard Time"
                    : "Asia/Kolkata");

        public static DateTime LocalNow =>
            TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                RestaurantTimeZone);

        public static DateTime ToUtc(DateTime local) =>
            TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(local, DateTimeKind.Unspecified),
                RestaurantTimeZone);

        public static DateTime ToLocal(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(utc, DateTimeKind.Utc),
                RestaurantTimeZone);

        public async Task<OwnerReportViewModel> GetReportAsync(
            string rangeKey,
            DateTime? customStart = null,
            DateTime? customEnd = null)
        {
            await using var db =
                await _factory.CreateDbContextAsync();

            var today = LocalNow.Date;
            var key = string.IsNullOrWhiteSpace(rangeKey)
                ? "7d"
                : rangeKey.Trim().ToLowerInvariant();

            DateTime startLocal;
            DateTime endLocal;
            var allTime = false;
            string rangeLabel;

            switch (key)
            {
                case "today":
                    startLocal = today;
                    endLocal = today.AddDays(1);
                    rangeLabel = "Today";
                    break;

                case "yesterday":
                    startLocal = today.AddDays(-1);
                    endLocal = today;
                    rangeLabel = "Yesterday";
                    break;

                case "30d":
                    startLocal = today.AddDays(-29);
                    endLocal = today.AddDays(1);
                    rangeLabel = "Last 30 days";
                    break;

                case "month":
                    startLocal = new DateTime(today.Year, today.Month, 1);
                    endLocal = today.AddDays(1);
                    rangeLabel = startLocal.ToString("MMMM yyyy");
                    break;

                case "lastmonth":
                    endLocal = new DateTime(today.Year, today.Month, 1);
                    startLocal = endLocal.AddMonths(-1);
                    rangeLabel = startLocal.ToString("MMMM yyyy");
                    break;

                case "all":
                    var earliestUtc = await db.RestaurantOrders
                        .AsNoTracking()
                        .MinAsync(o => (DateTime?)o.OrderedAtUtc);

                    startLocal = earliestUtc.HasValue
                        ? ToLocal(earliestUtc.Value).Date
                        : today;

                    endLocal = today.AddDays(1);
                    allTime = true;
                    rangeLabel = "All time";
                    break;

                case "custom":
                    startLocal = (customStart ?? today.AddDays(-6)).Date;
                    var endInclusive = (customEnd ?? today).Date;

                    if (endInclusive < startLocal)
                    {
                        (startLocal, endInclusive) =
                            (endInclusive, startLocal);
                    }

                    endLocal = endInclusive.AddDays(1);

                    rangeLabel = startLocal == endInclusive
                        ? startLocal.ToString("dd MMM yyyy")
                        : $"{startLocal:dd MMM} – {endInclusive:dd MMM yyyy}";
                    break;

                default:
                    key = "7d";
                    startLocal = today.AddDays(-6);
                    endLocal = today.AddDays(1);
                    rangeLabel = "Last 7 days";
                    break;
            }

            if (endLocal <= startLocal)
                endLocal = startLocal.AddDays(1);

            var startUtc = ToUtc(startLocal);
            var endUtc = ToUtc(endLocal);
            var span = endLocal - startLocal;

            // ---------- Orders in range ----------
            var orderRows = await db.RestaurantOrders
                .AsNoTracking()
                .Where(o =>
                    o.OrderedAtUtc >= startUtc &&
                    o.OrderedAtUtc < endUtc)
                .Select(o => new
                {
                    o.RestaurantOrderId,
                    o.OrderedAtUtc,
                    o.Status,
                    o.Subtotal,
                    o.TaxAmount,
                    o.TotalAmount,
                    o.CustomerId,
                    CustomerName = o.Customer != null
                        ? o.Customer.Name
                        : "Guest",
                    CounterName = o.Counter != null
                        ? o.Counter.CounterName
                        : "Unknown"
                })
                .ToListAsync();

            // ---------- Line items in range ----------
            var itemRows = await db.OrderItems
                .AsNoTracking()
                .Where(i =>
                    i.RestaurantOrder != null &&
                    i.RestaurantOrder.OrderedAtUtc >= startUtc &&
                    i.RestaurantOrder.OrderedAtUtc < endUtc)
                .Select(i => new
                {
                    i.RestaurantOrderId,
                    i.ItemName,
                    i.Quantity,
                    i.LineTotal,
                    CategoryName =
                        i.MenuItem != null &&
                        i.MenuItem.Category != null
                            ? i.MenuItem.Category.CategoryName
                            : "Uncategorised"
                })
                .ToListAsync();

            // ---------- Previous period totals ----------
            var previousStartLocal = startLocal - span;
            var previousEndLocal = startLocal;

            // Calendar-month ranges compare against the month before,
            // not against an arbitrary run of days.
            if (key is "month" or "lastmonth")
            {
                previousStartLocal = startLocal.AddMonths(-1);
                previousEndLocal = startLocal;
            }

            var previousStartUtc = ToUtc(previousStartLocal);
            var previousEndUtc = ToUtc(previousEndLocal);

            var previousOrders = 0;
            var previousRevenue = 0m;

            if (!allTime)
            {
                previousOrders = await db.RestaurantOrders
                    .AsNoTracking()
                    .CountAsync(o =>
                        o.OrderedAtUtc >= previousStartUtc &&
                        o.OrderedAtUtc < previousEndUtc);

                previousRevenue = await db.RestaurantOrders
                    .AsNoTracking()
                    .Where(o =>
                        o.OrderedAtUtc >= previousStartUtc &&
                        o.OrderedAtUtc < previousEndUtc)
                    .Select(o => (decimal?)o.TotalAmount)
                    .SumAsync() ?? 0m;
            }

            // ---------- First order per customer (new vs returning) ----------
            var firstOrderByCustomer = await db.RestaurantOrders
                .AsNoTracking()
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    FirstOrderUtc = g.Min(o => o.OrderedAtUtc)
                })
                .ToDictionaryAsync(
                    x => x.CustomerId,
                    x => x.FirstOrderUtc);

            // ---------- Totals ----------
            var totalOrders = orderRows.Count;
            var revenue = orderRows.Sum(o => o.TotalAmount);
            var averageOrderValue = totalOrders > 0
                ? revenue / totalOrders
                : 0m;

            var itemsSold = itemRows.Sum(i => i.Quantity);

            var uniqueCustomerIds = orderRows
                .Select(o => o.CustomerId)
                .Distinct()
                .ToList();

            var newCustomers = uniqueCustomerIds.Count(id =>
                firstOrderByCustomer.TryGetValue(id, out var first) &&
                first >= startUtc);

            var returningCustomers = uniqueCustomerIds.Count - newCustomers;

            var repeatCustomers = orderRows
                .GroupBy(o => o.CustomerId)
                .Count(g => g.Count() > 1);

            var fulfilledOrders = orderRows.Count(o =>
                o.Status is "Ready" or "Delivered");

            var activeOrders = orderRows.Count(o =>
                o.Status is "Placed" or "Accepted" or "Preparing");

            // ---------- Daily series (local dates) ----------
            var dailyMap = orderRows
                .GroupBy(o => ToLocal(o.OrderedAtUtc).Date)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        Revenue = g.Sum(x => x.TotalAmount),
                        Orders = g.Count()
                    });

            var dailySeries = new List<ReportSeriesPoint>();
            var dayCount = (int)(endLocal - startLocal).TotalDays;

            for (var day = startLocal; day < endLocal; day = day.AddDays(1))
            {
                dailyMap.TryGetValue(day, out var value);

                dailySeries.Add(new ReportSeriesPoint
                {
                    Date = day,
                    Label = day.ToString("dd MMM"),
                    ShortLabel = day.ToString("dd MMM"),
                    Revenue = value?.Revenue ?? 0m,
                    Orders = value?.Orders ?? 0
                });
            }

            // ---------- Hourly distribution (local hours) ----------
            var hourlyCounts = new int[24];

            foreach (var order in orderRows)
            {
                var localHour = ToLocal(order.OrderedAtUtc).Hour;
                hourlyCounts[localHour]++;
            }

            var hourly = Enumerable.Range(0, 24)
                .Select(hour => new ReportHourPoint
                {
                    Hour = hour,
                    Label = HourLabel(hour),
                    Orders = hourlyCounts[hour]
                })
                .ToList();

            // ---------- Category mix ----------
            var categoryRevenue = itemRows.Sum(i => i.LineTotal);

            var categories = itemRows
                .GroupBy(i => i.CategoryName)
                .Select(g => new ReportCategorySlice
                {
                    Name = g.Key,
                    Revenue = g.Sum(i => i.LineTotal),
                    Quantity = g.Sum(i => i.Quantity),
                    Share = categoryRevenue > 0
                        ? g.Sum(i => i.LineTotal) / categoryRevenue * 100m
                        : 0m
                })
                .OrderByDescending(c => c.Revenue)
                .ToList();

            // ---------- Top dishes ----------
            var topItems = itemRows
                .GroupBy(i => i.ItemName)
                .Select(g => new ReportItemRow
                {
                    Name = g.Key,
                    Quantity = g.Sum(i => i.Quantity),
                    Revenue = g.Sum(i => i.LineTotal),
                    Orders = g.Select(i => i.RestaurantOrderId).Distinct().Count()
                })
                .OrderByDescending(i => i.Quantity)
                .ThenByDescending(i => i.Revenue)
                .Take(5)
                .ToList();

            // ---------- Counters ----------
            var counters = orderRows
                .GroupBy(o => o.CounterName)
                .Select(g => new ReportCounterRow
                {
                    Name = g.Key,
                    Orders = g.Count(),
                    Revenue = g.Sum(o => o.TotalAmount),
                    Average = g.Count() > 0
                        ? g.Sum(o => o.TotalAmount) / g.Count()
                        : 0m
                })
                .OrderByDescending(c => c.Revenue)
                .ToList();

            // ---------- Top customers ----------
            var topCustomers = orderRows
                .GroupBy(o => o.CustomerId)
                .Select(g => new ReportCustomerRow
                {
                    CustomerId = g.Key,
                    Name = g.First().CustomerName,
                    Orders = g.Count(),
                    Revenue = g.Sum(o => o.TotalAmount),
                    LastOrderUtc = g.Max(o => o.OrderedAtUtc)
                })
                .OrderByDescending(c => c.Revenue)
                .ThenByDescending(c => c.Orders)
                .Take(5)
                .ToList();

            // ---------- Status mix ----------
            var knownStatuses = new[]
            {
                "Placed", "Accepted", "Preparing", "Ready", "Delivered"
            };

            var statusCounts = orderRows
                .GroupBy(o => o.Status)
                .ToDictionary(g => g.Key, g => g.Count());

            var statuses = knownStatuses
                .Select(status => new ReportStatusSlice
                {
                    Status = status,
                    Count = statusCounts.GetValueOrDefault(status)
                })
                .Concat(
                    statusCounts
                        .Where(kv => !knownStatuses.Contains(kv.Key))
                        .Select(kv => new ReportStatusSlice
                        {
                            Status = kv.Key,
                            Count = kv.Value
                        }))
                .Where(s => s.Count > 0)
                .ToList();

            // ---------- Highlights ----------
            var peakDay = dailySeries
                .OrderByDescending(d => d.Revenue)
                .FirstOrDefault();

            var peakHour = hourly
                .OrderByDescending(h => h.Orders)
                .FirstOrDefault();

            var topItem = topItems.FirstOrDefault();
            var busiestCounter = counters.FirstOrDefault();

            var revenueChange = previousRevenue > 0
                ? (revenue - previousRevenue) / previousRevenue * 100m
                : 0m;

            var ordersChange = previousOrders > 0
                ? (totalOrders - previousOrders) / (decimal)previousOrders * 100m
                : 0m;

            var previousAverage = previousOrders > 0
                ? previousRevenue / previousOrders
                : 0m;

            var averageChange = previousAverage > 0
                ? (averageOrderValue - previousAverage) / previousAverage * 100m
                : 0m;

            var insights = new List<string>();

            if (peakHour is { Orders: > 0 })
                insights.Add($"Rush hour is {peakHour.Label} · {peakHour.Orders} orders");

            if (peakDay is { Revenue: > 0 })
                insights.Add($"Best day {peakDay.Date:ddd, dd MMM} · ₹{peakDay.Revenue:N0}");

            if (topItem != null)
                insights.Add($"{topItem.Name} leads with {topItem.Quantity} sold");

            if (totalOrders > 0)
                insights.Add($"₹{averageOrderValue:N0} average spend per order");

            if (returningCustomers > 0)
                insights.Add($"{returningCustomers} returning guests in this period");

            return new OwnerReportViewModel
            {
                RangeKey = key,
                RangeLabel = rangeLabel,
                StartLocal = startLocal,
                EndLocalExclusive = endLocal,
                GeneratedAtLocal = LocalNow,
                IsAllTime = allTime,
                DayCount = dayCount,

                TotalOrders = totalOrders,
                Revenue = revenue,
                AverageOrderValue = averageOrderValue,
                ItemsSold = itemsSold,
                DistinctItems = itemRows
                    .Select(i => i.ItemName)
                    .Distinct()
                    .Count(),
                ItemsPerOrder = totalOrders > 0
                    ? itemsSold / (decimal)totalOrders
                    : 0m,

                UniqueCustomers = uniqueCustomerIds.Count,
                NewCustomers = newCustomers,
                ReturningCustomers = returningCustomers,
                RepeatRate = uniqueCustomerIds.Count > 0
                    ? repeatCustomers / (decimal)uniqueCustomerIds.Count * 100m
                    : 0m,

                FulfilledOrders = fulfilledOrders,
                ActiveOrders = activeOrders,
                CompletionRate = totalOrders > 0
                    ? fulfilledOrders / (decimal)totalOrders * 100m
                    : 0m,

                PreviousOrders = previousOrders,
                PreviousRevenue = previousRevenue,
                PreviousAverageOrderValue = previousAverage,
                HasComparison = !allTime && previousOrders > 0,
                RevenueChangePercent = revenueChange,
                OrdersChangePercent = ordersChange,
                AverageChangePercent = averageChange,

                DailySeries = dailySeries,
                Hourly = hourly,
                Categories = categories,
                TopItems = topItems,
                Counters = counters,
                TopCustomers = topCustomers,
                Statuses = statuses,

                PeakDayLabel = peakDay is { Revenue: > 0 }
                    ? peakDay.Date.ToString("ddd, dd MMM")
                    : "—",
                PeakDayRevenue = peakDay?.Revenue ?? 0m,
                PeakHourLabel = peakHour is { Orders: > 0 }
                    ? peakHour.Label
                    : "—",
                PeakHourOrders = peakHour?.Orders ?? 0,
                BusiestCounter = busiestCounter?.Name ?? "—",
                TopItemName = topItem?.Name ?? "—",
                TopItemQuantity = topItem?.Quantity ?? 0,
                Insights = insights
            };
        }

        private static string HourLabel(int hour) => hour switch
        {
            0 => "12 AM",
            12 => "12 PM",
            < 12 => $"{hour} AM",
            _ => $"{hour - 12} PM"
        };
    }

    // ================================================================
    // VIEW MODELS
    // ================================================================

    public class OwnerReportViewModel
    {
        public string RangeKey { get; set; } = "7d";
        public string RangeLabel { get; set; } = "";
        public DateTime StartLocal { get; set; }
        public DateTime EndLocalExclusive { get; set; }
        public DateTime GeneratedAtLocal { get; set; }
        public bool IsAllTime { get; set; }
        public int DayCount { get; set; }

        public int TotalOrders { get; set; }
        public decimal Revenue { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int ItemsSold { get; set; }
        public int DistinctItems { get; set; }
        public decimal ItemsPerOrder { get; set; }

        public int UniqueCustomers { get; set; }
        public int NewCustomers { get; set; }
        public int ReturningCustomers { get; set; }
        public decimal RepeatRate { get; set; }

        public int FulfilledOrders { get; set; }
        public int ActiveOrders { get; set; }
        public decimal CompletionRate { get; set; }

        public int PreviousOrders { get; set; }
        public decimal PreviousRevenue { get; set; }
        public decimal PreviousAverageOrderValue { get; set; }
        public bool HasComparison { get; set; }
        public decimal RevenueChangePercent { get; set; }
        public decimal OrdersChangePercent { get; set; }
        public decimal AverageChangePercent { get; set; }

        public List<ReportSeriesPoint> DailySeries { get; set; } = new();
        public List<ReportHourPoint> Hourly { get; set; } = new();
        public List<ReportCategorySlice> Categories { get; set; } = new();
        public List<ReportItemRow> TopItems { get; set; } = new();
        public List<ReportCounterRow> Counters { get; set; } = new();
        public List<ReportCustomerRow> TopCustomers { get; set; } = new();
        public List<ReportStatusSlice> Statuses { get; set; } = new();

        public string PeakDayLabel { get; set; } = "—";
        public decimal PeakDayRevenue { get; set; }
        public string PeakHourLabel { get; set; } = "—";
        public int PeakHourOrders { get; set; }
        public string BusiestCounter { get; set; } = "—";
        public string TopItemName { get; set; } = "—";
        public int TopItemQuantity { get; set; }
        public List<string> Insights { get; set; } = new();

        public bool HasOrders => TotalOrders > 0;
    }

    public class ReportSeriesPoint
    {
        public DateTime Date { get; set; }
        public string Label { get; set; } = "";
        public string ShortLabel { get; set; } = "";
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class ReportHourPoint
    {
        public int Hour { get; set; }
        public string Label { get; set; } = "";
        public int Orders { get; set; }
    }

    public class ReportCategorySlice
    {
        public string Name { get; set; } = "";
        public decimal Revenue { get; set; }
        public int Quantity { get; set; }
        public decimal Share { get; set; }
    }

    public class ReportItemRow
    {
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class ReportCounterRow
    {
        public string Name { get; set; } = "";
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public decimal Average { get; set; }
    }

    public class ReportCustomerRow
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public DateTime LastOrderUtc { get; set; }
    }

    public class ReportStatusSlice
    {
        public string Status { get; set; } = "";
        public int Count { get; set; }
    }
}
