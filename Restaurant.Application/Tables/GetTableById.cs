using MediatR;
using Restaurant.Application.Common.Exceptions;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Tables;

public record GetTableByIdQuery(int Id) : IRequest<TableDto>;

public class GetTableByIdQueryHandler : IRequestHandler<GetTableByIdQuery, TableDto>
{
    private readonly ITableRepository _tables;

    public GetTableByIdQueryHandler(ITableRepository tables)
    {
        _tables = tables;
    }

    public async Task<TableDto> Handle(GetTableByIdQuery request, CancellationToken cancellationToken)
    {
        var table = await _tables.GetByIdReadOnlyAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException($"Sto sa ID {request.Id} ne postoji.");

        return TableDto.FromEntity(table);
    }
}
