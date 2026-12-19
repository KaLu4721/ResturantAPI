using FluentValidation;
using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.MenuItems;

public record UpdateMenuItemCommand(int Id, string Name, decimal Price) : IRequest;

public class UpdateMenuItemCommandValidator : AbstractValidator<UpdateMenuItemCommand>
{
    public UpdateMenuItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Naziv jela je obavezan.")
            .MaximumLength(100).WithMessage("Naziv jela može imati najviše 100 znakova.");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Cena mora biti veća od 0.");
    }
}

public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand>
{
    private readonly IMenuItemRepository _menuItems;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMenuItemCommandHandler(IMenuItemRepository menuItems, IUnitOfWork unitOfWork)
    {
        _menuItems = menuItems;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = await _menuItems.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Jelo sa ID {request.Id} ne postoji.");

        // Postojeće rezervacije se ne menjaju: one čuvaju UnitPrice iz trenutka rezervacije.
        menuItem.Name = request.Name;
        menuItem.Price = request.Price;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
