
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class CounterService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CounterService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Counter?> GetCounterByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }

            await using var db =
                await _contextFactory.CreateDbContextAsync();

            var counter = await db.Counters
                .AsNoTracking()
                .SingleOrDefaultAsync(c =>
                    c.QrToken == token && c.IsActive);

            return counter;
        }
    }
}
