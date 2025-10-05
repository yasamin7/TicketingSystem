

using MediatR;

namespace TicketingSystem.Application.Tickets.Commands
{
    public record UpdateTicketCommand(Guid Id, string Status) : IRequest<bool>;
}
