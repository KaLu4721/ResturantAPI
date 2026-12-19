using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence.Repositories;

public class MenuItemRepository : IMenuItemRepository
{
    private readonly RestaurantDbContext _context;

    public MenuItemRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<MenuItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.MenuItems.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task<MenuItem?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken)
    {
        return _context.MenuItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task<List<MenuItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _context.MenuItems
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<List<MenuItem>> GetByIdsAsync(List<int> ids, CancellationToken cancellationToken)
    {
        return _context.MenuItems
            .AsNoTracking()
            .Where(m => ids.Contains(m.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> IsUsedInReservationsAsync(int menuItemId, CancellationToken cancellationToken)
    {
        return _context.ReservationItems.AnyAsync(ri => ri.MenuItemId == menuItemId, cancellationToken);
    }

    public void Add(MenuItem menuItem)
    {
        _context.MenuItems.Add(menuItem);
    }

    public void Remove(MenuItem menuItem)
    {
        _context.MenuItems.Remove(menuItem);
    }
}
