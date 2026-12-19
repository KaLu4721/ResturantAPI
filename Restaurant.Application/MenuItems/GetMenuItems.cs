using MediatR;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.MenuItems;

public record GetMenuItemsQuery : IRequest<List<MenuItemDto>>;

public class GetMenuItemsQueryHandler : IRequestHandler<GetMenuItemsQuery, List<MenuItemDto>>
{
    private readonly IMenuItemRepository _menuItems;

    public GetMenuItemsQueryHandler(IMenuItemRepository menuItems)
    {
        _menuItems = menuItems;
    }

    public async Task<List<MenuItemDto>> Handle(GetMenuItemsQuery request, CancellationToken cancellationToken)
    {
        var menuItems = await _menuItems.GetAllAsync(cancellationToken);
        return menuItems.Select(MenuItemDto.FromEntity).ToList();
    }
}
