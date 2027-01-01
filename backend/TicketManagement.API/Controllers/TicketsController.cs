using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketManagement.Application.Features.Tickets.Commands;

namespace TicketManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ISender _sender;
    
    public TicketsController(ISender sender)
    {
        _sender = sender;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketCommand command, CancellationToken cancellationToken)
    {
        var ticketId = await _sender.Send(command, cancellationToken);
        return Ok(ticketId);
    }
}