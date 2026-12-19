using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Tables;

public record DeleteTableCommand(int Id) : IRequest;

public class DeleteTableCommandHandler : IRequestHandler<DeleteTableCommand>
{
    private readonly ITableRepository _tables;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTableCommandHandler(ITableRepository tables, IUnitOfWork unitOfWork)
    {
        _tables = tables;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteTableCommand request, CancellationToken cancellationToken)
    {
        var table = await _tables.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Sto sa ID {request.Id} ne postoji.");

        // Strani ključ je Restrict, pa bi baza ionako odbila brisanje.
        // Proveravamo unapred da bismo vratili 409 sa jasnom porukom umesto 500.
        if (await _tables.HasReservationsAsync(request.Id, cancellationToken))
        {
            throw new ConflictException($"Sto sa ID {request.Id} ima rezervacije i ne može da se obriše.");
        }

        _tables.Remove(table);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
