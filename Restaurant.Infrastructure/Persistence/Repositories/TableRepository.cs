using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Infrastructure.Persistence.Repositories;

public class TableRepository : ITableRepository
{
    private readonly RestaurantDbContext _context;

    public TableRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<RestaurantTable?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Tables.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public Task<RestaurantTable?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Tables
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public Task<List<RestaurantTable>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _context.Tables
            .AsNoTracking()
            .OrderBy(t => t.Number)
            .ToListAsync(cancellationToken);
    }

    public Task<RestaurantTable?> FindFreeTableAsync(
        int partySize,
        DateTime reservedAt,
        TimeSpan duration,
        int? ignoreReservationId,
        CancellationToken cancellationToken)
    {
        // Sve rezervacije traju isto, pa se dve preklapaju ako im se počeci
        // razlikuju za manje od trajanja. Npr. postojeća u 18:00 i nova u 20:00 se ne preklapaju.
        var from = reservedAt - duration;
        var to = reservedAt + duration;

        return _context.Tables
            .AsNoTracking()
            .Where(t => t.Seats >= partySize)
            .Where(t => !t.Reservations.Any(r =>
                r.Status == ReservationStatus.Active
                && (ignoreReservationId == null || r.Id != ignoreReservationId)
                && r.ReservedAt > from
                && r.ReservedAt < to))
            .OrderBy(t => t.Seats)
            .ThenBy(t => t.Number)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<bool> NumberExistsAsync(int number, int? ignoreTableId, CancellationToken cancellationToken)
    {
        return _context.Tables.AnyAsync(
            t => t.Number == number && (ignoreTableId == null || t.Id != ignoreTableId),
            cancellationToken);
    }

    public Task<bool> HasReservationsAsync(int tableId, CancellationToken cancellationToken)
    {
        return _context.Reservations.AnyAsync(r => r.TableId == tableId, cancellationToken);
    }

    public void Add(RestaurantTable table)
    {
        _context.Tables.Add(table);
    }

    public void Remove(RestaurantTable table)
    {
        _context.Tables.Remove(table);
    }
}
