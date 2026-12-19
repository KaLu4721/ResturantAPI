using FluentValidation;
using MediatR;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.MenuItems;

public record CreateMenuItemCommand(string Name, decimal Price) : IRequest<MenuItemDto>;

public class CreateMenuItemCommandValidator : AbstractValidator<CreateMenuItemCommand>
{
    public CreateMenuItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv jela je obavezan.")
            .MaximumLength(100).WithMessage("Naziv jela može imati najviše 100 znakova.");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Cena mora biti veća od 0.");
    }
}

public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, MenuItemDto>
{
    private readonly IMenuItemRepository _menuItems;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenuItemCommandHandler(IMenuItemRepository menuItems, IUnitOfWork unitOfWork)
    {
        _menuItems = menuItems;
        _unitOfWork = unitOfWork;
    }

    public async Task<MenuItemDto> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = new MenuItem
        {
            Name = request.Name,
            Price = request.Price
        };

        _menuItems.Add(menuItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MenuItemDto.FromEntity(menuItem);
    }
}
