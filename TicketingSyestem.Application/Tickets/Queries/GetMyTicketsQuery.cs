using MediatR;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Tickets.Queries
{
    public record GetMyTicketsQuery : IRequest<List<Ticket>>;
   
}
