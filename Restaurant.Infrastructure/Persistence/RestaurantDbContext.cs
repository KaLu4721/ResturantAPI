using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence;

public class RestaurantDbContext : IdentityDbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options)
        : base(options)
    {
    }

    public DbSet<RestaurantTable> Tables => Set<RestaurantTable>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationItem> ReservationItems => Set<ReservationItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Prvo Identity tabele (AspNetUsers, AspNetRoles...), pa naše konfiguracije.
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(RestaurantDbContext).Assembly);
    }
}
