
using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services
{
    public class MenuService
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public MenuService(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Get available food items with their active categories.
        public async Task<List<MenuItem>> GetAvailableMenuItemsAsync()
        {
            await using var db =
                await _contextFactory.CreateDbContextAsync();

            var items = await db.MenuItems
                .AsNoTracking()
                .Include(m => m.Category)
                .Where(m =>
                    m.IsAvailable &&
                    m.Category != null &&
                    m.Category.IsActive)
                .OrderBy(m => m.Category!.CategoryName)
                .ThenBy(m => m.Name)
                .ToListAsync();

            return items;
        }
    }
}
