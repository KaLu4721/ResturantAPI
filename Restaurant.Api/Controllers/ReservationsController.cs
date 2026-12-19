using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.Reservations;
using Restaurant.Application.Reservations.FromText;

namespace Restaurant.Api.Controllers;

public record ReservationTextRequest(string? Text);

[Authorize]
[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    private readonly ISender _sender;

    public ReservationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReservationDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetReservationsQuery(), cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservationDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _sender.Send(new GetReservationByIdQuery(id), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create(CreateReservationCommand command, CancellationToken cancellationToken)
    {
        var reservation = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    // Isti ishod kao Create, samo što podatke iz teksta izdvaja jezički model.
    [HttpPost("from-text")]
    public async Task<ActionResult<ReservationDto>> CreateFromText(
        ReservationTextRequest request,
        [FromQuery] string? mode,
        CancellationToken cancellationToken)
    {
        var reservation = await _sender.Send(new CreateReservationFromTextCommand(request.Text, mode), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateReservationCommand command, CancellationToken cancellationToken)
    {
        await _sender.Send(command with { Id = id }, cancellationToken);
        return NoContent();
    }

    // Otkazivanje nije brisanje: rezervacija ostaje u bazi sa statusom Cancelled.
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelReservationCommand(id), cancellationToken);
        return NoContent();
    }
}
