using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurant.Domain.Entities;

namespace Restaurant.Infrastructure.Persistence.Configurations;

public class RestaurantTableConfiguration : IEntityTypeConfiguration<RestaurantTable>
{
    public void Configure(EntityTypeBuilder<RestaurantTable> builder)
    {
        builder.HasKey(t => t.Id);

        builder.HasIndex(t => t.Number).IsUnique();

        builder.HasData(
            new RestaurantTable { Id = 1, Number = 1, Seats = 2 },
            new RestaurantTable { Id = 2, Number = 2, Seats = 2 },
            new RestaurantTable { Id = 3, Number = 3, Seats = 4 },
            new RestaurantTable { Id = 4, Number = 4, Seats = 4 },
            new RestaurantTable { Id = 5, Number = 5, Seats = 6 },
            new RestaurantTable { Id = 6, Number = 6, Seats = 8 },
            new RestaurantTable { Id = 7, Number = 7, Seats = 12 });
    }
}
