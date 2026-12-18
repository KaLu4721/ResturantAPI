using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name).IsRequired().HasMaxLength(100);
        builder.Property(m => m.Price).HasPrecision(10, 2);

        builder.HasData(
            new MenuItem { Id = 1, Name = "Ćevapi", Price = 950m },
            new MenuItem { Id = 2, Name = "Pljeskavica", Price = 1100m },
            new MenuItem { Id = 3, Name = "Karađorđeva šnicla", Price = 1350m },
            new MenuItem { Id = 4, Name = "Šopska salata", Price = 450m },
            new MenuItem { Id = 5, Name = "Palačinke", Price = 400m });
    }
}
