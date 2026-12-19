using Restaurant.Domain.Entities;

namespace Restaurant.Application.Tables;

public record TableDto(int Id, int Number, int Seats)
{
    public static TableDto FromEntity(RestaurantTable table)
    {
        return new TableDto(table.Id, table.Number, table.Seats);
    }
}
