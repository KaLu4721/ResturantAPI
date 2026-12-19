using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.MenuItems;

public record GetMenuItemByIdQuery(int Id) : IRequest<MenuItemDto>;

public class GetMenuItemByIdQueryHandler : IRequestHandler<GetMenuItemByIdQuery, MenuItemDto>
{
    private readonly IMenuItemRepository _menuItems;

    public GetMenuItemByIdQueryHandler(IMenuItemRepository menuItems)
    {
        _menuItems = menuItems;
    }

    public async Task<MenuItemDto> Handle(GetMenuItemByIdQuery request, CancellationToken cancellationToken)
    {
        var menuItem = await _menuItems.GetByIdReadOnlyAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Jelo sa ID {request.Id} ne postoji.");

        return MenuItemDto.FromEntity(menuItem);
    }
}
