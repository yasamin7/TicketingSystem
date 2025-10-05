using MediatR;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Tickets.Queries
{
    public record GetTicketDetailQuery(Guid Id) : IRequest<Ticket>;
}
