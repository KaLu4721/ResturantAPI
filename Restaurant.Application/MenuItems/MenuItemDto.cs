using Restaurant.Domain.Entities;

namespace Restaurant.Application.MenuItems;

public record MenuItemDto(int Id, string Name, decimal Price)
{
    public static MenuItemDto FromEntity(MenuItem menuItem)
    {
        return new MenuItemDto(menuItem.Id, menuItem.Name, menuItem.Price);
    }
}
