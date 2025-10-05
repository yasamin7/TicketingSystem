using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Queries;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class GetTicketsQueryHandler(IAppDbContext context) : IRequestHandler<GetTicketsQuery, List<Ticket>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<List<Ticket>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
        {
            var tickets = await _context.Tickets.ToListAsync(cancellationToken: cancellationToken);

            if (tickets.Count != 0)
                return tickets;

            throw new Exception("There is not any tickets.");
        }
    }
}
