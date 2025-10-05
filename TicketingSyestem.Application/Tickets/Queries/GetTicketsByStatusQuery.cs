using MediatR;

namespace TicketingSystem.Application.Tickets.Queries
{
    public record GetTicketsByStatusQuery(string Status) : IRequest<int>;
}
