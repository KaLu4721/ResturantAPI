using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.MenuItems;

public record DeleteMenuItemCommand(int Id) : IRequest;

public class DeleteMenuItemCommandHandler : IRequestHandler<DeleteMenuItemCommand>
{
    private readonly IMenuItemRepository _menuItems;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMenuItemCommandHandler(IMenuItemRepository menuItems, IUnitOfWork unitOfWork)
    {
        _menuItems = menuItems;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = await _menuItems.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Jelo sa ID {request.Id} ne postoji.");

        // Strani ključ iz ReservationItem je Restrict: jelo iz neke rezervacije ne sme da se obriše.
        if (await _menuItems.IsUsedInReservationsAsync(request.Id, cancellationToken))
        {
            throw new ConflictException($"Jelo sa ID {request.Id} postoji u rezervacijama i ne može da se obriše.");
        }

        _menuItems.Remove(menuItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
