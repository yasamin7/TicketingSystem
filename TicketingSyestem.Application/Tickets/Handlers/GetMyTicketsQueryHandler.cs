using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Queries;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class GetMyTicketsQueryHandler(IAppDbContext context, IAuthService authService) : IRequestHandler<GetMyTicketsQuery, List<Ticket>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IAuthService _authService = authService;
        public async Task<List<Ticket>> Handle(GetMyTicketsQuery request, CancellationToken cancellationToken)
        {
            var userId = Guid.Parse(_authService.GetUserId());

            var tickets = await _context.Tickets.Where(t => t.CreatedByUserId == userId).ToListAsync(cancellationToken: cancellationToken);

            if (tickets.Count != 0)
                return tickets;

            throw new Exception("This user doesn't have any tickets.");
        }
    }
}
