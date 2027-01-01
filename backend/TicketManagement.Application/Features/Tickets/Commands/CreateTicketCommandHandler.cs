using MediatR;
using TicketManagement.Application.Common.Interfaces;
using TicketManagement.Domain.Entities;

namespace TicketManagement.Application.Features.Tickets.Commands;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateTicketCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            Summary = request.Summary,
            Description = request.Description,
            AcceptanceCriteria = request.AcceptanceCriteria,
            Status = request.Status,
            Priority = request.Priority,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        return ticket.Id;
    }
}