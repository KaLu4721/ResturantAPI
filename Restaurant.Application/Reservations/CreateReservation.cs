using FluentValidation;
using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Application.Reservations;

public record ReservationItemRequest(int MenuItemId, int Quantity);

// PartySize i ReservedAt su nullable: podatak koji nedostaje treba da uhvati validator,
// a ne da se tiho pretvori u 0 ili 01.01.0001. Ovu komandu kasnije pravi i mapper iz teksta.
public record CreateReservationCommand(
    string? GuestName,
    int? PartySize,
    DateTime? ReservedAt,
    List<ReservationItemRequest>? Items) : IRequest<ReservationDto>;

public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.GuestName).ValidGuestName();
        RuleFor(x => x.PartySize).ValidPartySize();
        RuleFor(x => x.ReservedAt).ValidReservedAt(timeProvider);

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.MenuItemId).GreaterThan(0).WithMessage("ID jela mora biti veći od 0.");
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Količina mora biti veća od 0.");
        });

        // ReservationItem ima složeni ključ (ReservationId, MenuItemId), pa isto jelo ne sme dvaput.
        RuleFor(x => x.Items)
            .Must(items => items is null || items.Select(i => i.MenuItemId).Distinct().Count() == items.Count)
            .WithMessage("Isto jelo ne sme da se navede dva puta.");
    }
}

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, ReservationDto>
{
    private readonly IReservationRepository _reservations;
    private readonly ITableRepository _tables;
    private readonly IMenuItemRepository _menuItems;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationCommandHandler(
        IReservationRepository reservations,
        ITableRepository tables,
        IMenuItemRepository menuItems,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _reservations = reservations;
        _tables = tables;
        _menuItems = menuItems;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<ReservationDto> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        // ValidationBehavior je već proverio da ova polja nisu null.
        var partySize = request.PartySize!.Value;
        var reservedAt = request.ReservedAt!.Value;

        var table = await _tables.FindFreeTableAsync(partySize, reservedAt, Reservation.Duration, null, cancellationToken)
            ?? throw new ConflictException($"Nema slobodnog stola za {partySize} osoba u {reservedAt:dd.MM.yyyy. HH:mm}.");

        var itemRequests = request.Items ?? new List<ReservationItemRequest>();
        var menuItemIds = itemRequests.Select(i => i.MenuItemId).ToList();
        var menuItems = await _menuItems.GetByIdsAsync(menuItemIds, cancellationToken);

        if (menuItems.Count != menuItemIds.Count)
        {
            throw new NotFoundException("Neko od navedenih jela ne postoji.");
        }

        var reservation = new Reservation
        {
            GuestName = request.GuestName!,
            PartySize = partySize,
            ReservedAt = reservedAt,
            Status = ReservationStatus.Active,
            TableId = table.Id,
            UserId = _currentUser.UserId,
            Items = itemRequests
                .Select(i => new ReservationItem
                {
                    MenuItemId = i.MenuItemId,
                    Quantity = i.Quantity,
                    // Cena se kopira iz jelovnika u trenutku rezervacije.
                    UnitPrice = menuItems.Single(m => m.Id == i.MenuItemId).Price
                })
                .ToList()
        };

        _reservations.Add(reservation);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ReservationDto.FromEntity(reservation);
    }
}
