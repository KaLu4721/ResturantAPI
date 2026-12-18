using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces;

public interface ITableRepository
{
    // Za komande: entitet se prati, pa se izmene upisuju na SaveChangesAsync.
    Task<RestaurantTable?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Za upite: AsNoTracking.
    Task<RestaurantTable?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken);
    Task<List<RestaurantTable>> GetAllAsync(CancellationToken cancellationToken);

    void Add(RestaurantTable table);
    void Remove(RestaurantTable table);
}
