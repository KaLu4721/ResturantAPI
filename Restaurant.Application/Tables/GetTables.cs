using MediatR;
using Restaurant.Application.Interfaces;

namespace Restaurant.Application.Tables;

public record GetTablesQuery : IRequest<List<TableDto>>;

public class GetTablesQueryHandler : IRequestHandler<GetTablesQuery, List<TableDto>>
{
    private readonly ITableRepository _tables;

    public GetTablesQueryHandler(ITableRepository tables)
    {
        _tables = tables;
    }

    public async Task<List<TableDto>> Handle(GetTablesQuery request, CancellationToken cancellationToken)
    {
        var tables = await _tables.GetAllAsync(cancellationToken);
        return tables.Select(TableDto.FromEntity).ToList();
    }
}
