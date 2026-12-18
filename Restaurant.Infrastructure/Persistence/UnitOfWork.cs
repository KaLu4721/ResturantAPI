using Restaurant.Application.Interfaces;

namespace Restaurant.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly RestaurantDbContext _context;

    // DbContext je Scoped: repozitorijumi i UnitOfWork u istom HTTP zahtevu
    // dobijaju istu instancu, pa SaveChangesAsync upisuje sve njihove izmene odjednom.
    public UnitOfWork(RestaurantDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
