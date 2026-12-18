using Microsoft.EntityFrameworkCore;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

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

    public void Add(RestaurantTable table)
    {
        _context.Tables.Add(table);
    }

    public void Remove(RestaurantTable table)
    {
        _context.Tables.Remove(table);
    }
}
