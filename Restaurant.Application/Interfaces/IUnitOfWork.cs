namespace Restaurant.Application.Interfaces;

public interface IUnitOfWork
{
    // Jedino mesto gde se izmene upisuju u bazu.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
