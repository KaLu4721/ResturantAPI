using FluentValidation;
using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Tables;

public record CreateTableCommand(int Number, int Seats) : IRequest<TableDto>;

public class CreateTableCommandValidator : AbstractValidator<CreateTableCommand>
{
    public CreateTableCommandValidator()
    {
        RuleFor(x => x.Number).GreaterThan(0).WithMessage("Broj stola mora biti veći od 0.");
        RuleFor(x => x.Seats).GreaterThan(0).WithMessage("Broj mesta mora biti veći od 0.");
    }
}

public class CreateTableCommandHandler : IRequestHandler<CreateTableCommand, TableDto>
{
    private readonly ITableRepository _tables;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTableCommandHandler(ITableRepository tables, IUnitOfWork unitOfWork)
    {
        _tables = tables;
        _unitOfWork = unitOfWork;
    }

    public async Task<TableDto> Handle(CreateTableCommand request, CancellationToken cancellationToken)
    {
        if (await _tables.NumberExistsAsync(request.Number, null, cancellationToken))
        {
            throw new ConflictException($"Sto broj {request.Number} već postoji.");
        }

        var table = new RestaurantTable
        {
            Number = request.Number,
            Seats = request.Seats
        };

        _tables.Add(table);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Posle SaveChangesAsync baza je dodelila Id.
        return TableDto.FromEntity(table);
    }
}
