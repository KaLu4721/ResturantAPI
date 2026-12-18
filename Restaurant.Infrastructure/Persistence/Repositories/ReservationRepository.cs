using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly RestaurantDbContext _context;

    public ReservationRepository(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Reservations
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public Task<Reservation?> GetByIdReadOnlyAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Reservations
            .AsNoTracking()
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public Task<List<Reservation>> GetAllAsync(string? userId, CancellationToken cancellationToken)
    {
        var query = _context.Reservations
            .AsNoTracking()
            .Include(r => r.Items)
            .AsQueryable();

        if (userId is not null)
        {
            query = query.Where(r => r.UserId == userId);
        }

        return query
            .OrderBy(r => r.ReservedAt)
            .ToListAsync(cancellationToken);
    }

    public void Add(Reservation reservation)
    {
        _context.Reservations.Add(reservation);
    }
}
