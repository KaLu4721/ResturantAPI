using Restaurant.Domain.Entities;

namespace Restaurant.Application.Interfaces;

public interface ITableRepository
{
    // Za komande: entitet se prati, pa se izmene upisuju na SaveChangesAsync.
    Task<RestaurantTable?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Za upite: AsNoTracking.
    Task<RestaurantTable?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken);
    Task<List<RestaurantTable>> GetAllAsync(CancellationToken cancellationToken);

    // Najmanji sto sa dovoljno mesta koji nema aktivnu rezervaciju koja se preklapa sa [reservedAt, reservedAt + duration).
    // ignoreReservationId: rezervacija koja se menja ne sme da blokira samu sebe.
    Task<RestaurantTable?> FindFreeTableAsync(
        int partySize,
        DateTime reservedAt,
        TimeSpan duration,
        int? ignoreReservationId,
        CancellationToken cancellationToken);

    // ignoreTableId: pri izmeni stola njegov sopstveni broj se ne računa kao zauzet.
    Task<bool> NumberExistsAsync(int number, int? ignoreTableId, CancellationToken cancellationToken);

    Task<bool> HasReservationsAsync(int tableId, CancellationToken cancellationToken);

    void Add(RestaurantTable table);
    void Remove(RestaurantTable table);
}
