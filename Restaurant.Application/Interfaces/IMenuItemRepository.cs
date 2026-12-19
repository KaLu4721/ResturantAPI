using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces;

public interface IMenuItemRepository
{
    // Za komande: entitet se prati, pa se izmene upisuju na SaveChangesAsync.
    Task<MenuItem?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Za upite: AsNoTracking.
    Task<MenuItem?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken);
    Task<List<MenuItem>> GetAllAsync(CancellationToken cancellationToken);

    Task<List<MenuItem>> GetByIdsAsync(List<int> ids, CancellationToken cancellationToken);

    Task<bool> IsUsedInReservationsAsync(int menuItemId, CancellationToken cancellationToken);

    void Add(MenuItem menuItem);
    void Remove(MenuItem menuItem);
}
