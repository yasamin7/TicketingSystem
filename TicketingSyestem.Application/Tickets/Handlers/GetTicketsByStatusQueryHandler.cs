using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Common.Contracts;
using TicketingSystem.Application.Tickets.Queries;
using static TicketingSystem.Domain.Enums;

namespace TicketingSystem.Application.Tickets.Handlers
{
    public class GetTicketsByStatusQueryHandler(IAppDbContext context) : IRequestHandler<GetTicketsByStatusQuery, int>
    {
        private readonly IAppDbContext _context = context;
        public async Task<int> Handle(GetTicketsByStatusQuery request, CancellationToken cancellationToken)
        {
           return  await _context.Tickets.Where(t => t.Status == (Status)Enum.Parse(typeof(Status), request.Status)).CountAsync(cancellationToken: cancellationToken);
 
        }
    }
}
