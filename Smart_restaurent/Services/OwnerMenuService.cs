using Microsoft.EntityFrameworkCore;
using Smart_restaurant.Data;
using Smart_restaurant.Models;

namespace Smart_restaurant.Services;

// ---------- Row models used by the owner Menu Management screen ----------

public sealed record OwnerMenuItemRow(
    int MenuItemId,
    int CategoryId,
    string CategoryName,
    string Name,
    string? Description,
    decimal Price,
    string? ImageUrl,
    bool IsAvailable);

public sealed record OwnerCategoryRow(int CategoryId, string CategoryName);

public enum MenuDeleteResult
{
    Deleted,
    HiddenBecauseOrdered,   // item has order history, so it is hidden instead of deleted
    NotFound
}

public class OwnerMenuService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public OwnerMenuService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // ---------- READ ----------

    public async Task<List<OwnerMenuItemRow>> GetMenuItemsAsync()
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        return await (
            from m in db.MenuItems.AsNoTracking()
            join c in db.Categories.AsNoTracking()
                on m.CategoryId equals c.CategoryId
            orderby c.CategoryName, m.Name
            select new OwnerMenuItemRow(
                m.MenuItemId,
                m.CategoryId,
                c.CategoryName,
                m.Name,
                m.Description,
                m.Price,
                m.ImageUrl,
                m.IsAvailable)
        ).ToListAsync();
    }

    public async Task<List<OwnerCategoryRow>> GetCategoriesAsync()
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        return await db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryId)
            .Select(c => new OwnerCategoryRow(c.CategoryId, c.CategoryName))
            .ToListAsync();
    }

    // ---------- ADD ----------

    public async Task<(bool Success, string Message)> AddMenuItemAsync(
        string name,
        int categoryId,
        decimal price,
        string? description,
        string? imageUrl)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        name = (name ?? "").Trim();

        if (name.Length == 0)
            return (false, "Please enter the item name.");

        if (price <= 0)
            return (false, "Price must be greater than zero.");

        var categoryExists = await db.Categories
            .AnyAsync(c => c.CategoryId == categoryId && c.IsActive);

        if (!categoryExists)
            return (false, "Please choose a valid category.");

        var duplicate = await db.MenuItems.AnyAsync(m =>
            m.CategoryId == categoryId &&
            m.Name.ToLower() == name.ToLower());

        if (duplicate)
            return (false, $"\"{name}\" already exists in this category.");

        var item = new MenuItem
        {
            CategoryId = categoryId,
            Name = name,
            Description = string.IsNullOrWhiteSpace(description) ? string.Empty : description.Trim(),
            Price = Math.Round(price, 2),
            ImageUrl = string.IsNullOrWhiteSpace(imageUrl) ? null : imageUrl.Trim(),
            IsAvailable = true
        };

        db.MenuItems.Add(item);
        await db.SaveChangesAsync();

        return (true, $"\"{name}\" was added to the menu.");
    }

    // ---------- AVAILABILITY ----------

    public async Task<bool> SetAvailabilityAsync(int menuItemId, bool isAvailable)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var item = await db.MenuItems
            .FirstOrDefaultAsync(m => m.MenuItemId == menuItemId);

        if (item is null)
            return false;

        item.IsAvailable = isAvailable;
        await db.SaveChangesAsync();
        return true;
    }

    // ---------- DELETE ----------

    public async Task<MenuDeleteResult> DeleteMenuItemAsync(int menuItemId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var item = await db.MenuItems
            .FirstOrDefaultAsync(m => m.MenuItemId == menuItemId);

        if (item is null)
            return MenuDeleteResult.NotFound;

        // Never delete an item that appears in past orders: that would
        // break (or silently remove) order history. Hide it instead.
        var hasOrders = await db.OrderItems
            .AnyAsync(o => o.MenuItemId == menuItemId);

        if (hasOrders)
        {
            item.IsAvailable = false;
            await db.SaveChangesAsync();
            return MenuDeleteResult.HiddenBecauseOrdered;
        }

        db.MenuItems.Remove(item);
        await db.SaveChangesAsync();
        return MenuDeleteResult.Deleted;
    }
}