using MediatR;
using TicketManagement.Domain.Enums;

namespace TicketManagement.Application.Features.Tickets.Commands;

public record UpdateTicketCommand(
        string Summary,
        string Description,
        string AcceptanceCriteria,
        TicketStatus Status,
        TicketPriority Priority,
        Guid CreatedBy
    ) : IRequest<Guid>;
