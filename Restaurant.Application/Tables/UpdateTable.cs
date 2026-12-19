using FluentValidation;
using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Tables;

public record UpdateTableCommand(int Id, int Number, int Seats) : IRequest;

public class UpdateTableCommandValidator : AbstractValidator<UpdateTableCommand>
{
    public UpdateTableCommandValidator()
    {
        RuleFor(x => x.Number).GreaterThan(0).WithMessage("Broj stola mora biti veći od 0.");
        RuleFor(x => x.Seats).GreaterThan(0).WithMessage("Broj mesta mora biti veći od 0.");
    }
}

public class UpdateTableCommandHandler : IRequestHandler<UpdateTableCommand>
{
    private readonly ITableRepository _tables;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTableCommandHandler(ITableRepository tables, IUnitOfWork unitOfWork)
    {
        _tables = tables;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _tables.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Sto sa ID {request.Id} ne postoji.");

        // Isti broj sme da ostane, ali ne sme da se uzme broj nekog drugog stola.
        if (await _tables.NumberExistsAsync(request.Number, request.Id, cancellationToken))
        {
            throw new ConflictException($"Sto broj {request.Number} već postoji.");
        }

        // Entitet se prati, pa nije potreban nikakav Update poziv.
        table.Number = request.Number;
        table.Seats = request.Seats;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
