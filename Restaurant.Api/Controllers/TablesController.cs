using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Common;
using Restaurant.Application.Tables;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/tables")]
public class TablesController : ControllerBase
{
    private readonly ISender _sender;

    public TablesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<TableDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetTablesQuery(), cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TableDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetTableByIdQuery(id), cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<TableDto>> Create(CreateTableCommand command, CancellationToken cancellationToken)
    {
        var table = await _sender.Send(command, cancellationToken);

        // 201 + Location header koji pokazuje na GET api/tables/{id}.
        return CreatedAtAction(nameof(GetById), new { id = table.Id }, table);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateTableCommand command, CancellationToken cancellationToken)
    {
        // Id iz rute ima prednost nad Id-jem iz tela.
        await _sender.Send(command with { Id = id }, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTableCommand(id), cancellationToken);
        return NoContent();
    }
}
